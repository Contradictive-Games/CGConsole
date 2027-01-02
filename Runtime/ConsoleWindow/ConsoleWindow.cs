using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CG.Console
{
    [DefaultExecutionOrder(-1000)]
    [AddComponentMenu(Globals.k_PACKAGE_NAME + "/Console Window")]
    public class ConsoleWindow : MonoBehaviour, ICommandProvider
    {
        private enum ResetTarget { All, Look, Layout }

        private readonly struct LogEntry
        {
            public readonly string Message;
            public readonly LogType Type;

            public LogEntry(string message, LogType type)
            {
                Message = message;
                Type = type;
            }
        }

        public static ConsoleWindow Instance { get; private set; }
        public static bool IsTyping => Instance != null && Instance.HasInputFocus;
        public static event Action<bool> OpenChanged;

        [Header("Console Components")]
        [SerializeField] private TMP_InputField consoleInput;
        [SerializeField] private RectTransform consoleOutputContainer;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private TMP_Text consoleOutputPrefab;

        [Header("Window")]
        [Tooltip("The panel that gets moved and resized. Leave empty if this component is on the panel itself")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private Graphic topBar;
        [SerializeField] private Button closeButton;
        [SerializeField] private Vector2 minSize = new(400f, 200f);
        [Tooltip("Open the console whenever this GameObject is enabled. Turn off to start closed and wait for the toggle key")]
        [SerializeField] private bool openOnEnable = true;

        [Header("Auto-Complete")]
        [SerializeField] private bool autoCompleteEnabled = true;
        [SerializeField] private GameObject autoCompletePopup;
        [SerializeField] private TMP_Text autoCompleteText;

        [Header("Settings")]
        public ConsoleWindowSettings Settings;

        private readonly Queue<LogEntry> pendingLogs = new();
        private ConsolePackageSettings packageSettings;
        private ConsoleOutputPool output;
        private ConsoleInput input;
        private ConsoleLook look;
        private CanvasGroup canvasGroup;
        private Graphic background;
        private string lastInputText = "";
        private int focusUntilFrame = -1;
        private int ignoreCharactersUntilFrame = -1;
        private int caretAtEndUntilFrame = -1;
        private bool canAutoComplete;
        private readonly List<string> history = new();
        private List<string> suggestions = new();
        private int historyIndex = -1;
        private int suggestionIndex = -1;
        private ConsoleNavigation pendingNavigation;

        public bool IsOpen { get; private set; }
        internal ConsolePanelLayout Layout { get; private set; }

        private bool HasInputFocus => IsOpen && consoleInput != null
            && (consoleInput.isFocused || Time.frameCount <= focusUntilFrame);

        #region Initialization

        protected virtual void Awake()
        {
            if(!ConsoleCommands.IsAvailable || (Instance != null && Instance != this))
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if(transform.parent == null) DontDestroyOnLoad(gameObject);

            if(Settings == null)
            {
                Debug.LogWarning($"[{Globals.k_PACKAGE_NAME}]: No ConsoleWindowSettings assigned, using defaults");
                Settings = ScriptableObject.CreateInstance<ConsoleWindowSettings>();
            }

            if(consoleOutputPrefab == null) consoleOutputPrefab = CreateOutputPrefab();
            if(panel == null && !TryGetComponent(out Canvas _)) panel = transform as RectTransform;
            if(panel != null) background = panel.GetComponent<Graphic>();
            if(!TryGetComponent(out canvasGroup)) canvasGroup = gameObject.AddComponent<CanvasGroup>();

            packageSettings = ConsolePackageSettings.GetOrCreateSettings();
            input = new ConsoleInput(() => HasInputFocus);
            look = ConsoleStorage.Load<ConsoleLook>(ConsoleStorage.k_LookKey);
            if(consoleOutputContainer != null) output = new ConsoleOutputPool(consoleOutputPrefab, consoleOutputContainer);
            if(closeButton != null) closeButton.onClick.AddListener(Close);

            SetUpInputField();
            SetVisible(false);
        }

        private TMP_Text CreateOutputPrefab()
        {
            Debug.LogWarning($"[{Globals.k_PACKAGE_NAME}]: No output prefab assigned, using a basic one");
            var obj = new GameObject("consoleoutput");
            obj.SetActive(false);
            obj.transform.SetParent(transform, false);
            return obj.AddComponent<TextMeshProUGUI>();
        }

        private void SetUpInputField()
        {
            canAutoComplete = autoCompleteEnabled && autoCompletePopup != null && autoCompleteText != null;
            if(consoleInput == null) return;

            consoleInput.onSubmit.AddListener(OnCommandSubmitted);
            if(consoleInput.characterValidation == TMP_InputField.CharacterValidation.None)
            {
                consoleInput.onValidateInput ??= FilterCharacter;
            }

            consoleInput.onValueChanged.AddListener(OnInputFieldUpdated);
            HideSuggestions();
        }

        protected virtual void Start()
        {
            if(Instance != this) return;
            ApplyLook();
            if(panel == null || panel.parent is not RectTransform) return;

            Canvas.ForceUpdateCanvases();
            Layout = new ConsolePanelLayout(panel, minSize);
            Layout.Load();
        }

        #endregion


        #region Enable/Disable

        protected virtual void OnEnable()
        {
            if(Instance != this) return;
            Application.logMessageReceived += QueueLog;
            input.Enable();
            if(openOnEnable) Open();
        }

        protected virtual void OnDisable()
        {
            if(Instance != this) return;
            Close();
            input.Disable();
            Application.logMessageReceived -= QueueLog;
        }

        protected virtual void OnDestroy()
        {
            if(Instance == this) Instance = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            Instance = null;
            OpenChanged = null;
        }

        #endregion


        #region Open/Close

        public void Open()
        {
            if(!gameObject.activeSelf) gameObject.SetActive(true);
            if(IsOpen || Instance != this) return;

            IsOpen = true;
            SetVisible(true);
            Layout?.KeepOnScreen();
            FocusInput();
            OpenChanged?.Invoke(true);
        }

        public void Close()
        {
            if(!IsOpen) return;

            IsOpen = false;
            focusUntilFrame = -1;
            SetVisible(false);
            HideSuggestions();
            if(consoleInput != null)
            {
                consoleInput.DeactivateInputField();
                EventSystem events = EventSystem.current;
                if(events != null && !events.alreadySelecting && events.currentSelectedGameObject == consoleInput.gameObject)
                {
                    events.SetSelectedGameObject(null);
                }
            }
            OpenChanged?.Invoke(false);
        }

        public void Toggle()
        {
            if(IsOpen) Close();
            else Open();
        }

        internal void FocusInput()
        {
            if(IsOpen) focusUntilFrame = Time.frameCount + 2;
        }

        private void SetVisible(bool visible)
        {
            canvasGroup.alpha = visible ? look.GetOpacity(Settings) : 0f;
            canvasGroup.interactable = visible;
            canvasGroup.blocksRaycasts = visible;
        }

        protected virtual void Update()
        {
            if(Instance != this) return;

            input.SetToggleKey(packageSettings != null ? packageSettings.ToggleKey : KeyCode.BackQuote);
            pendingNavigation = input.ConsumeNavigation();
            if(input.ConsumeToggle()) ToggleFromKey();
            input.BlockGameInput();
        }

        private void ToggleFromKey()
        {
            bool typing = HasInputFocus;
            if(typing && packageSettings != null && ConsoleKeys.IsTypingKey(packageSettings.ToggleKey)) return;

            Toggle();
            ignoreCharactersUntilFrame = Time.frameCount + 1;
            if(typing) consoleInput.SetTextWithoutNotify(lastInputText);
        }

        private char FilterCharacter(string text, int index, char character)
        {
            return Time.frameCount <= ignoreCharactersUntilFrame ? '\0' : character;
        }

        #endregion


        #region LogHandling

        private void QueueLog(string message, string stackTrace, LogType type)
        {
            while(pendingLogs.Count > 0 && pendingLogs.Count >= Settings.MaxLines)
            {
                pendingLogs.Dequeue();
            }

            string trace = Settings.ShowStackTrace ? $" Stack Trace: {stackTrace}" : "";
            pendingLogs.Enqueue(new LogEntry($"[{DateTime.Now:HH:mm:ss}]: {message}{trace}", type));
        }

        protected virtual void LateUpdate()
        {
            if(!IsOpen) return;
            if(consoleInput != null)
            {
                Navigate(pendingNavigation);
                pendingNavigation = ConsoleNavigation.None;
                if(Time.frameCount <= caretAtEndUntilFrame) consoleInput.stringPosition = consoleInput.text.Length;
                lastInputText = consoleInput.text;
                if(!consoleInput.isFocused && Time.frameCount <= focusUntilFrame) consoleInput.ActivateInputField();
            }
            ShowPendingLogs();
        }

        private void ShowPendingLogs()
        {
            int count = pendingLogs.Count;
            if(count == 0 || output == null) return;

            for(int i = 0; i < count; i++)
            {
                LogEntry entry = pendingLogs.Dequeue();
                output.Add(entry.Message, entry.Type, Settings.MaxLines, look, Settings);
            }

            Canvas.ForceUpdateCanvases();
            if(scrollRect != null) scrollRect.verticalNormalizedPosition = 0f;
        }

        #endregion


        #region InputField Handling

        private void OnCommandSubmitted(string text)
        {
            CommandResponse response = ConsoleCommands.TryExecute(text);
            if(Settings.ShowCommandResponseLogs && !string.IsNullOrWhiteSpace(response.Message))
            {
                QueueLog(response.Message, "", response.ResponseType.ToLogType());
            }

            bool wasBrowsingHistory = historyIndex >= 0;
            AddToHistory(text);
            if(response.ResponseType == ResponseType.Success)
            {
                consoleInput.text = "";
                HideSuggestions();
                historyIndex = -1;
            }
            else if(wasBrowsingHistory) historyIndex = history.Count - 1;

            FocusInput();
        }

        private void AddToHistory(string text)
        {
            if(string.IsNullOrWhiteSpace(text)) return;
            if(history.Count == 0 || history[^1] != text) history.Add(text);
        }

        private void OnInputFieldUpdated(string text)
        {
            historyIndex = -1;
            suggestionIndex = -1;
            if(!canAutoComplete) return;

            if(text.Length == 0 || text.Contains(" "))
            {
                HideSuggestions();
                return;
            }

            suggestions = ConsoleCommands.GetCommandAutoComplete(text);
            autoCompletePopup.SetActive(suggestions.Count > 0);
            ShowSuggestions();
        }

        private void ShowSuggestions()
        {
            string list = string.Join("\n", suggestions);
            if(suggestionIndex >= 0 && autoCompleteText.richText)
            {
                int start = suggestionIndex;
                for(int i = 0; i < suggestionIndex; i++)
                {
                    start += suggestions[i].Length;
                }

                string color = ColorUtility.ToHtmlStringRGBA(look.GetColor(ConsoleColorPart.Suggestion, Settings));
                list = list.Insert(start + suggestions[suggestionIndex].Length, "</color>").Insert(start, $"<color=#{color}>");
            }
            autoCompleteText.SetText(list);
        }

        private void HideSuggestions()
        {
            suggestions.Clear();
            suggestionIndex = -1;
            if(canAutoComplete) autoCompletePopup.SetActive(false);
        }

        private void Navigate(ConsoleNavigation navigation)
        {
            if(navigation == ConsoleNavigation.None) return;

            if(navigation == ConsoleNavigation.Complete)
            {
                if(suggestionIndex < 0) CycleSuggestions(1);
                return;
            }

            int step = navigation == ConsoleNavigation.Up ? -1 : 1;
            if(suggestions.Count > 0) CycleSuggestions(step);
            else if(historyIndex >= 0 || consoleInput.text.Length == 0) CycleInput(history, ref historyIndex, step);
        }

        private void CycleSuggestions(int step)
        {
            if(suggestions.Count == 0) return;
            CycleInput(suggestions, ref suggestionIndex, step);
            ShowSuggestions();
        }

        private void CycleInput(List<string> options, ref int index, int step)
        {
            if(options.Count == 0) return;

            if(index < 0) index = step > 0 ? 0 : options.Count - 1;
            else index = (index + step + options.Count) % options.Count;

            consoleInput.SetTextWithoutNotify(options[index]);
            caretAtEndUntilFrame = Time.frameCount + 2;
        }

        #endregion


        #region Look

        private void ApplyLook()
        {
            SetColor(background, ConsoleColorPart.Background);
            SetColor(topBar, ConsoleColorPart.TopBar);
            if(consoleInput != null)
            {
                SetColor(consoleInput.targetGraphic, ConsoleColorPart.Input);
                SetColor(consoleInput.textComponent, ConsoleColorPart.InputText);
                SetColor(consoleInput.placeholder, ConsoleColorPart.Placeholder);
            }
            output?.Restyle(look, Settings);
            if(IsOpen) canvasGroup.alpha = look.GetOpacity(Settings);
        }

        private void SetColor(Graphic graphic, ConsoleColorPart part)
        {
            if(graphic != null) graphic.color = look.GetColor(part, Settings);
        }

        private CommandResponse SaveLook()
        {
            ConsoleStorage.Save(ConsoleStorage.k_LookKey, look);
            ApplyLook();
            return new CommandResponse(ResponseType.Success);
        }

        #endregion


        #region Commands

        [ConsoleCmd("clear", "Clear the console output")]
        private void Clear()
        {
            pendingLogs.Clear();
            output?.Clear();
        }

        [ConsoleCmd("console_color", "Set a console color, like: console_color background #202020")]
        private CommandResponse SetPartColor(ConsoleColorPart part, Color color)
        {
            look.SetColor(part, color);
            return SaveLook();
        }

        [ConsoleCmd("console_text_size", "Set the size of the output text")]
        private CommandResponse SetTextSize(int size)
        {
            if(look.TrySetTextSize(size)) return SaveLook();
            return new CommandResponse(ResponseType.Invalid,
                $"Text size must be {ConsoleLook.k_MinTextSize} to {ConsoleLook.k_MaxTextSize}");
        }

        [ConsoleCmd("console_opacity", "Set how see-through the console is, from 0.1 to 1")]
        private CommandResponse SetOpacity(float opacity)
        {
            if(look.TrySetOpacity(opacity)) return SaveLook();
            return new CommandResponse(ResponseType.Invalid, "Opacity must be 0.1 to 1");
        }

        [ConsoleCmd("console_reset", "Reset the console's look, layout, or both")]
        private void ResetConsole(ResetTarget target = ResetTarget.All)
        {
            if(target != ResetTarget.Look) Layout?.Reset();
            if(target == ResetTarget.Layout) return;

            ConsoleStorage.Delete(ConsoleStorage.k_LookKey);
            look = new ConsoleLook();
            ApplyLook();
        }

        #endregion
    }
}
