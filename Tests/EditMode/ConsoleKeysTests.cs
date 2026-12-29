using NUnit.Framework;
using UnityEngine;
#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CG.Console.Tests
{
    public class ConsoleKeysTests
    {
        [TestCase(KeyCode.A, true)]
        [TestCase(KeyCode.Alpha1, true)]
        [TestCase(KeyCode.Space, true)]
        [TestCase(KeyCode.Minus, true)]
        [TestCase(KeyCode.Keypad5, true)]
        [TestCase(KeyCode.Return, true)]
        [TestCase(KeyCode.Backspace, true)]
        [TestCase(KeyCode.BackQuote, false)]
        [TestCase(KeyCode.F1, false)]
        [TestCase(KeyCode.Escape, false)]
        [TestCase(KeyCode.Tab, false)]
        [TestCase(KeyCode.Insert, false)]
        public void IsTypingKey(KeyCode key, bool expected)
        {
            Assert.AreEqual(expected, ConsoleKeys.IsTypingKey(key));
        }

#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        [TestCase(KeyCode.None, Key.None)]
        [TestCase(KeyCode.BackQuote, Key.Backquote)]
        [TestCase(KeyCode.Alpha0, Key.Digit0)]
        [TestCase(KeyCode.Alpha1, Key.Digit1)]
        [TestCase(KeyCode.Alpha9, Key.Digit9)]
        [TestCase(KeyCode.Keypad0, Key.Numpad0)]
        [TestCase(KeyCode.Keypad9, Key.Numpad9)]
        [TestCase(KeyCode.Return, Key.Enter)]
        [TestCase(KeyCode.LeftControl, Key.LeftCtrl)]
        [TestCase(KeyCode.Numlock, Key.NumLock)]
        [TestCase(KeyCode.F12, Key.F12)]
        [TestCase(KeyCode.Mouse0, Key.None)]
        public void ToInputSystemKey(KeyCode key, Key expected)
        {
            Assert.AreEqual(expected, ConsoleKeys.ToInputSystemKey(key));
        }

        [Test]
        public void EveryCommonKey_HasAnInputSystemKey()
        {
            for(KeyCode key = KeyCode.A; key <= KeyCode.Z; key++)
            {
                Assert.AreNotEqual(Key.None, ConsoleKeys.ToInputSystemKey(key), key.ToString());
            }
            for(KeyCode key = KeyCode.Keypad0; key <= KeyCode.F15; key++)
            {
                Assert.AreNotEqual(Key.None, ConsoleKeys.ToInputSystemKey(key), key.ToString());
            }
        }
#endif
    }
}
