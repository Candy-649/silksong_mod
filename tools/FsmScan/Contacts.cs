using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

/// <summary>
/// For --contacts &lt;classes file&gt; [--out &lt;tsv&gt;]: which layers the colliders are on whose touches reach each
/// MonoBehaviour of the listed classes and each PlayMakerFSM, in every bundle. Unity tells a touch to the object of the
/// collider and to the object of the Rigidbody2D that the collider hangs on, so the colliders whose touches reach an
/// object are its own and, where it has a Rigidbody2D, those under it that have none nearer.
///
/// Made 12-20 for D137, the body that lets the character of another player set off the room's mechanisms: it is on the
/// Player layer (9), which meets only some layers, so a handler whose colliders are all on other layers never hears of
/// it. Writes one line per class, and one per FSM name, with how many of their objects have a collider on a layer that
/// meets the Player layer, the layers seen, and where some of those objects are; and a second file with every such FSM
/// object, to join with what the FSMs do.
/// </summary>
internal static class ContactScanner {
    /// <summary>
    /// The layers that the Player layer meets, from row 9 of the game's 2D collision matrix (0220214B, read from
    /// globalgamemanagers 2026-09-24): 0 Default, 1 TransparentFX, 3, 6, 8 Terrain, 13 Hero Detector, 21 Grass and 25
    /// Soft Terrain.
    /// </summary>
    private const uint PlayerRow = 0x0220214B;

    /// <summary>
    /// How many objects of a class or FSM name are named in its line as examples.
    /// </summary>
    private const int Samples = 4;

    private sealed class Node {
        public string Name;
        public int Layer;
        public bool Active;
        public long Parent;
        public readonly List<long> Children = new();
        public bool HasBody;
        public readonly List<(bool Trigger, bool Enabled)> Colliders = new();
        public readonly List<(string Class, long PathId, bool Enabled)> Scripts = new();
    }

    private sealed class Tally {
        public int Objects;
        public int Meeting;
        public readonly Dictionary<string, int> Layers = new(StringComparer.Ordinal);
        public readonly List<string> Examples = new();
    }

    public static void Run(string bundleDir, string filter, string classesFile, string outPath) {
        var wanted = new HashSet<string>(
            File.ReadAllLines(classesFile).Select(line => line.Trim()).Where(line => line.Length > 0)
                .Select(line => line[(line.LastIndexOf('.') + 1)..]),
            StringComparer.Ordinal
        );
        var manager = new AssetsManager();
        var scriptNames = BundleScanner.LoadScriptNames(manager, bundleDir);
        manager.UnloadAll();

        var classes = new SortedDictionary<string, Tally>(StringComparer.Ordinal);
        var fsms = new SortedDictionary<string, Tally>(StringComparer.Ordinal);
        var fsmLines = new List<string>();
        var paths = Directory.GetFiles(bundleDir, "*.bundle", SearchOption.AllDirectories)
            .Where(path => filter == null || path.Contains(filter, StringComparison.OrdinalIgnoreCase))
            .OrderBy(path => path, StringComparer.Ordinal).ToList();
        var done = 0;
        foreach (var path in paths) {
            try {
                ScanBundle(manager, path, bundleDir, scriptNames, wanted, classes, fsms, fsmLines);
            } catch (Exception e) {
                Console.WriteLine($"error in {Path.GetFileName(path)}: {e.Message}");
            } finally {
                manager.UnloadAll();
            }

            if (++done % 200 == 0) {
                Console.WriteLine($"{done}/{paths.Count} bundles");
            }
        }

        var text = new StringBuilder();
        text.AppendLine("kind\tname\tobjects\tmeeting player layer\tlayers (layer:t trigger/s solid=count, * meets 9)\texamples");
        foreach (var (name, tally) in classes) {
            text.AppendLine(Line("class", name, tally));
        }

        foreach (var (name, tally) in fsms) {
            text.AppendLine(Line("fsm", name, tally));
        }

        File.WriteAllText(outPath, text.ToString());
        var fsmOut = Path.Combine(
            Path.GetDirectoryName(Path.GetFullPath(outPath))!,
            Path.GetFileNameWithoutExtension(outPath) + "-fsm-objects.tsv"
        );
        File.WriteAllLines(fsmOut, ["bundle\tobject path\tfsm\tlayers", ..fsmLines]);
        Console.WriteLine($"{classes.Count} classes and {fsms.Count} FSM names: {outPath}; {fsmLines.Count} FSM objects: {fsmOut}");
        var missing = wanted.Where(name => !classes.ContainsKey(name)).OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
        Console.WriteLine($"{missing.Count} listed classes on no object: {string.Join(", ", missing)}");
    }

