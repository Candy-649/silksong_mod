using System.Text.RegularExpressions;
using System.Globalization;
using System.Numerics;
using AssetsTools.NET;
using AssetsTools.NET.Extra;

/// <summary>
/// Prints where the objects that make up boss rooms are, for --layout: camera lock areas, arenas, enter triggers,
/// enemies, and the FSMs and colliders inside boss scenes, with world positions and collider bounds. Used to check how
/// co-op can tell which players are in a room.
/// </summary>
internal static class LayoutDumper {
    /// <summary>
    /// Script classes whose objects define or start rooms, printed wherever they are in a scene.
    /// </summary>
    private static readonly HashSet<string> RoomClasses = new(StringComparer.Ordinal) {
        "CameraLockArea", "BattleScene", "TriggerEnterEvent", "AlertRange", "HeroPerformanceRegion",
    };

    /// <summary>
    /// Parts of object paths that belong to boss rooms, whose FSMs and colliders are printed.
    /// </summary>
    private static readonly string[] BossPathParts = ["Boss Scene", "Battle Scene", "Battle Gate", "Gates"];

    /// <param name="bundleDir">The folder of the game's bundles.</param>
    /// <param name="scenes">The scenes to print, separated by commas.</param>
    /// <param name="extraClasses">More script classes to print wherever they are, separated by commas, each with its
    /// simple serialized values; null for none.</param>
    /// <param name="region">A part of the world as x0,y0,x1,y1: every object with a collider that reaches into it is
    /// printed instead of the room objects, with its layer; null for the room objects.</param>
    /// <summary>
    /// With a region, the paths of the objects whose colliders are printed with every point, in the world.
    /// </summary>
    public static Regex PointsPattern;

