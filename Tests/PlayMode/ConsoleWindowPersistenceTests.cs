using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CG.Console.Tests
{
    public class ConsoleWindowPersistenceTests
    {
        private SavedConsolePrefs prefs;
        private ConsoleRig rig;

        [SetUp]
        public void SetUp()
        {
            prefs = new SavedConsolePrefs();
            rig = new ConsoleRig(keepPrefs: true);
        }

        [TearDown]
        public void TearDown()
        {
            rig.Dispose();
            prefs.Dispose();
        }

        [UnityTest]
        public IEnumerator Drag_MovesAndIsRemembered()
        {
            yield return null;
            rig.Window.Layout.MoveTo(Vector2.zero);
            Drag(rig.MoveHandle, new Vector2(30f, -20f));
            AssertNear(new Vector2(30f, -20f), rig.Window.Layout.Position);

            yield return Restart();
            AssertNear(new Vector2(30f, -20f), rig.Window.Layout.Position);
        }

        [UnityTest]
        public IEnumerator Resize_GrowsDownAndRight_AndIsRemembered()
        {
            yield return null;
            rig.Window.Layout.MoveTo(Vector2.zero);
            Drag(rig.ResizeHandle, new Vector2(40f, -25f));
            AssertNear(new Vector2(340f, 225f), rig.Window.Layout.Size);
            AssertNear(Vector2.zero, rig.Window.Layout.Position);

            yield return Restart();
            AssertNear(new Vector2(340f, 225f), rig.Window.Layout.Size);
        }

        [UnityTest]
        public IEnumerator Drag_GivesFocusBackToTheInput()
        {
            yield return null;
            Drag(rig.MoveHandle, Vector2.one);
            Assert.IsTrue(ConsoleWindow.IsTyping);
        }

        [UnityTest]
        public IEnumerator LookCommands_ApplyAndAreRemembered()
        {
            Debug.Log("a line");
            yield return null;
            Run("console_color background #102030");
            Run("console_color topbar red");
            Run("console_color input 0,0,1");
            Run("console_color log #00FF00");
            Run("console_text_size 33");
            Run("console_opacity 0.5");
            AssertLook();
            Assert.AreEqual(Color.green, rig.Output.GetComponentInChildren<TMPro.TMP_Text>().color);
            Assert.AreEqual(33f, rig.Output.GetComponentInChildren<TMPro.TMP_Text>().fontSize);

            yield return Restart();
            AssertLook();
        }

        [UnityTest]
        public IEnumerator LookCommands_RejectBadValues()
        {
            yield return null;
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute("console_opacity 0").ResponseType);
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute("console_text_size 500").ResponseType);
            Assert.AreEqual(ResponseType.Invalid, ConsoleCommands.TryExecute("console_color sky red").ResponseType);
            Assert.IsFalse(PlayerPrefs.HasKey(ConsoleStorage.k_LookKey));
        }

        [UnityTest]
        public IEnumerator Reset_CanBeLimitedToOnePart()
        {
            yield return null;
            Vector2 position = rig.Window.Layout.Position;
            Run("console_opacity 0.5");
            Drag(rig.MoveHandle, new Vector2(10f, -10f));

            Run("console_reset layout");
            AssertNear(position, rig.Window.Layout.Position);
            Assert.AreEqual(0.5f, rig.Window.GetComponent<CanvasGroup>().alpha);

            Run("console_reset");
            Assert.AreEqual(1f, rig.Window.GetComponent<CanvasGroup>().alpha);
            Assert.IsFalse(PlayerPrefs.HasKey(ConsoleStorage.k_LookKey));
            Assert.IsFalse(PlayerPrefs.HasKey(ConsoleStorage.k_LayoutKey));
        }

        private IEnumerator Restart()
        {
            rig.Dispose();
            yield return null;
            rig = new ConsoleRig(keepPrefs: true);
            yield return null;
        }

        private void AssertLook()
        {
            Assert.AreEqual((Color32)rig.Panel.GetComponent<Image>().color, new Color32(0x10, 0x20, 0x30, 0xFF));
            Assert.AreEqual(Color.red, rig.MoveHandle.GetComponent<Image>().color);
            Assert.AreEqual(Color.blue, rig.Input.targetGraphic.color);
            Assert.AreEqual(0.5f, rig.Window.GetComponent<CanvasGroup>().alpha);
        }

        private static void Run(string command)
        {
            CommandResponse response = ConsoleCommands.TryExecute(command);
            Assert.AreEqual(ResponseType.Success, response.ResponseType, response.Message);
        }

        private static void Drag(ConsoleWindowHandle handle, Vector2 delta)
        {
            var data = new PointerEventData(EventSystem.current) { position = new Vector2(100f, 100f) };
            handle.OnPointerDown(data);
            data.position += delta;
            handle.OnDrag(data);
            handle.OnPointerUp(data);
        }

        private static void AssertNear(Vector2 expected, Vector2 actual)
        {
            Assert.Less(Vector2.Distance(expected, actual), 0.01f, $"Expected {expected}, got {actual}");
        }
    }
}
