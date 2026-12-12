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
