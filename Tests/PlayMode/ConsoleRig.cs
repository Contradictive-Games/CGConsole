using System;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace CG.Console.Tests
{
    internal sealed class ConsoleRig : IDisposable
    {
        private readonly GameObject eventSystem;

        public ConsoleWindow Window { get; }
        public TMP_InputField Input { get; }
        public RectTransform Output { get; }
        public GameObject Popup { get; }
        public TMP_Text PopupText { get; }
        public ConsoleWindowSettings Settings { get; }

        public ConsoleRig(int maxLines = 20)
        {
            eventSystem = new GameObject("EventSystem", typeof(EventSystem));

            var root = new GameObject("Console", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            root.SetActive(false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            RectTransform panel = Child("Panel", root.transform);
            panel.gameObject.AddComponent<Image>();
            Output = Child("Output", panel);
            Output.gameObject.AddComponent<VerticalLayoutGroup>();

            RectTransform field = Child("Input", panel);
            field.gameObject.AddComponent<Image>();
            RectTransform viewport = Child("Viewport", field);
            Input = field.gameObject.AddComponent<TMP_InputField>();
            Input.textViewport = viewport;
            Input.textComponent = Child("Text", viewport).gameObject.AddComponent<TextMeshProUGUI>();

            PopupText = Child("Popup", panel).gameObject.AddComponent<TextMeshProUGUI>();
            Popup = PopupText.gameObject;

            TMP_Text prefab = Child("Line", root.transform).gameObject.AddComponent<TextMeshProUGUI>();
            prefab.gameObject.SetActive(false);

            Settings = ScriptableObject.CreateInstance<ConsoleWindowSettings>();
            Settings.MaxLines = maxLines;

            Window = root.AddComponent<ConsoleWindow>();
            Window.Settings = Settings;
            Assign("consoleInput", Input);
            Assign("consoleOutputContainer", Output);
            Assign("consoleOutputPrefab", prefab);
            Assign("autoCompletePopup", Popup);
            Assign("autoCompleteText", PopupText);
            root.SetActive(true);
        }

        public int VisibleLines()
        {
            int count = 0;
            foreach(Transform child in Output)
            {
                if(child.gameObject.activeSelf) count++;
            }
            return count;
        }

        public string LastLine()
        {
            for(int i = Output.childCount - 1; i >= 0; i--)
            {
                Transform child = Output.GetChild(i);
                if(child.gameObject.activeSelf) return child.GetComponent<TMP_Text>().text;
            }
            return null;
        }

        public void Dispose()
        {
            if(Window != null) Object.DestroyImmediate(Window.gameObject);
            Object.DestroyImmediate(eventSystem);
            Object.DestroyImmediate(Settings);
        }

        private void Assign(string field, object value)
        {
            typeof(ConsoleWindow).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(Window, value);
        }

        private static RectTransform Child(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }
    }
}
