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
