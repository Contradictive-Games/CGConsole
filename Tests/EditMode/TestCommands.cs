using System;
using UnityEngine;

namespace CG.Console.Tests
{
    internal enum TestElement { Fire, Ice, Lightning }

    internal static class TestCommands
    {
        public static object[] LastArgs;

        [ConsoleCmd("cgtest_none", "", true, true)]
        private static void None() => LastArgs = Array.Empty<object>();

        [ConsoleCmd("cgtest_numbers", "Takes numbers", true, true)]
        private static void Numbers(int whole, float fraction) => LastArgs = new object[] { whole, fraction };

        [ConsoleCmd("cgtest_enum", "", true, true)]
        private static void Element(TestElement element) => LastArgs = new object[] { element };

        [ConsoleCmd("cgtest_text", "", true, true)]
        private static void Text(string text, bool flag = true) => LastArgs = new object[] { text, flag };

        [ConsoleCmd("cgtest_response", "", true, true)]
        private static CommandResponse Response() => new(ResponseType.Info, "from command");

        [ConsoleCmd("cgtest_throw", "", true, true)]
        private static void Throw() => throw new InvalidOperationException("boom");

        [ConsoleCmd("CGTest_Mixed_Case", "", true, true)]
        private static void MixedCase() => LastArgs = Array.Empty<object>();
    }

    internal sealed class PlainCommandTarget : ICommandProvider
    {
        public int Calls { get; private set; }

        [ConsoleCmd("cgtest_plain", "", true, true)]
        private void Call() => Calls++;
    }

    internal sealed class CommandWithoutProvider
    {
        [ConsoleCmd("cgtest_no_provider", "", true, true)]
        private void Call() { }
    }

    internal sealed class CommandBehaviour : MonoBehaviour, ICommandProvider
    {
        public int AllCalls { get; private set; }
        public int FirstCalls { get; private set; }

        [ConsoleCmd("cgtest_all", "", true, true)]
        private void CallAll() => AllCalls++;

        [ConsoleCmd("cgtest_first", "", true, true, Target = CommandTarget.First)]
        private void CallFirst() => FirstCalls++;
    }
}