    public static void Run(string bundleDir, string scenes, string extraClasses = null, string region = null) {
        var extras = new HashSet<string>(
            (extraClasses ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            StringComparer.Ordinal
        );
        float[] area = null;
        if (region != null) {
            area = region.Split(',').Select(part => float.Parse(part.Trim(), CultureInfo.InvariantCulture)).ToArray();
            if (area.Length != 4) {
                throw new ArgumentException("--region takes x0,y0,x1,y1");
            }
        }
        var manager = new AssetsManager();
        var scriptNames = BundleScanner.LoadScriptNames(manager, bundleDir);
        manager.UnloadAll();

        foreach (var scene in scenes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) {
            var path = Path.Combine(bundleDir, "scenes_scenes_scenes", scene + ".bundle");
            Console.WriteLine($"== {scene}");
            if (!File.Exists(path)) {
                Console.WriteLine("   no bundle");
                continue;
            }

            try {
                var bundle = manager.LoadBundleFile(path, true);
                for (var i = 0; i < bundle.file.BlockAndDirInfo.DirectoryInfos.Count; i++) {
                    if (!bundle.file.IsAssetsFile(i)) {
                        continue;
                    }

                    var instance = manager.LoadAssetsFileFromBundle(bundle, i, false);
                    instance.file.GenerateQuickLookup();
                    var context = new FileContext(manager, instance, scriptNames);
                    foreach (var info in instance.file.GetAssetsOfType(AssetClassID.MonoBehaviour)) {
                        context.MonoClasses[info.PathId] = context.ScriptClass(info);
                    }

                    new SceneLayout(manager, instance, context, extras, area).Print();
                }
            } catch (Exception e) {
                Console.WriteLine($"   error: {e.GetType().Name}: {e.Message}");
            } finally {
                manager.UnloadAll();
            }
        }
    }

    /// <summary>
    /// The layout of one assets file of a scene.
    /// </summary>
    private sealed class SceneLayout {
        private readonly AssetsManager _manager;
        private readonly AssetsFileInstance _instance;
        private readonly FileContext _context;
        private readonly Dictionary<long, (Vector3 Position, Quaternion Rotation, Vector3 Scale)> _worlds = new();

        /// <summary>
        /// Script classes printed on top of the room ones, with their values.
        /// </summary>
        private readonly HashSet<string> _extras;

        /// <summary>
        /// The part of the world whose colliders are printed, as x0, y0, x1, y1, or null for the room objects.
        /// </summary>
        private readonly float[] _region;

        public SceneLayout(
            AssetsManager manager,
            AssetsFileInstance instance,
            FileContext context,
            HashSet<string> extras,
            float[] region
        ) {
            _manager = manager;
            _instance = instance;
            _context = context;
            _extras = extras;
            _region = region;
        }

        public void Print() {
            var lines = new List<string>();
            foreach (var info in _instance.file.GetAssetsOfType(AssetClassID.GameObject)) {
                var gameObject = _context.GetGameObject(info.PathId);
                if (gameObject == null) {
                    continue;
                }

                var ancestors = _context.Ancestors(gameObject);
                var path = string.Join(
                    "/",
                    ancestors.AsEnumerable().Reverse().Select(ancestor => ancestor.Name).Append(gameObject.Name)
                );
                var classes = gameObject.ComponentClasses;
                var isRoomObject = classes.Any(name => RoomClasses.Contains(name) || _extras.Contains(name));
                var isBossObject = BossPathParts.Any(part => path.Contains(part, StringComparison.Ordinal));
                if (_region != null) {
                    PrintIfInRegion(info, gameObject, path, lines);
                    continue;
                }

                if (!isRoomObject && !isBossObject) {
                    continue;
                }

                // Children of enemies are mostly their attacks and hitboxes
                if (!isRoomObject && ancestors.Any(ancestor => ancestor.ComponentClasses.Contains("HealthManager"))) {
                    continue;
                }

                var field = _manager.GetBaseField(_instance, info);
                var fsmNames = new List<string>();
                var colliders = new List<string>();
                var extra = "";
                foreach (var pair in field.Get("m_Component", "Array")?.Children ?? []) {
                    var pointer = pair.Get("component");
                    if (pointer == null || pointer["m_FileID"].AsInt != 0) {
                        continue;
                    }

                    var componentInfo = _instance.file.GetAssetInfo(pointer["m_PathID"].AsLong);
                    if (componentInfo == null) {
                        continue;
                    }

                    var typeId = (AssetClassID) componentInfo.TypeId;
                    switch (typeId) {
                        case AssetClassID.BoxCollider2D:
                        case AssetClassID.CapsuleCollider2D:
                        case AssetClassID.CircleCollider2D:
                        case AssetClassID.PolygonCollider2D:
                        case AssetClassID.EdgeCollider2D:
                            colliders.Add(
                                DescribeCollider(
                                    typeId,
                                    _manager.GetBaseField(_instance, componentInfo),
                                    gameObject.TransformPathId
                                )
                            );
                            break;
                        case AssetClassID.MonoBehaviour:
                            var className = _context.MonoClasses.GetValueOrDefault(componentInfo.PathId);
                            if (className == "PlayMakerFSM") {
                                fsmNames.Add(
                                    _manager.GetBaseField(_instance, componentInfo).Get("fsm", "name")?.AsString ?? "?"
                                );
                            } else if (className is "CameraLockArea" or "TriggerEnterEvent" ||
                                       (className != null && _extras.Contains(className))) {
                                extra += DescribeValues(className, _manager.GetBaseField(_instance, componentInfo));
                            }

                            break;
                    }
                }

                if (!isRoomObject && fsmNames.Count == 0 && colliders.Count == 0 &&
                    !classes.Contains("HealthManager")) {
                    continue;
                }

                var world = GetWorld(gameObject.TransformPathId);
                var active = field.Get("m_IsActive")?.AsBool == false ? " (inactive)" : "";
                var otherClasses = classes.Where(name => name != "PlayMakerFSM").Distinct();
                lines.Add(
                    $"   {path}{active} | pos ({world.Position.X:F1}, {world.Position.Y:F1}) | " +
                    $"{string.Join(",", otherClasses)} | fsm {string.Join(",", fsmNames)} | " +
                    $"{string.Join("; ", colliders)}{extra}"
                );
            }

            lines.Sort(StringComparer.Ordinal);
            foreach (var line in lines) {
                Console.WriteLine(line);
            }
        }

        /// <summary>
        /// Adds a line for an object if any of its colliders reaches into <see cref="_region"/>: its path, whether it
        /// starts switched off, its layer, and those colliders.
        /// </summary>
        private void PrintIfInRegion(AssetFileInfo info, GameObjectInfo gameObject, string path, List<string> lines) {
            var field = _manager.GetBaseField(_instance, info);
            var colliders = new List<string>();
            foreach (var pair in field.Get("m_Component", "Array")?.Children ?? []) {
                var pointer = pair.Get("component");
                if (pointer == null || pointer["m_FileID"].AsInt != 0) {
                    continue;
                }

                var componentInfo = _instance.file.GetAssetInfo(pointer["m_PathID"].AsLong);
                if (componentInfo == null) {
                    continue;
                }

                var typeId = (AssetClassID) componentInfo.TypeId;
                if (typeId is not (AssetClassID.BoxCollider2D or AssetClassID.CapsuleCollider2D or
                    AssetClassID.CircleCollider2D or AssetClassID.PolygonCollider2D or AssetClassID.EdgeCollider2D)) {
                    continue;
                }

                var componentField = _manager.GetBaseField(_instance, componentInfo);
                if (GetColliderBounds(typeId, componentField, gameObject.TransformPathId) is not { } bounds ||
                    bounds.MaxX < _region[0] || bounds.MinX > _region[2] ||
                    bounds.MaxY < _region[1] || bounds.MinY > _region[3]) {
                    continue;
                }

                colliders.Add(DescribeCollider(typeId, componentField, gameObject.TransformPathId));
                if (PointsPattern?.IsMatch(path) == true) {
                    var worldPoints = GetWorldPoints(typeId, componentField, gameObject.TransformPathId);
                    colliders.Add("points " + string.Join(" ", worldPoints.Select(point =>
                        string.Create(CultureInfo.InvariantCulture, $"({point.X:F2},{point.Y:F2})"))));
                }
            }

            if (colliders.Count == 0) {
                return;
            }

            var inactive = _context.Ancestors(gameObject).Append(gameObject).Any(IsSwitchedOff) ? " (inactive)" : "";
            lines.Add($"   {path}{inactive} | layer {gameObject.Layer} | {string.Join("; ", colliders)}");
        }

        /// <summary>
        /// Whether an object starts switched off itself, which switches off everything under it as well.
        /// </summary>
        private bool IsSwitchedOff(GameObjectInfo gameObject) {
            var info = _instance.file.GetAssetInfo(gameObject.PathId);
            return info != null && _manager.GetBaseField(_instance, info).Get("m_IsActive")?.AsBool == false;
        }

        /// <summary>
        /// Gets the world position, rotation and scale of a transform.
        /// </summary>
        private (Vector3 Position, Quaternion Rotation, Vector3 Scale) GetWorld(long transformPathId) {
            if (transformPathId == 0) {
                return (Vector3.Zero, Quaternion.Identity, Vector3.One);
            }

            if (_worlds.TryGetValue(transformPathId, out var cached)) {
                return cached;
            }

            var info = _instance.file.GetAssetInfo(transformPathId);
            if (info == null) {
                return (Vector3.Zero, Quaternion.Identity, Vector3.One);
            }

            var field = _manager.GetBaseField(_instance, info);
            var localPosition = ReadVector3(field.Get("m_LocalPosition"));
            var localRotation = ReadQuaternion(field.Get("m_LocalRotation"));
            var localScale = ReadVector3(field.Get("m_LocalScale"), 1f);
            var father = field.Get("m_Father");
            (Vector3 Position, Quaternion Rotation, Vector3 Scale) parent =
                father != null && father["m_FileID"].AsInt == 0 && father["m_PathID"].AsLong != 0
                ? GetWorld(father["m_PathID"].AsLong)
                : (Vector3.Zero, Quaternion.Identity, Vector3.One);

            var world = (
                parent.Position + Vector3.Transform(parent.Scale * localPosition, parent.Rotation),
                parent.Rotation * localRotation,
                parent.Scale * localScale
            );
            _worlds[transformPathId] = world;
            return world;
        }

        /// <summary>
        /// Gets the bounds of a collider in the world, or null if it has no points.
        /// </summary>
        private (float MinX, float MaxX, float MinY, float MaxY)? GetColliderBounds(
            AssetClassID typeId,
            AssetTypeValueField field,
            long transformPathId
        ) {
            var worldPoints = GetWorldPoints(typeId, field, transformPathId);
            if (worldPoints.Count == 0) {
                return null;
            }

            return (worldPoints.Min(p => p.X), worldPoints.Max(p => p.X), worldPoints.Min(p => p.Y),
                worldPoints.Max(p => p.Y));
        }

        /// <summary>
        /// Gets the points that span a collider, in the world.
        /// </summary>
        private List<Vector3> GetWorldPoints(AssetClassID typeId, AssetTypeValueField field, long transformPathId) {
            var world = GetWorld(transformPathId);
            return GetColliderPoints(typeId, field)
                .Select(point =>
                    world.Position + Vector3.Transform(world.Scale * new Vector3(point, 0f), world.Rotation))
                .ToList();
        }

        /// <summary>
        /// Gets the points that span a collider, in the space of its object.
        /// </summary>
        private static List<Vector2> GetColliderPoints(AssetClassID typeId, AssetTypeValueField field) {
            var offset = ReadVector2(field.Get("m_Offset"));
            var points = new List<Vector2>();
            switch (typeId) {
                case AssetClassID.BoxCollider2D:
                case AssetClassID.CapsuleCollider2D:
                    var half = ReadVector2(field.Get("m_Size")) / 2f;
                    points.Add(offset - half);
                    points.Add(offset + half);
                    points.Add(new Vector2(offset.X - half.X, offset.Y + half.Y));
                    points.Add(new Vector2(offset.X + half.X, offset.Y - half.Y));
                    break;
                case AssetClassID.CircleCollider2D:
                    var radius = field.Get("m_Radius")?.AsFloat ?? 0f;
                    points.Add(offset - new Vector2(radius));
                    points.Add(offset + new Vector2(radius));
                    break;
                case AssetClassID.PolygonCollider2D:
                    foreach (var pathField in field.Get("m_Points", "m_Paths", "Array")?.Children ?? []) {
                        foreach (var point in pathField.Get("Array")?.Children ?? []) {
                            points.Add(offset + ReadVector2(point));
                        }
                    }

                    break;
                case AssetClassID.EdgeCollider2D:
                    foreach (var point in field.Get("m_Points", "Array")?.Children ?? []) {
                        points.Add(offset + ReadVector2(point));
                    }

                    break;
            }

            return points;
        }

        /// <summary>
        /// Describes a collider with its kind, whether it's a trigger, and its bounds in the world.
        /// </summary>
        private string DescribeCollider(AssetClassID typeId, AssetTypeValueField field, long transformPathId) {
            var name = typeId.ToString().Replace("Collider2D", "");
            var flags = (field.Get("m_IsTrigger")?.AsBool == true ? "trigger" : "solid") +
                        (field.Get("m_Enabled")?.AsBool == false ? ",disabled" : "");
            if (GetColliderBounds(typeId, field, transformPathId) is not { } bounds) {
                return $"{name}({flags})";
            }

            return $"{name}({flags}) x[{bounds.MinX:F1}..{bounds.MaxX:F1}] y[{bounds.MinY:F1}..{bounds.MaxY:F1}]";
        }

        /// <summary>
        /// Describes the simple serialized values of a component, leaving out Unity's own fields.
        /// </summary>
        private string DescribeValues(string className, AssetTypeValueField field) {
            var values = field.Children
                .Where(child => !child.FieldName.StartsWith("m_", StringComparison.Ordinal) && child.Value != null)
                .Where(child => child.Value.ValueType is AssetValueType.Float or AssetValueType.Bool
                    or AssetValueType.String or AssetValueType.Int32)
                .Select(child => $"{child.FieldName}={FormatValue(child)}")
                .Concat(field.Children
                    .Where(child => child.Get("m_PersistentCalls", "m_Calls", "Array") is { Children.Count: > 0 })
                    .Select(DescribeEvent))
                .Concat(field.Children
                    .Where(child => child.Get("TestGroups", "Array") != null)
                    .Select(DescribeTest));
            return $" | {className}: {string.Join(" ", values)}";
        }

        /// <summary>
        /// What a PlayerDataTest of a component asks for: the fields of each group of tests with what they are to be,
        /// one group of which is to come true.
        /// </summary>
        private static string DescribeTest(AssetTypeValueField field) {
            var groups = field.Get("TestGroups", "Array").Children.Select(group => string.Join(
                " and ", (group.Get("Tests", "Array")?.Children ?? []).Select(test => string.Join(" ", test.Children
                    .Where(child => child.Value != null)
                    .Select(child => $"{child.FieldName}={FormatValue(child)}")
                ))
            ));
            return $"{field.FieldName}=[{string.Join(" or ", groups)}]";
        }

        /// <summary>
        /// What a UnityEvent of a component calls, as it is set up in the scene: each target with the method and its
        /// argument.
        /// </summary>
        private string DescribeEvent(AssetTypeValueField field) {
            var calls = field.Get("m_PersistentCalls", "m_Calls", "Array").Children.Select(call => {
                var arguments = call.Get("m_Arguments");
                return $"{NameOfTarget(call.Get("m_Target"))}.{call.Get("m_MethodName")?.AsString}" +
                       $"({arguments?.Get("m_BoolArgument")?.AsBool}" +
                       $" \"{arguments?.Get("m_StringArgument")?.AsString}\")";
            });
            return $"{field.FieldName}=[{string.Join("; ", calls)}]";
        }

        /// <summary>
        /// The path of the object that a pointer leads to, or of the object of the component that it leads to.
        /// </summary>
        private string NameOfTarget(AssetTypeValueField pointer) {
            if (pointer == null || pointer["m_FileID"].AsInt != 0 ||
                _instance.file.GetAssetInfo(pointer["m_PathID"].AsLong) is not { } info) {
                return "?";
            }

            var pathId = info.PathId;
            if ((AssetClassID) info.TypeId != AssetClassID.GameObject) {
                pathId = _manager.GetBaseField(_instance, info).Get("m_GameObject", "m_PathID")?.AsLong ?? 0;
            }

            return _context.GetGameObject(pathId) is { } target
                ? string.Join("/", _context.Ancestors(target).AsEnumerable().Reverse().Select(each => each.Name)
                    .Append(target.Name))
                : "?";
        }

        private static string FormatValue(AssetTypeValueField field) {
            return field.Value.ValueType switch {
                AssetValueType.Float => field.AsFloat.ToString("F1"),
                AssetValueType.Bool => field.AsBool.ToString(),
                AssetValueType.String => $"\"{field.AsString}\"",
                _ => field.AsInt.ToString(),
            };
        }

        private static Vector2 ReadVector2(AssetTypeValueField field) {
            return field == null || field.IsDummy
                ? Vector2.Zero
                : new Vector2(field.Get("x")?.AsFloat ?? 0f, field.Get("y")?.AsFloat ?? 0f);
        }

        private static Vector3 ReadVector3(AssetTypeValueField field, float fallback = 0f) {
            return field == null || field.IsDummy
                ? new Vector3(fallback)
                : new Vector3(field.Get("x")?.AsFloat ?? 0f, field.Get("y")?.AsFloat ?? 0f, field.Get("z")?.AsFloat ?? 0f);
        }

        private static Quaternion ReadQuaternion(AssetTypeValueField field) {
            return field == null || field.IsDummy
                ? Quaternion.Identity
                : new Quaternion(
                    field.Get("x")?.AsFloat ?? 0f,
                    field.Get("y")?.AsFloat ?? 0f,
                    field.Get("z")?.AsFloat ?? 0f,
                    field.Get("w")?.AsFloat ?? 1f
                );
        }
    }
}
