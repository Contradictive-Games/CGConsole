using CG.Console.Editor;
using NUnit.Framework;
using UnityEngine;

namespace CG.Console.Tests
{
    public class BuildAndKeySettingsTests
    {
        [TestCase(true, false, false, true)]
        [TestCase(false, true, false, true)]
        [TestCase(false, false, false, false)]
        [TestCase(false, false, true, true)]
        public void IsAllowed_BlocksOnlyReleaseBuildsThatDidNotOptIn(bool editor, bool debug, bool include, bool expected)
        {
            Assert.AreEqual(expected, ConsoleCommands.IsAllowed(editor, debug, include));
        }

        [Test]
        public void Defaults_AreDevOnlyWithBackQuote()
        {
            var settings = ScriptableObject.CreateInstance<ConsolePackageSettings>();
            settings.IncludeInReleaseBuilds = true;
            settings.ToggleKey = KeyCode.F1;
            settings.ResetToDefaults();
            Assert.IsFalse(settings.IncludeInReleaseBuilds);
            Assert.AreEqual(KeyCode.BackQuote, settings.ToggleKey);
            Object.DestroyImmediate(settings);
        }

        [Test]
        public void KeyField_ReadsOnlyKeyPresses()
        {
            Assert.IsTrue(KeyField.TryReadKey(new Event { type = EventType.KeyDown, keyCode = KeyCode.F1 }, out KeyCode key));
            Assert.AreEqual(KeyCode.F1, key);
            Assert.IsFalse(KeyField.TryReadKey(new Event { type = EventType.KeyDown, character = 'a' }, out _));
            Assert.IsFalse(KeyField.TryReadKey(new Event { type = EventType.KeyUp, keyCode = KeyCode.F1 }, out _));
        }
    }
}