    private static string Line(string kind, string name, Tally tally) {
        var layers = string.Join(" ", tally.Layers.OrderByDescending(pair => pair.Value)
            .Select(pair => $"{pair.Key}={pair.Value}"));
        return $"{kind}\t{name}\t{tally.Objects}\t{tally.Meeting}\t{layers}\t{string.Join(" | ", tally.Examples)}";
    }

    private static bool Meets(int layer) => (PlayerRow & (1u << layer)) != 0;

    private static void ScanBundle(
        AssetsManager manager,
        string path,
        string bundleDir,
        Dictionary<string, string> scriptNames,
        HashSet<string> wanted,
        SortedDictionary<string, Tally> classes,
        SortedDictionary<string, Tally> fsms,
        List<string> fsmLines
    ) {
        var bundle = manager.LoadBundleFile(path, true);
        var bundleName = Path.GetRelativePath(bundleDir, path);
        for (var i = 0; i < bundle.file.BlockAndDirInfo.DirectoryInfos.Count; i++) {
            if (!bundle.file.IsAssetsFile(i)) {
                continue;
            }

            var instance = manager.LoadAssetsFileFromBundle(bundle, i, false);
            instance.file.GenerateQuickLookup();
            var context = new FileContext(manager, instance, scriptNames);

            var nodes = new Dictionary<long, Node>();
            var objectOfTransform = new Dictionary<long, long>();
            var fatherOfTransform = new Dictionary<long, long>();
            foreach (var info in instance.file.GetAssetsOfType(AssetClassID.GameObject)) {
                var field = manager.GetBaseField(instance, info);
                var node = new Node {
                    Name = field["m_Name"].AsString,
                    Layer = field.Get("m_Layer")?.AsInt ?? 0,
                    Active = field.Get("m_IsActive")?.AsBool ?? true
                };
                nodes[info.PathId] = node;
                var components = field.Get("m_Component", "Array");
                if (components == null) {
                    continue;
                }

                foreach (var pair in components.Children) {
                    var pointer = pair.Get("component");
                    if (pointer == null || pointer["m_FileID"].AsInt != 0) {
                        continue;
                    }

                    var componentInfo = instance.file.GetAssetInfo(pointer["m_PathID"].AsLong);
                    if (componentInfo == null) {
                        continue;
                    }

                    var type = (AssetClassID) componentInfo.TypeId;
                    switch (type) {
                        case AssetClassID.Transform:
                        case AssetClassID.RectTransform: {
                            var transform = manager.GetBaseField(instance, componentInfo);
                            objectOfTransform[componentInfo.PathId] = info.PathId;
                            fatherOfTransform[componentInfo.PathId] = transform["m_Father"]["m_PathID"].AsLong;
                            break;
                        }
                        case AssetClassID.Rigidbody2D:
                            node.HasBody = true;
                            break;
                        case AssetClassID.BoxCollider2D:
                        case AssetClassID.CircleCollider2D:
                        case AssetClassID.PolygonCollider2D:
                        case AssetClassID.EdgeCollider2D:
                        case AssetClassID.CapsuleCollider2D:
                        case AssetClassID.CompositeCollider2D:
                        case AssetClassID.TilemapCollider2D: {
                            var collider = manager.GetBaseField(instance, componentInfo);
                            node.Colliders.Add((
                                collider.Get("m_IsTrigger")?.AsBool == true,
                                collider.Get("m_Enabled")?.AsBool ?? true
                            ));
                            break;
                        }
                        case AssetClassID.MonoBehaviour: {
                            var scriptClass = context.ScriptClass(componentInfo);
                            if (scriptClass == null || (scriptClass != "PlayMakerFSM" && !wanted.Contains(scriptClass))) {
                                break;
                            }

                            var script = manager.GetBaseField(instance, componentInfo);
                            node.Scripts.Add((scriptClass, componentInfo.PathId, script.Get("m_Enabled")?.AsBool ?? true));
                            break;
                        }
                    }
                }
            }

            foreach (var (transformId, objectId) in objectOfTransform) {
                var fatherId = fatherOfTransform[transformId];
                if (fatherId != 0 && objectOfTransform.TryGetValue(fatherId, out var parentId)) {
                    nodes[objectId].Parent = parentId;
                    nodes[parentId].Children.Add(objectId);
                }
            }

            foreach (var (id, node) in nodes) {
                if (node.Scripts.Count == 0) {
                    continue;
                }

                // The colliders whose touches reach this object, with their layers
                var reaching = new List<(int Layer, bool Trigger, bool Enabled)>();
                reaching.AddRange(node.Colliders.Select(collider => (node.Layer, collider.Trigger, collider.Enabled)));
                if (node.HasBody) {
                    var stack = new Stack<long>(node.Children);
                    while (stack.Count > 0) {
                        var child = nodes[stack.Pop()];
                        if (child.HasBody) {
                            continue;
                        }

                        reaching.AddRange(child.Colliders.Select(collider => (child.Layer, collider.Trigger, collider.Enabled)));
                        foreach (var grandchild in child.Children) {
                            stack.Push(grandchild);
                        }
                    }
                }

                var meets = reaching.Any(collider => Meets(collider.Layer));
                var layerKeys = reaching.Select(collider =>
                    $"{collider.Layer}{(Meets(collider.Layer) ? "*" : "")}:{(collider.Trigger ? "t" : "s")}" +
                    (collider.Enabled ? "" : "(off)")
                ).ToList();
                string objectPath = null;

                foreach (var (scriptClass, scriptId, _) in node.Scripts) {
                    string key;
                    SortedDictionary<string, Tally> table;
                    if (scriptClass == "PlayMakerFSM") {
                        if (!meets) {
                            continue;
                        }

                        var fsm = manager.GetBaseField(instance, instance.file.GetAssetInfo(scriptId));
                        key = fsm.Get("fsm", "name")?.AsString ?? "?";
                        table = fsms;
                        objectPath ??= PathOf(nodes, id);
                        fsmLines.Add($"{bundleName}\t{objectPath}\t{key}\t{string.Join(" ", layerKeys)}");
                    } else {
                        key = scriptClass;
                        table = classes;
                    }

                    if (!table.TryGetValue(key, out var tally)) {
                        tally = new Tally();
                        table[key] = tally;
                    }

                    tally.Objects++;
                    foreach (var layerKey in layerKeys.Distinct()) {
                        tally.Layers[layerKey] = tally.Layers.GetValueOrDefault(layerKey) + 1;
                    }

                    if (layerKeys.Count == 0) {
                        tally.Layers["none"] = tally.Layers.GetValueOrDefault("none") + 1;
                    }

                    if (!meets) {
                        continue;
                    }

                    tally.Meeting++;
                    if (tally.Examples.Count < Samples) {
                        objectPath ??= PathOf(nodes, id);
                        tally.Examples.Add($"{ShortBundle(bundleName)}:{objectPath}");
                    }
                }
            }
        }
    }

    private static string PathOf(Dictionary<long, Node> nodes, long id) {
        var names = new List<string>();
        for (var current = id; current != 0 && nodes.TryGetValue(current, out var node); current = node.Parent) {
            names.Insert(0, node.Name);
        }

        return string.Join("/", names);
    }

    private static readonly Regex BundleNoise = new(@"(_assets)?(_all)?(_[0-9a-f]{32})?\.bundle$");

    private static string ShortBundle(string bundleName) =>
        BundleNoise.Replace(Path.GetFileName(bundleName), "");
}
