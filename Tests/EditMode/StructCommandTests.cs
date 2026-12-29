using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CG.Console.Tests
{
    internal static class StructCommands
    {
        public static Vector3 Point;
        public static string Label;

        [ConsoleCmd("cgtest_struct", "", true, true)]
        private static void Move(Vector3 point, string label = "none")
        {
            Point = point;
            Label = label;
        }
    }

    public class StructCommandTests
    {
        [SetUp]
        public void SetUp()
        {
            CommandRegistry.Reset();
            StructCommands.Point = default;
            StructCommands.Label = null;
        }

        [TearDown]
        public void TearDown() => CommandRegistry.Reset();

        [TestCase("cgtest_struct 1,2,3", "none")]
        [TestCase("cgtest_struct (1, 2, 3)", "none")]
        [TestCase("cgtest_struct (1, 2, 3) \"spawn point\"", "spawn point")]
        public void StructArg_ReachesTheCommand(string input, string label)
        {
            CommandResponse response = ConsoleCommands.TryExecute(input);
            Assert.AreEqual(ResponseType.Success, response.ResponseType, response.Message);
            Assert.AreEqual(new Vector3(1f, 2f, 3f), StructCommands.Point);
            Assert.AreEqual(label, StructCommands.Label);
        }

        [Test]
        public void BadStruct_NamesTheArg()
        {
            CommandResponse response = ConsoleCommands.TryExecute("cgtest_struct 1");
            Assert.AreEqual(ResponseType.Invalid, response.ResponseType);
            StringAssert.StartsWith("point:", response.Message);
        }

        [Test]
        public void UnclosedQuote_IsInvalid()
        {
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute("cgtest_struct 1,2,3 \"oops").ResponseType);
        }

        [Test]
        public void NullInput_IsInvalid()
        {
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute(null).ResponseType);
        }

        [Test]
        public void Help_ShowsStructValues()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"point: Vector3\(x, y, z\)"));
            ConsoleCommands.TryExecute("cgtest_struct?");
        }
    }
}
