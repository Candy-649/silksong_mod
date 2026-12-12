// Sets every hook of the built mod against the installed game's code, without the game:
// HookCheck <SSMP.dll> [-v: each hook and log line] [-c: the methods changed] [-d: what is changed in them]
//
// A hook by name that finds no method, a hook whose handler does not take what the method takes, and a change of a
// method's IL that does not find its place all only say so in the game's log. This runs the mod's own code that sets
// them, with the hooking library swapped for one that checks each (Detour), and tells what the mod logs on the way.
// Unity's native calls give back nothing here, so what the mod makes out of them is empty.
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;

const string Game = @"D:\STEAM\steamapps\common\Hollow Knight Silksong";
const string Managed = Game + @"\Hollow Knight Silksong_Data\Managed";
const string Core = Game + @"\BepInEx\core";
const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic |
                         BindingFlags.DeclaredOnly;

var mod = Path.GetFullPath(args[0]);
var verbose = args.Contains("-v");
var work = Path.Combine(Path.GetTempPath(), "hookcheck");
Directory.CreateDirectory(work);

// Unity's modules with every native method made one that gives back nothing, and the mod with leave to use what is
// private, which the game's runtime does not ask about
var resolver = new DefaultAssemblyResolver();
resolver.AddSearchDirectory(Managed);
resolver.AddSearchDirectory(Core);
foreach (var path in Directory.GetFiles(Managed, "UnityEngine*.dll")) {
    var target = Path.Combine(work, Path.GetFileName(path));
    if (File.Exists(target) && File.GetLastWriteTimeUtc(target) > File.GetLastWriteTimeUtc(path)) {
        continue;
    }

    using var unity = ModuleDefinition.ReadModule(path, new ReaderParameters { AssemblyResolver = resolver });
    foreach (var type in unity.GetTypes()) {
        foreach (var method in type.Methods) {
            if (method.HasBody || method.IsAbstract || method.IsRuntime) {
                continue;
            }

            method.IsPInvokeImpl = false;
            method.ImplAttributes = Mono.Cecil.MethodImplAttributes.IL | Mono.Cecil.MethodImplAttributes.Managed;
            method.Body = new Mono.Cecil.Cil.MethodBody(method);
            var il = method.Body.GetILProcessor();
            if (method.ReturnType.IsByReference) {
                il.Emit(OpCodes.Ldnull);
                il.Emit(OpCodes.Throw);
                continue;
            }

            if (method.ReturnType.MetadataType != MetadataType.Void) {
                method.Body.InitLocals = true;
                method.Body.Variables.Add(new VariableDefinition(method.ReturnType));
                il.Emit(OpCodes.Ldloc_0);
            }

            il.Emit(OpCodes.Ret);
        }
    }

    unity.Write(target);
}

var modCopy = Path.Combine(work, $"SSMP-{File.GetLastWriteTimeUtc(mod).Ticks}.dll");
using (var module = ModuleDefinition.ReadModule(mod, new ReaderParameters { AssemblyResolver = resolver })) {
    var attribute = new TypeDefinition(
        "System.Runtime.CompilerServices", "IgnoresAccessChecksToAttribute",
        Mono.Cecil.TypeAttributes.Class | Mono.Cecil.TypeAttributes.NotPublic,
        module.ImportReference(new TypeReference("System", "Attribute", module, module.TypeSystem.CoreLibrary))
    );
    var constructor = new MethodDefinition(
        ".ctor",
        Mono.Cecil.MethodAttributes.Public | Mono.Cecil.MethodAttributes.HideBySig |
        Mono.Cecil.MethodAttributes.SpecialName | Mono.Cecil.MethodAttributes.RTSpecialName,
        module.TypeSystem.Void
    );
    constructor.Parameters.Add(new ParameterDefinition(module.TypeSystem.String));
    var il = constructor.Body.GetILProcessor();
    il.Emit(OpCodes.Ldarg_0);
    il.Emit(OpCodes.Call, new MethodReference(".ctor", module.TypeSystem.Void, attribute.BaseType) { HasThis = true });
    il.Emit(OpCodes.Ret);
    attribute.Methods.Add(constructor);
    module.Types.Add(attribute);
    foreach (var name in new[] {
                 "Assembly-CSharp", "Assembly-CSharp-firstpass", "PlayMaker", "TeamCherry.BuildBot",
                 "TeamCherry.Cinematics", "TeamCherry.Localization", "TeamCherry.NestedFadeGroup",
                 "TeamCherry.SharedUtils", "TeamCherry.Splines", "TeamCherry.TK2D"
             }) {
        var use = new CustomAttribute(constructor);
        use.ConstructorArguments.Add(new CustomAttributeArgument(module.TypeSystem.String, name));
        module.Assembly.CustomAttributes.Add(use);
    }

    module.Write(modCopy);
}

