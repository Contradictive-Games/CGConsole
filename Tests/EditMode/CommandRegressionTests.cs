using NUnit.Framework;
using UnityEditor;

namespace CG.Console.Tests
{
    internal sealed class UserGetIntKeyCommand
    {
        public static bool Ran;

        [ConsoleCmd("get_intkey", "", true, true)]
        private void Call(string key) => Ran = true;
    }

    public class CommandRegressionTests
    {
        private ConsolePackageSettings settings;
        private string saved;

        [SetUp]
        public void SetUp()
        {
            settings = ConsolePackageSettings.GetOrCreateSettings();
            saved = EditorJsonUtility.ToJson(settings);
            settings.ResetToDefaults();
            CommandRegistry.Reset();
            TestCommands.LastArgs = null;
            UserGetIntKeyCommand.Ran = false;
        }

        [TearDown]
        public void TearDown()
        {
            EditorJsonUtility.FromJsonOverwrite(saved, settings);
            CommandRegistry.Reset();
        }

        [Test]
        public void TooManyArgs_IsInvalidAndDoesNotRun()
        {
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute("cgtest_none extra").ResponseType);
            Assert.IsNull(TestCommands.LastArgs);
        }

        [Test]
        public void UserCommand_ReplacesBuiltInWithTheSameName()
        {
            settings.RequireInterfaceForRegistration = false;
            using(ConsoleCommands.Register(new UserGetIntKeyCommand()))
            {
                Assert.AreEqual(ResponseType.Success, ConsoleCommands.TryExecute("get_intkey any").ResponseType);
            }
            Assert.IsTrue(UserGetIntKeyCommand.Ran);
            Assert.IsNotNull(ConsoleCommands.HelpText);
        }

        [Test]
        public void BuiltInMissingFromAnOldAsset_IsEnabledAndGetsAdded()
        {
            var serialized = new SerializedObject(settings);
            SerializedProperty commands = serialized.FindProperty("DefaultCommands");
            int full = commands.arraySize;
            string removed = commands.GetArrayElementAtIndex(full - 1).FindPropertyRelative("CommandName").stringValue;
            commands.DeleteArrayElementAtIndex(full - 1);
            commands.GetArrayElementAtIndex(0).FindPropertyRelative("Enabled").boolValue = false;
            string first = commands.GetArrayElementAtIndex(0).FindPropertyRelative("CommandName").stringValue;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsTrue(settings.IsCommandEnabled(removed));
            Assert.IsTrue(settings.AddMissingDefaultCommands());
            Assert.IsFalse(settings.AddMissingDefaultCommands());
            Assert.IsFalse(settings.IsCommandEnabled(first));
            serialized.Update();
            Assert.AreEqual(full, serialized.FindProperty("DefaultCommands").arraySize);
        }
    }
}
