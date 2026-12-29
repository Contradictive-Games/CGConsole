using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace CG.Console.Tests
{
    public class PackageSettingsTests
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
        }

        [TearDown]
        public void TearDown()
        {
            EditorJsonUtility.FromJsonOverwrite(saved, settings);
            CommandRegistry.Reset();
        }

        [Test]
        public void Defaults_EnableBuiltIns()
        {
            Assert.IsTrue(settings.IsCommandEnabled("help"));
            Assert.IsTrue(settings.IsCommandEnabled("clear"));
            Assert.IsTrue(settings.RequireInterfaceForRegistration);
        }

        [Test]
        public void DisabledBuiltIn_IsNotRegistered()
        {
            var serialized = new SerializedObject(settings);
            SerializedProperty commands = serialized.FindProperty("DefaultCommands");
            for(int i = 0; i < commands.arraySize; i++)
            {
                SerializedProperty command = commands.GetArrayElementAtIndex(i);
                if(command.FindPropertyRelative("CommandName").stringValue != "get_intkey") continue;
                command.FindPropertyRelative("Enabled").boolValue = false;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();

            Assert.IsFalse(settings.IsCommandEnabled("get_intkey"));
            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("get_intkey any").ResponseType);
        }

        [Test]
        public void RequireInterface_SkipsClassesWithoutIt()
        {
            StringAssert.Contains("not found", ConsoleCommands.TryExecute("cgtest_no_provider").Message);
        }

        [Test]
        public void CustomRegex_RejectsNamesThatDoNotMatch()
        {
            settings.UseCustomRegexForCommandNaming = true;
            settings.Regex = "^(?!cgtest_none$).*$";
            LogAssert.Expect(LogType.Error, new Regex("Invalid command name `cgtest_none`"));
            Assert.AreEqual(ResponseType.Error, ConsoleCommands.TryExecute("cgtest_none").ResponseType);
        }
    }
}