var context = AssemblyLoadContext.Default;
context.Resolving += (_, name) => {
    foreach (var folder in new[] { work, Managed, Core, Path.GetDirectoryName(mod) }) {
        var path = Path.Combine(folder!, name.Name + ".dll");
        if (File.Exists(path)) {
            return context.LoadFromAssemblyPath(path);
        }
    }

    return null;
};

var failures = new List<string>();
var counts = (Hooks: 0, Changes: 0);
var root = "";
var said = new List<string>();
void Fail(string text) => failures.Add($"{root}: {text}");
string Named(MethodBase method) => $"{method.DeclaringType?.Name}.{method.Name}";

// What MonoMod asks of a handler, and that what it is given to go on with takes the same
Told.Hook = (from, to) => {
    counts.Hooks++;
    var takes = from.GetParameters().Select(p => p.ParameterType).ToList();
    if (!from.IsStatic) {
        takes.Insert(0, from.DeclaringType);
    }

    var handler = to.Method.GetParameters().Select(p => p.ParameterType).ToList();
    if (to.Method.IsStatic && to.Target != null) {
        handler.RemoveAt(0);
    }

    var returns = (from as MethodInfo)?.ReturnType ?? typeof(void);
    var orig = handler.Count == takes.Count + 1 && typeof(Delegate).IsAssignableFrom(handler[0]) ? handler[0] : null;
    if (orig != null) {
        handler.RemoveAt(0);
        var invoke = orig.GetMethod("Invoke");
        var passed = invoke!.GetParameters().Select(p => p.ParameterType).ToList();
        if (invoke.ReturnType != returns || !Fits(passed, takes)) {
            Fail($"{Named(from)} takes ({Show(takes)}) and gives {returns.Name}, but {to.Method.Name} goes on with ({Show(passed)}) giving {invoke.ReturnType.Name}");
        }
    }

    if (to.Method.ReturnType != returns || !Fits(handler, takes)) {
        Fail($"{Named(from)} takes ({Show(takes)}) and gives {returns.Name}, but {to.Method.Name} takes ({Show(handler)}) and gives {to.Method.ReturnType.Name}");
    } else if (verbose) {
        Console.WriteLine($"    {Named(from)} -> {to.Method.Name}");
    }
};

// A handler may take a thing as one of its base types, and a value only as itself
bool Fits(List<Type> has, List<Type> wants) => has.Count == wants.Count && has.Zip(wants).All(
    p => p.First == p.Second || !p.Second.IsValueType && !p.Second.IsByRef && p.First.IsAssignableFrom(p.Second)
);

string Show(List<Type> types) => string.Join(", ", types.Select(t => t.Name));

string Text(MethodDefinition method) => string.Join("\n", method.Body.Instructions.Select(
    i => i.OpCode.Name + " " + (i.Operand is Instruction or Instruction[] ? "" : i.Operand?.ToString())
));

// The instructions that a change put in or took out, with a few around them
void ShowChange(string method, string by, string[] old, string[] now) {
    Console.WriteLine($"=== {method} by {by}");
    var common = new int[old.Length + 1, now.Length + 1];
    for (var i = old.Length - 1; i >= 0; i--) {
        for (var j = now.Length - 1; j >= 0; j--) {
            common[i, j] = old[i] == now[j] ? common[i + 1, j + 1] + 1 : Math.Max(common[i + 1, j], common[i, j + 1]);
        }
    }

    var lines = new List<(bool Changed, string Text)>();
    for (int i = 0, j = 0; i < old.Length || j < now.Length;) {
        if (i < old.Length && j < now.Length && old[i] == now[j]) {
            lines.Add((false, $"      {now[j]}"));
            (i, j) = (i + 1, j + 1);
        } else if (j < now.Length && (i == old.Length || common[i, j + 1] >= common[i + 1, j])) {
            lines.Add((true, $"    + {now[j++]}"));
        } else {
            lines.Add((true, $"    - {old[i++]}"));
        }
    }

    var last = -1;
    for (var i = 0; i < lines.Count; i++) {
        if (Enumerable.Range(Math.Max(0, i - 4), Math.Min(lines.Count, i + 5) - Math.Max(0, i - 4)).Any(k => lines[k].Changed)) {
            if (last >= 0 && i > last + 1) {
                Console.WriteLine("      ...");
            }

            Console.WriteLine(lines[i].Text);
            last = i;
        }
    }
}

