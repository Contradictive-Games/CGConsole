using System;
using UnityEngine;

namespace CG.Console.Tests
{
    internal sealed class SavedConsolePrefs : IDisposable
    {
        private readonly string layout = PlayerPrefs.GetString(ConsoleStorage.k_LayoutKey, "");
        private readonly string look = PlayerPrefs.GetString(ConsoleStorage.k_LookKey, "");

        public SavedConsolePrefs()
        {
            ConsoleStorage.Delete(ConsoleStorage.k_LayoutKey);
            ConsoleStorage.Delete(ConsoleStorage.k_LookKey);
        }

        public void Dispose()
        {
            Restore(ConsoleStorage.k_LayoutKey, layout);
            Restore(ConsoleStorage.k_LookKey, look);
        }

        private static void Restore(string key, string json)
        {
            if(json.Length == 0) ConsoleStorage.Delete(key);
            else PlayerPrefs.SetString(key, json);
        }
    }
}
