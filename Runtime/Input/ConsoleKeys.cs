using System;
using UnityEngine;
#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CG.Console
{
    internal static class ConsoleKeys
    {
        public static bool IsTypingKey(KeyCode key)
        {
            if (key == KeyCode.BackQuote) return false;
            if (key == KeyCode.Backspace || key == KeyCode.Return || key == KeyCode.Delete) return true;
            if (key >= KeyCode.Keypad0 && key <= KeyCode.KeypadEquals) return true;
            return key >= KeyCode.Space && key <= KeyCode.Tilde;
        }

#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        public static Key ToInputSystemKey(KeyCode key)
        {
            if (key >= KeyCode.Alpha1 && key <= KeyCode.Alpha9) return Key.Digit1 + (key - KeyCode.Alpha1);
            if (key >= KeyCode.Keypad0 && key <= KeyCode.Keypad9) return Key.Numpad0 + (key - KeyCode.Keypad0);

            switch (key)
            {
                case KeyCode.Alpha0: return Key.Digit0;
                case KeyCode.Return: return Key.Enter;
                case KeyCode.LeftControl: return Key.LeftCtrl;
                case KeyCode.RightControl: return Key.RightCtrl;
                case KeyCode.LeftCommand:
                case KeyCode.LeftWindows: return Key.LeftMeta;
                case KeyCode.RightCommand:
                case KeyCode.RightWindows: return Key.RightMeta;
                case KeyCode.Menu: return Key.ContextMenu;
                case KeyCode.Print:
                case KeyCode.SysReq: return Key.PrintScreen;
                case KeyCode.Break: return Key.Pause;
                case KeyCode.KeypadEnter: return Key.NumpadEnter;
                case KeyCode.KeypadDivide: return Key.NumpadDivide;
                case KeyCode.KeypadMultiply: return Key.NumpadMultiply;
                case KeyCode.KeypadPlus: return Key.NumpadPlus;
                case KeyCode.KeypadMinus: return Key.NumpadMinus;
                case KeyCode.KeypadPeriod: return Key.NumpadPeriod;
                case KeyCode.KeypadEquals: return Key.NumpadEquals;
                default: return Enum.TryParse(key.ToString(), true, out Key match) ? match : Key.None;
            }
        }
#endif
    }
}
