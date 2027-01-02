#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace CG.Console.Tests
{
    public class ConsoleInputTests
    {
        private ConsoleRig rig;
        private Keyboard keyboard;
        private InputAction move;
        private InputSettings.BackgroundBehavior savedBackground;
#if UNITY_EDITOR
        private InputSettings.EditorInputBehaviorInPlayMode savedEditor;
#endif

        [SetUp]
        public void SetUp()
        {
            savedBackground = InputSystem.settings.backgroundBehavior;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            savedEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            keyboard = InputSystem.AddDevice<Keyboard>();
            move = new InputAction(binding: "<Keyboard>/a");
            move.Enable();
        }

        [TearDown]
        public void TearDown()
        {
            rig?.Dispose();
            move.Dispose();
            InputSystem.RemoveDevice(keyboard);
            InputSystem.settings.backgroundBehavior = savedBackground;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = savedEditor;
#endif
        }

        [UnityTest]
        public IEnumerator Closed_KeysReachTheGame()
        {
            rig = new ConsoleRig(openOnEnable: false);
            yield return Settle();
            yield return Press(Key.A);
            Assert.IsTrue(keyboard.aKey.isPressed);
            Assert.IsTrue(move.IsPressed());
        }

        [UnityTest]
        public IEnumerator Typing_KeysDoNotReachTheGame()
        {
            rig = new ConsoleRig();
            yield return Settle();
            Assert.IsTrue(ConsoleWindow.IsTyping);
            yield return Press(Key.A);
            Assert.IsFalse(keyboard.aKey.isPressed);
            Assert.IsFalse(move.IsPressed());
        }

        [UnityTest]
        public IEnumerator OpenButNotTyping_KeysReachTheGame()
        {
            rig = new ConsoleRig();
            yield return Settle();
            EventSystem.current.SetSelectedGameObject(null);
            yield return null;
            yield return Press(Key.A);
            Assert.IsTrue(move.IsPressed());
        }

        [UnityTest]
        public IEnumerator KeyHeldWhileOpening_IsReleased()
        {
            rig = new ConsoleRig(openOnEnable: false);
            yield return Settle();
            yield return Press(Key.A);
            Assert.IsTrue(move.IsPressed());

            rig.Window.Open();
            yield return null;
            yield return null;
            Assert.IsFalse(move.IsPressed());
            Assert.IsFalse(keyboard.aKey.isPressed);
        }

        [UnityTest]
        public IEnumerator ToggleKey_OpensThenCloses()
        {
            rig = new ConsoleRig(openOnEnable: false, toggleKey: KeyCode.F1);
            yield return Settle();
            yield return Press(Key.F1);
            Assert.IsTrue(rig.Window.IsOpen);
            yield return Settle();
            Assert.IsTrue(rig.Window.IsOpen);

            yield return Press();
            yield return Press(Key.F1);
            Assert.IsFalse(rig.Window.IsOpen);
        }

        [UnityTest]
        public IEnumerator LetterToggleKey_OpensButDoesNotCloseWhileTyping()
        {
            rig = new ConsoleRig(openOnEnable: false, toggleKey: KeyCode.C);
            yield return Settle();
            yield return Press(Key.C);
            Assert.IsTrue(rig.Window.IsOpen);

            yield return Settle();
            yield return Press();
            yield return Press(Key.C);
            Assert.IsTrue(rig.Window.IsOpen);
        }

        [UnityTest]
        public IEnumerator NoToggleKey_DoesNothing()
        {
            rig = new ConsoleRig(openOnEnable: false, toggleKey: KeyCode.None);
            yield return Settle();
            yield return Press(Key.Backquote);
            Assert.IsFalse(rig.Window.IsOpen);
        }

        [UnityTest]
        public IEnumerator Submitting_NeverLetsAKeyThrough()
        {
            rig = new ConsoleRig();
            yield return Settle();
            rig.Input.DeactivateInputField();
            rig.Input.onSubmit.Invoke("clear");
            for(int i = 0; i < 5; i++)
            {
                yield return Press(Key.A);
                Assert.IsFalse(move.IsPressed(), $"Frame {i}");
                yield return Press();
            }
        }

        [UnityTest]
        public IEnumerator Tab_FillsInTheFirstSuggestion()
        {
            rig = new ConsoleRig();
            yield return Settle();
            rig.Input.text = "intkey";
            string[] options = rig.PopupText.text.Split('\n');

            yield return Tap(Key.Tab);
            Assert.AreEqual(options[0], rig.Input.text);
            Assert.AreEqual(options[0].Length, rig.Input.stringPosition);
            Assert.IsTrue(rig.Popup.activeSelf);
            Assert.AreEqual(Highlighted(options, 0), rig.PopupText.text);

            yield return Tap(Key.Tab);
            Assert.AreEqual(options[0], rig.Input.text);

            rig.Input.text = "intke";
            StringAssert.DoesNotContain("<color", rig.PopupText.text);
        }

        [UnityTest]
        public IEnumerator AltTab_DoesNotComplete()
        {
            rig = new ConsoleRig();
            yield return Settle();
            rig.Input.text = "intkey";
            yield return Tap(Key.LeftAlt, Key.Tab);
            Assert.AreEqual("intkey", rig.Input.text);
        }

        [UnityTest]
        public IEnumerator Arrows_CycleSuggestions_HighlightingTheCurrentOne()
        {
            rig = new ConsoleRig();
            yield return Settle();
            rig.Input.text = "intkey";
            string[] options = rig.PopupText.text.Split('\n');
            Assert.Greater(options.Length, 1);

            for(int i = 0; i <= options.Length; i++)
            {
                yield return Tap(Key.DownArrow);
                Assert.AreEqual(options[i % options.Length], rig.Input.text);
                Assert.IsTrue(rig.Popup.activeSelf);
                Assert.AreEqual(Highlighted(options, i % options.Length), rig.PopupText.text);
            }

            yield return Tap(Key.UpArrow);
            Assert.AreEqual(options[^1], rig.Input.text);
        }

        [UnityTest]
        public IEnumerator Arrows_OnEmptyField_CyclePreviousCommands_WithoutThePopup()
        {
            rig = new ConsoleRig();
            yield return Settle();
            Submit("clear");
            Submit("help");
            Submit("help");
            yield return Settle();
            Assert.IsEmpty(rig.Input.text);

            string[] expected = { "help", "clear", "help" };
            for(int i = 0; i < expected.Length; i++)
            {
                yield return Tap(Key.UpArrow);
                Assert.AreEqual(expected[i], rig.Input.text);
                Assert.IsFalse(rig.Popup.activeSelf);
            }

            yield return Tap(Key.DownArrow);
            Assert.AreEqual("clear", rig.Input.text);
        }

        [UnityTest]
        public IEnumerator PreviousCommand_ThatFailsAgain_KeepsCycling()
        {
            rig = new ConsoleRig();
            yield return Settle();
            Submit("clear");
            Submit("cgtest_missing 1");
            rig.Input.text = "";
            yield return Tap(Key.UpArrow);
            Assert.AreEqual("cgtest_missing 1", rig.Input.text);

            rig.Input.onSubmit.Invoke(rig.Input.text);
            yield return Settle();
            yield return Tap(Key.UpArrow);
            Assert.AreEqual("clear", rig.Input.text);
        }

        [UnityTest]
        public IEnumerator Arrows_LeaveTypedArgumentsAlone()
        {
            rig = new ConsoleRig();
            yield return Settle();
            Submit("clear");
            rig.Input.text = "set_intkey a";
            yield return Tap(Key.UpArrow);
            yield return Tap(Key.Tab);
            Assert.AreEqual("set_intkey a", rig.Input.text);
        }

        private string Highlighted(string[] options, int index)
        {
            var lines = (string[])options.Clone();
            string color = ColorUtility.ToHtmlStringRGBA(rig.Settings.SelectedSuggestionColor);
            lines[index] = $"<color=#{color}>{lines[index]}</color>";
            return string.Join("\n", lines);
        }

        private void Submit(string text)
        {
            rig.Input.text = text;
            rig.Input.onSubmit.Invoke(text);
        }

        private IEnumerator Tap(params Key[] keys)
        {
            yield return Press(keys);
            yield return Press();
        }

        private IEnumerator Press(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null;
        }

        private static IEnumerator Settle()
        {
            for(int i = 0; i < 5; i++)
            {
                yield return null;
            }
        }
    }
}
#endif
