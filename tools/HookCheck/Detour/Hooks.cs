// Stands in for MonoMod.RuntimeDetour in HookCheck: rather than hook anything, it hands each hook that the mod sets to
// the check.
using System.Reflection;
using MonoMod.Cil;

namespace MonoMod.RuntimeDetour;

public static class Told {
    public static Action<MethodBase, Delegate> Hook;
    public static Action<MethodBase, ILContext.Manipulator> ILHook;
}

public class Hook : IDisposable {
    public Hook(MethodBase from, Delegate to) => Told.Hook(from, to);
    public Hook(MethodBase from, MethodInfo to) => throw new NotSupportedException();
    public void Apply() { }
    public void Undo() { }
    public void Dispose() { }
}

public class ILHook : IDisposable {
    public ILHook(MethodBase from, ILContext.Manipulator manipulator) => Told.ILHook(from, manipulator);
    public void Apply() { }
    public void Undo() { }
    public void Dispose() { }
}

// The mod keeps a copy of its own where MonoMod's copy of a method is refused by the game's Mono
// (GamePatcher.BackUpWithAnEnd). Nothing is hooked here, so every method counts as one that has its copy.
public class Detour {
    private static readonly Dictionary<MethodBase, MethodInfo> _BackupMethods = new(new AllAlike()) {
        [typeof(object).GetMethod(nameof(ToString))] = null
    };

    private class AllAlike : IEqualityComparer<MethodBase> {
        public bool Equals(MethodBase one, MethodBase other) => true;
        public int GetHashCode(MethodBase method) => 0;
    }
}

public static class DetourHelper {
    public static MethodBase GetIdentifiable(this MethodBase method) => method;
    public static T Pin<T>(this T method) where T : MethodBase => method;
}
