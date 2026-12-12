// Makes the libraries that the mod is built against out of the installed game, for a game version that the package
// Silksong.GameLibs has none of yet: GameLibs <out folder>
// Like that package: the game's own code and PlayMaker's has every member public and no code in it, the rest is
// copied as it is. The mod's project reads the folder as GameLibsFolder (SSMP/LocalBuildProperties.props).
using Mono.Cecil;
using Mono.Cecil.Cil;

const string Managed = @"D:\STEAM\steamapps\common\Hollow Knight Silksong\Hollow Knight Silksong_Data\Managed";

// Left out: the framework's own, which the target framework brings, and Unity's modules, which have their package
bool IsLeftOut(string name) =>
    name.StartsWith("System") || name is "mscorlib" or "netstandard" or "Microsoft.CSharp" ||
    name.StartsWith("UnityEngine.") && name.EndsWith("Module") || name is "UnityEngine";

bool IsOfTheGame(string name) => name is "Assembly-CSharp" or "PlayMaker" || name.StartsWith("TeamCherry.");

var outFolder = args[0];
Directory.CreateDirectory(outFolder);
var resolver = new DefaultAssemblyResolver();
resolver.AddSearchDirectory(Managed);
foreach (var path in Directory.GetFiles(Managed, "*.dll")) {
    var name = Path.GetFileNameWithoutExtension(path);
    if (IsLeftOut(name)) {
        continue;
    }

    var target = Path.Combine(outFolder, name + ".dll");
    if (!IsOfTheGame(name)) {
        File.Copy(path, target, true);
        continue;
    }

    using var module = ModuleDefinition.ReadModule(path, new ReaderParameters { AssemblyResolver = resolver });
    var made = 0;
    foreach (var type in module.GetTypes()) {
        if (type.Name == "<Module>") {
            continue;
        }

        type.IsPublic |= !type.IsNested;
        type.IsNestedPublic |= type.IsNested;
        var events = type.Events.Select(e => e.Name).ToHashSet();
        foreach (var field in type.Fields) {
            // The field behind an event has its name, and the one behind a property is the compiler's
            if (!field.IsPublic && !events.Contains(field.Name) && !field.Name.Contains("k__BackingField")) {
                field.IsPublic = true;
                made++;
            }
        }

        foreach (var method in type.Methods) {
            if (!method.IsPublic) {
                method.IsPublic = true;
                made++;
            }

            if (method.HasBody) {
                method.Body = new MethodBody(method);
                var il = method.Body.GetILProcessor();
                il.Emit(OpCodes.Ldnull);
                il.Emit(OpCodes.Throw);
            }
        }
    }

    module.Resources.Clear();
    module.Write(target);
    Console.WriteLine($"{name}: {made} members made public");
}

Console.WriteLine($"{Directory.GetFiles(outFolder, "*.dll").Length} libraries in {outFolder}");
