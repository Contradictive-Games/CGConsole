using System;
using UnityEngine;
#if CG_CONSOLE_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace CG.Console
{
    internal sealed class ConsoleInput
    {
        private readonly Func<bool> isTyping;
        private KeyCode toggleKey;
        private bool togglePressed;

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
        private bool wasTyping;

        public void Enable() => InputSystem.onEvent += OnInputEvent;

        public void Disable()
        {
            InputSystem.onEvent -= OnInputEvent;
            togglePressed = false;
            toggleHeld = false;
            wasTyping = false;
        }

        private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
        {
            if (InputState.currentUpdateType == InputUpdateType.Editor) return;
            if (device is not Keyboard keyboard) return;

            bool isState = eventPtr.IsA<StateEvent>() || eventPtr.IsA<DeltaStateEvent>();
            if (isState) TrackToggle(keyboard, eventPtr);
            if ((isState || eventPtr.IsA<TextEvent>()) && isTyping()) eventPtr.handled = true;
        }

        private void TrackToggle(Keyboard keyboard, InputEventPtr eventPtr)
        {
            if (mappedKey == Key.None) return;
            if (!keyboard[mappedKey].ReadValueFromEvent(eventPtr, out float value)) return;

            bool held = value > 0.5f;
            if (held && !toggleHeld) togglePressed = true;
            toggleHeld = held;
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