// The methods that the mod changes, each with the changes made to it so far
var modules = new Dictionary<string, ModuleDefinition>();
var changed = new Dictionary<MethodDefinition, List<string>>();
Told.ILHook = (from, manipulator) => {
    counts.Changes++;
    var path = from.Module.FullyQualifiedName;
    if (!modules.TryGetValue(path, out var module)) {
        module = ModuleDefinition.ReadModule(path, new ReaderParameters { AssemblyResolver = resolver });
        modules.Add(path, module);
    }

    var method = (MethodDefinition) module.LookupToken(from.MetadataToken);
    var (before, textBefore) = (method.Body.Instructions.Count, Text(method));
    var logged = said.Count;
    try {
        new ILContext(method) { ReferenceBag = new Bag() }.Invoke(manipulator);
    } catch (Exception e) {
        Fail($"changing {Named(from)} in {manipulator.Method.Name} threw {e.GetBaseException().Message}");
        return;
    }

    var after = method.Body.Instructions.Count;
    if (args.Contains("-d")) {
        ShowChange(Named(from), manipulator.Method.Name, textBefore.Split('\n'), Text(method).Split('\n'));
    }

    if (Text(method) == textBefore && said.Count == logged) {
        Fail($"changing {Named(from)} in {manipulator.Method.Name} changed nothing, and said nothing");
    }

    (changed.TryGetValue(method, out var by) ? by : changed[method] = []).Add($"{manipulator.Method.Name} +{after - before}");
    if (verbose) {
        Console.WriteLine($"    {Named(from)} changed by {manipulator.Method.Name}: {after - before} instructions more");
    }
};

// The mod's own settings of other mods go to a folder of this check rather than the game's
typeof(BepInEx.Paths).GetMethod("SetExecutablePath", Any)!.Invoke(
    null, [Path.Combine(work, "game", "game.exe"), Path.Combine(work, "game", "BepInEx"), null, null]
);
Directory.CreateDirectory(BepInEx.Paths.ConfigPath);

var assembly = context.LoadFromAssemblyPath(modCopy);

// What the mod logs, through a logger made for its interface
var loggerInterface = assembly.GetType("SSMP.Logging.ILogger");
var logger = typeof(DispatchProxy).GetMethods().First(m => m.Name == "Create" && m.GetGenericArguments().Length == 2)
    .MakeGenericMethod(loggerInterface, typeof(Listener)).Invoke(null, null);
Listener.Heard = (level, text) => {
    if (level is "Warn" or "Error") {
        said.Add(text);
        Fail($"{level}: {text}");
    } else if (verbose) {
        Console.WriteLine($"    [{level}] {text}");
    }
};
assembly.GetType("SSMP.Logging.Logger")!.GetMethod("AddLogger", Any)!.Invoke(null, [logger]);

// Where the mod sets its hooks: what makes a hook, or hands a method to a helper that does
using var read = ModuleDefinition.ReadModule(modCopy, new ReaderParameters { AssemblyResolver = resolver });
var bodies = read.GetTypes().SelectMany(t => t.Methods).Where(m => m.HasBody).ToList();
bool Makes(MethodDefinition method, Func<MethodReference, bool> what) =>
    method.Body.Instructions.Any(i => i.Operand is MethodReference called && what(called));
bool IsHelper(MethodDefinition method) => method.HasGenericParameters || method.Parameters.Any(
    p => p.ParameterType.Name is "Delegate" or "Manipulator" or "MethodInfo" or "MethodBase"
);
var todo = new Queue<MethodDefinition>(bodies.Where(
    m => Makes(m, r => r.Name == ".ctor" && r.DeclaringType.FullName is "MonoMod.RuntimeDetour.Hook" or "MonoMod.RuntimeDetour.ILHook")
));
var seen = new HashSet<string>();
var roots = new SortedDictionary<string, MethodDefinition>();
while (todo.TryDequeue(out var method)) {
    if (!seen.Add(method.FullName)) {
        continue;
    }

    if (!IsHelper(method)) {
        roots[$"{method.DeclaringType.Name}.{method.Name}"] = method;
        continue;
    }

    foreach (var caller in bodies.Where(m => Makes(m, r => r.FullName == method.FullName))) {
        todo.Enqueue(caller);
    }
}

