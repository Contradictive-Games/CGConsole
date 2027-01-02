using UnityEngine;

namespace CG.Console
{
    internal static class Extensions
    {
        internal static ConsoleColorPart ToColorPart(this LogType type) => type switch
        {
            LogType.Warning => ConsoleColorPart.Warning,
            LogType.Error => ConsoleColorPart.Error,
            LogType.Exception => ConsoleColorPart.Exception,
            LogType.Assert => ConsoleColorPart.Assert,
            _ => ConsoleColorPart.Log
        };

        internal static Color GetColor(this ConsoleWindowSettings settings, ConsoleColorPart part) => part switch
        {
            ConsoleColorPart.Background => settings.BackgroundColor,
            ConsoleColorPart.TopBar => settings.TopBarColor,
            ConsoleColorPart.Input => settings.InputFieldBackgroundColor,
            ConsoleColorPart.InputText => settings.InputTextColor,
            ConsoleColorPart.Placeholder => settings.PlaceHolderTextColor,
            ConsoleColorPart.Warning => settings.WarningColor,
            ConsoleColorPart.Error => settings.ErrorColor,
            ConsoleColorPart.Exception => settings.ExceptionColor,
            ConsoleColorPart.Assert => settings.AssertColor,
            ConsoleColorPart.Suggestion => settings.SelectedSuggestionColor,
            _ => settings.NormalColor
        };

        internal static LogType ToLogType(this ResponseType type) => type switch
        {
            ResponseType.Success => LogType.Assert,
            ResponseType.Info => LogType.Log,
            ResponseType.Invalid => LogType.Warning,
            _ => LogType.Error
        };
    }
}
