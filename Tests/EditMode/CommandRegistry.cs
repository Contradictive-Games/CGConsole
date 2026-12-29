using System.Reflection;

namespace CG.Console.Tests
{
    internal static class CommandRegistry
    {
        public static void Reset()
        {
            MethodInfo reset = typeof(ConsoleCommands).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic);
            reset.Invoke(null, null);
        }
    }
}
