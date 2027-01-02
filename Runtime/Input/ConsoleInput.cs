using System;
using UnityEngine;
#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace CG.Console
{
    internal enum ConsoleNavigation { None, Up, Down, Complete }

    internal sealed class ConsoleInput
    {
        private readonly Func<bool> isTyping;
        private KeyCode toggleKey;
        private bool togglePressed;
        private ConsoleNavigation pendingNavigation;

        public ConsoleInput(Func<bool> isTyping) => this.isTyping = isTyping;

        public void SetToggleKey(KeyCode key)
        {
            if (toggleKey == key) return;
            toggleKey = key;
            togglePressed = false;
#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            mappedKey = ConsoleKeys.ToInputSystemKey(key);
            toggleHeld = false;
#endif
        }

        public bool ConsumeToggle()
        {
            bool pressed = togglePressed;
            togglePressed = false;
#if ENABLE_LEGACY_INPUT_MANAGER && !(CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM)
            pressed |= toggleKey != KeyCode.None && Input.GetKeyDown(toggleKey);
#endif
            return pressed;
        }

        public ConsoleNavigation ConsumeNavigation()
        {
            ConsoleNavigation navigation = pendingNavigation;
            pendingNavigation = ConsoleNavigation.None;
            if (!isTyping()) return ConsoleNavigation.None;
#if ENABLE_LEGACY_INPUT_MANAGER && !(CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM)
            if (Input.GetKeyDown(KeyCode.UpArrow)) navigation = ConsoleNavigation.Up;
            else if (Input.GetKeyDown(KeyCode.DownArrow)) navigation = ConsoleNavigation.Down;
            else if (Input.GetKeyDown(KeyCode.Tab)) navigation = ConsoleNavigation.Complete;
#endif
            return navigation;
        }

        public void BlockGameInput()
        {
            bool typing = isTyping();
#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
            if (typing && !wasTyping) ReleaseHeldKeys();
            wasTyping = typing;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if(typing && !Input.GetKey(toggleKey) && !IsMouseActive()) Input.ResetInputAxes();
#endif
        }

#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
        private Key mappedKey;
        private bool toggleHeld;
        private bool upHeld;
        private bool downHeld;
        private bool tabHeld;
        private bool wasTyping;

        public void Enable() => InputSystem.onEvent += OnInputEvent;

        public void Disable()
        {
            InputSystem.onEvent -= OnInputEvent;
            togglePressed = false;
            pendingNavigation = ConsoleNavigation.None;
            toggleHeld = false;
            upHeld = false;
            downHeld = false;
            tabHeld = false;
            wasTyping = false;
        }

        private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
        {
            if (InputState.currentUpdateType == InputUpdateType.Editor) return;
            if (device is not Keyboard keyboard) return;

            bool isState = eventPtr.IsA<StateEvent>() || eventPtr.IsA<DeltaStateEvent>();
            if (isState)
            {
                TrackToggle(keyboard, eventPtr);
                TrackNavigation(keyboard, eventPtr);
            }
            if ((isState || eventPtr.IsA<TextEvent>()) && isTyping()) eventPtr.handled = true;
        }

        private void TrackToggle(Keyboard keyboard, InputEventPtr eventPtr)
        {
            if (mappedKey != Key.None && WasPressed(keyboard, mappedKey, eventPtr, ref toggleHeld)) togglePressed = true;
        }

        private void TrackNavigation(Keyboard keyboard, InputEventPtr eventPtr)
        {
            bool up = WasPressed(keyboard, Key.UpArrow, eventPtr, ref upHeld);
            bool down = WasPressed(keyboard, Key.DownArrow, eventPtr, ref downHeld);
            bool tab = WasPressed(keyboard, Key.Tab, eventPtr, ref tabHeld);
            if (!isTyping()) return;

            if (up) pendingNavigation = ConsoleNavigation.Up;
            else if (down) pendingNavigation = ConsoleNavigation.Down;
            else if (tab && !IsAltHeld(keyboard, eventPtr)) pendingNavigation = ConsoleNavigation.Complete;
        }

        private static bool WasPressed(Keyboard keyboard, Key key, InputEventPtr eventPtr, ref bool wasHeld)
        {
            if (!keyboard[key].ReadValueFromEvent(eventPtr, out float value)) return false;

            bool held = value > 0.5f;
            bool pressed = held && !wasHeld;
            wasHeld = held;
            return pressed;
        }

        private static bool IsAltHeld(Keyboard keyboard, InputEventPtr eventPtr)
        {
            return (keyboard.leftAltKey.ReadValueFromEvent(eventPtr, out float left) && left > 0.5f)
                || (keyboard.rightAltKey.ReadValueFromEvent(eventPtr, out float right) && right > 0.5f);
        }

        private static void ReleaseHeldKeys()
        {
            for (int i = 0; i < InputSystem.devices.Count; i++)
            {
                if (InputSystem.devices[i] is Keyboard keyboard) InputSystem.ResetDevice(keyboard);
            }
        }
#else
        public void Enable() { }
        public void Disable() => togglePressed = false;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        private static bool IsMouseActive()
        {
            if(Input.mouseScrollDelta != Vector2.zero) return true;
            for(int i = 0; i < 3; i++)
            {
                if(Input.GetMouseButton(i) || Input.GetMouseButtonUp(i)) return true;
            }
            return false;
        }
#endif
    }
}
