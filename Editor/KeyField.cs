using UnityEditor;
using UnityEngine;

namespace CG.Console.Editor
{
    internal static class KeyField
    {
        private const float k_ClearWidth = 50f;

        private static int listeningId;

        public static void Draw(GUIContent label, SerializedProperty property)
        {
            Rect rect = EditorGUI.PrefixLabel(EditorGUILayout.GetControlRect(), label);
            var keyRect = new Rect(rect.x, rect.y, rect.width - k_ClearWidth - 4f, rect.height);
            var clearRect = new Rect(keyRect.xMax + 4f, rect.y, k_ClearWidth, rect.height);

            int id = GUIUtility.GetControlID(FocusType.Keyboard, keyRect);
            bool listening = listeningId == id && GUIUtility.keyboardControl == id;

            if(listening && TryReadKey(Event.current, out KeyCode key))
            {
                if(key != KeyCode.Escape) SetKey(property, key);
                StopListening();
                Event.current.Use();
                listening = false;
            }

            string text = listening ? "Press a key *Esc to cancel*" : ((KeyCode)property.intValue).ToString();
            if(GUI.Button(keyRect, text))
            {
                listeningId = id;
                GUIUtility.keyboardControl = id;
            }

            if(GUI.Button(clearRect, "Clear"))
            {
                SetKey(property, KeyCode.None);
                StopListening();
            }
        }

        internal static bool TryReadKey(Event current, out KeyCode key)
        {
            key = current.keyCode;
            return current.type == EventType.KeyDown && key != KeyCode.None;
        }

        private static void SetKey(SerializedProperty property, KeyCode key)
        {
            property.intValue = (int)key;
            GUI.changed = true;
        }

        private static void StopListening()
        {
            listeningId = 0;
            GUIUtility.keyboardControl = 0;
        }
    }
}