// An object of a class without running its constructor, with its collections there
var made = new Dictionary<Type, object>();
object Make(Type type) {
    if (made.TryGetValue(type, out var there)) {
        return there;
    }

    // The way the mod makes it where it takes nothing, and otherwise as it is before its constructor ran
    object thing;
    try {
        thing = Activator.CreateInstance(type, true);
    } catch (Exception) {
        try {
            thing = RuntimeHelpers.GetUninitializedObject(type);
        } catch (ArgumentException) {
            return made[type] = null;
        }
    }

    made.Add(type, thing);
    for (var up = type; up != null && up != typeof(object); up = up.BaseType) {
        foreach (var field in up.GetFields(Any)) {
            if (field.IsStatic || field.GetValue(thing) != null) {
                continue;
            }

            if (field.FieldType.Namespace?.StartsWith("System.Collections") == true &&
                field.FieldType.GetConstructor(Type.EmptyTypes) != null) {
                field.SetValue(thing, Activator.CreateInstance(field.FieldType));
            } else if (field.FieldType.Assembly == assembly && field.FieldType is { IsClass: true, IsAbstract: false } &&
                       !typeof(Delegate).IsAssignableFrom(field.FieldType) && !field.FieldType.ContainsGenericParameters) {
                field.SetValue(thing, Make(field.FieldType));
            }
        }
    }

    return thing;
}

// What the mod keeps as the one of its kind is there before any hook
var util = assembly.GetType("SSMP.Util.MonoBehaviourUtil")!;
util.GetField("Instance", Any)!.SetValue(null, Make(util));

// A place that another place runs is run with that one
var run = roots.Values.Where(
    m => !roots.Values.Any(o => o != m && Makes(o, r => r.FullName == m.FullName))
).Select(m => m.FullName).ToHashSet();
foreach (var (name, definition) in roots) {
    if (!run.Contains(definition.FullName)) {
        continue;
    }

    root = name;
    if (verbose) {
        Console.WriteLine(name);
    }

    var before = counts.Hooks + counts.Changes;
    try {
        var method = assembly.ManifestModule.ResolveMethod(definition.MetadataToken.ToInt32())!;
        if (method is ConstructorInfo { IsStatic: true }) {
            RuntimeHelpers.RunClassConstructor(method.DeclaringType!.TypeHandle);
            continue;
        }

        if (method is ConstructorInfo || method.ContainsGenericParameters) {
            Console.WriteLine($"  not run: {name}");
            continue;
        }

        var takes = method.GetParameters().Select(
            p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType)
                : p.ParameterType is { IsClass: true, IsAbstract: false } && p.ParameterType != typeof(string) &&
                  !typeof(Delegate).IsAssignableFrom(p.ParameterType) ? Make(p.ParameterType)
                : null
        ).ToArray();
        method.Invoke(method.IsStatic ? null : Make(method.DeclaringType), takes);
    } catch (Exception e) {
        var cause = e.GetBaseException();
        Fail($"stopped after {counts.Hooks + counts.Changes - before} hooks: {cause.GetType().Name}: {cause.Message.Split('\n')[0]} at {cause.StackTrace?.Split('\n').FirstOrDefault(l => l.Contains("SSMP"))?.Trim()}");
    }

    if (counts.Hooks + counts.Changes == before) {
        Console.WriteLine($"  no hook set by {name}");
    }
}

Console.WriteLine($"{roots.Count} places, {counts.Hooks} hooks and {counts.Changes} changes of methods; failures: {failures.Count}");
foreach (var failure in failures) {
    Console.WriteLine("  " + failure);
}

if (args.Contains("-c")) {
    foreach (var (method, by) in changed.OrderBy(p => p.Key.FullName)) {
        Console.WriteLine($"changed {method.DeclaringType.FullName}::{method.Name}: {string.Join(", ", by)}");
    }
}

public class Bag : IILReferenceBag {
    private readonly List<object> _things = [];
    private static T Nothing<T>(int id) => default;

    public T Get<T>(int id) => (T) _things[id];
    public void Clear<T>(int id) => _things[id] = null;
    public MethodInfo GetDelegateInvoker<T>() where T : Delegate => null;
    public MethodInfo GetGetter<T>() =>
        typeof(Bag).GetMethod(nameof(Nothing), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(typeof(T));

    public int Store<T>(T thing) {
        _things.Add(thing);
        return _things.Count - 1;
    }
}

public class Listener : DispatchProxy {
    public static Action<string, string> Heard;

    protected override object Invoke(MethodInfo method, object[] args) {
        Heard(method!.Name, (string) args![0]);
        return null;
    }
}
