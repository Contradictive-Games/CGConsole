using NUnit.Framework;
using UnityEngine;

namespace CG.Console.Tests
{
    public class ConsoleLookTests
    {
        private SavedConsolePrefs prefs;
        private ConsoleWindowSettings settings;

        [SetUp]
        public void SetUp()
        {
            prefs = new SavedConsolePrefs();
            settings = ScriptableObject.CreateInstance<ConsoleWindowSettings>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(settings);
            prefs.Dispose();
        }

        [Test]
        public void WithoutChanges_UsesTheSettingsAsset()
        {
            var look = new ConsoleLook();
            settings.ErrorColor = Color.magenta;
            settings.TextSize = 31;
            settings.Opacity = 0.4f;
            Assert.AreEqual(Color.magenta, look.GetColor(ConsoleColorPart.Error, settings));
            Assert.AreEqual(31, look.GetTextSize(settings));
            Assert.AreEqual(0.4f, look.GetOpacity(settings));
        }

        [Test]
        public void Changes_WinAndLeaveTheAssetAlone()
        {
            var look = new ConsoleLook();
            Color before = settings.ErrorColor;
            look.SetColor(ConsoleColorPart.Error, Color.blue);
            look.SetColor(ConsoleColorPart.Error, Color.cyan);
            Assert.AreEqual(Color.cyan, look.GetColor(ConsoleColorPart.Error, settings));
            Assert.AreEqual(before, settings.ErrorColor);
            Assert.AreEqual(settings.WarningColor, look.GetColor(ConsoleColorPart.Warning, settings));
        }

        [Test]
        public void Limits()
        {
            var look = new ConsoleLook();
            Assert.IsFalse(look.TrySetTextSize(7));
            Assert.IsFalse(look.TrySetTextSize(73));
            Assert.IsTrue(look.TrySetTextSize(8));
            Assert.IsFalse(look.TrySetOpacity(0f));
            Assert.IsFalse(look.TrySetOpacity(1.1f));
            Assert.IsFalse(look.TrySetOpacity(float.NaN));
            Assert.IsTrue(look.TrySetOpacity(1f));
        }

        [Test]
        public void SaveAndLoad()
        {
            var look = new ConsoleLook();
            look.SetColor(ConsoleColorPart.Log, Color.green);
            look.TrySetTextSize(40);
            look.TrySetOpacity(0.5f);
            ConsoleStorage.Save(ConsoleStorage.k_LookKey, look);

            var loaded = ConsoleStorage.Load<ConsoleLook>(ConsoleStorage.k_LookKey);
            Assert.AreEqual(Color.green, loaded.GetColor(ConsoleColorPart.Log, settings));
            Assert.AreEqual(40, loaded.GetTextSize(settings));
            Assert.AreEqual(0.5f, loaded.GetOpacity(settings));
        }

        [Test]
        public void BrokenSave_LoadsDefaults()
        {
            PlayerPrefs.SetString(ConsoleStorage.k_LookKey, "{not json");
            var loaded = ConsoleStorage.Load<ConsoleLook>(ConsoleStorage.k_LookKey);
            Assert.AreEqual(settings.TextSize, loaded.GetTextSize(settings));
        }
    }
}
