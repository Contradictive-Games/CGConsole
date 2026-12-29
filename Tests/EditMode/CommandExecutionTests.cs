using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace CG.Console.Tests
{
    public class CommandExecutionTests
    {
        private readonly List<GameObject> spawned = new();

        [SetUp]
        public void SetUp()
        {
            CommandRegistry.Reset();
            TestCommands.LastArgs = null;
        }

        [TearDown]
        public void TearDown()
        {
            foreach(GameObject obj in spawned)
            {
                Object.DestroyImmediate(obj);
            }
            spawned.Clear();
            CommandRegistry.Reset();
        }

        [Test]
        public void NoArgs_Runs()
        {
            Assert.AreEqual(ResponseType.Success, ConsoleCommands.TryExecute("cgtest_none").ResponseType);
            Assert.IsNotNull(TestCommands.LastArgs);
        }

        [TestCase("cgtest_mixed_case")]
        [TestCase("CGTEST_MIXED_CASE")]
        [TestCase("   cgtest_mixed_case   ")]
        public void Names_IgnoreCaseAndSpaces(string input)
        {
            Assert.AreEqual(ResponseType.Success, ConsoleCommands.TryExecute(input).ResponseType);
        }

        [Test]
        public void Numbers_AreParsedWithDots()
        {
            ConsoleCommands.TryExecute("cgtest_numbers -5 1.5");
            CollectionAssert.AreEqual(new object[] { -5, 1.5f }, TestCommands.LastArgs);
        }

        [Test]
        public void Enums_IgnoreCase()
        {
            ConsoleCommands.TryExecute("cgtest_enum lightning");
            Assert.AreEqual(TestElement.Lightning, TestCommands.LastArgs[0]);
        }

        [Test]
        public void MissingOptionalArg_UsesItsDefault()
        {
            ConsoleCommands.TryExecute("cgtest_text hello");
            CollectionAssert.AreEqual(new object[] { "hello", true }, TestCommands.LastArgs);
        }

        [Test]
        public void OptionalArg_CanBeGiven()
        {
            ConsoleCommands.TryExecute("cgtest_text hello false");
            CollectionAssert.AreEqual(new object[] { "hello", false }, TestCommands.LastArgs);
        }

        [TestCase("")]
        [TestCase("    ")]
        [TestCase("cgtest_numbers 1")]
        [TestCase("cgtest_numbers one 2")]
        [TestCase("cgtest_enum water")]
        public void BadInput_IsInvalidAndDoesNotRun(string input)
        {
            CommandResponse response = ConsoleCommands.TryExecute(input);
            Assert.AreEqual(ResponseType.Invalid, response.ResponseType);
            Assert.IsNotEmpty(response.Message);
            Assert.IsNull(TestCommands.LastArgs);
        }

        [Test]
        public void UnknownCommand_IsAnError()
        {
            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("cgtest_missing").ResponseType);
        }

        [Test]
        public void ReturnedResponse_IsPassedOn()
        {
            CommandResponse response = ConsoleCommands.TryExecute("cgtest_response");
            Assert.AreEqual(ResponseType.Info, response.ResponseType);
            Assert.AreEqual("from command", response.Message);
        }

        [Test]
        public void ThrowingCommand_IsAnErrorWithItsMessage()
        {
            LogAssert.Expect(LogType.Exception, new Regex("boom"));
            CommandResponse response = ConsoleCommands.TryExecute("cgtest_throw");
            Assert.AreEqual(ResponseType.Error, response.ResponseType);
            Assert.AreEqual("boom", response.Message);
        }

        [Test]
        public void QuestionMark_LogsHelpWithoutRunning()
        {
            LogAssert.Expect(LogType.Log, new Regex("Takes numbers.*whole.*fraction"));
            Assert.AreEqual(ResponseType.Info, ConsoleCommands.TryExecute("cgtest_numbers?").ResponseType);
            Assert.IsNull(TestCommands.LastArgs);
        }

        [Test]
        public void QuestionMark_OnUnknownCommand_IsInvalid()
        {
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute("cgtest_missing?").ResponseType);
        }

        [Test]
        public void PlainObject_RunsOnlyWhileRegistered()
        {
            var target = new PlainCommandTarget();
            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("cgtest_plain").ResponseType);

            using(ConsoleCommands.Register(target))
            {
                Assert.AreEqual(ResponseType.Success, ConsoleCommands.TryExecute("cgtest_plain").ResponseType);
            }

            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("cgtest_plain").ResponseType);
            Assert.AreEqual(1, target.Calls);
        }

        [Test]
        public void Unregister_StopsCommands()
        {
            var target = new PlainCommandTarget();
            ConsoleCommands.Register(target);
            ConsoleCommands.Unregister(target);
            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("cgtest_plain").ResponseType);
        }

        [Test]
        public void Register_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ConsoleCommands.Register(null));
        }

        [Test]
        public void TargetAll_RunsOnEveryActiveBehaviour()
        {
            CommandBehaviour a = Spawn();
            CommandBehaviour b = Spawn();
            CommandBehaviour disabled = Spawn();
            disabled.enabled = false;

            ConsoleCommands.TryExecute("cgtest_all");
            Assert.AreEqual(1, a.AllCalls);
            Assert.AreEqual(1, b.AllCalls);
            Assert.AreEqual(0, disabled.AllCalls);
        }

        [Test]
        public void TargetFirst_RunsOnce()
        {
            CommandBehaviour a = Spawn();
            CommandBehaviour b = Spawn();
            ConsoleCommands.TryExecute("cgtest_first");
            Assert.AreEqual(1, a.FirstCalls + b.FirstCalls);
        }

        [Test]
        public void NoBehaviourInScene_IsAnError()
        {
            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("cgtest_all").ResponseType);
        }

        [Test]
        public void AutoComplete_FindsBuiltInsAndSkipsHidden()
        {
            List<string> matches = ConsoleCommands.GetCommandAutoComplete("INTKEY");
            CollectionAssert.IsSubsetOf(new[] { "set_intkey", "get_intkey" }, matches);
            Assert.IsFalse(ConsoleCommands.GetCommandAutoComplete("cgtest").Any());
        }

        private CommandBehaviour Spawn()
        {
            var obj = new GameObject("Command Target");
            spawned.Add(obj);
            return obj.AddComponent<CommandBehaviour>();
        }
    }
}
