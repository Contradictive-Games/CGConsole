using System;
using UnityEngine;

namespace CG.Console
{
    internal static class ConsoleStorage
    {
        public const string k_LayoutKey = "CGConsole.Layout";
        public const string k_LookKey = "CGConsole.Look";

        public static T Load<T>(string key) where T : class, new()
        {
            string json = PlayerPrefs.GetString(key, "");
            if(string.IsNullOrEmpty(json)) return new T();

            try
            {
                return JsonUtility.FromJson<T>(json) ?? new T();
            }
            catch (ArgumentException)
            {
                return new T();
            }
        }

        public static void Save(string key, object data)
        {
            PlayerPrefs.SetString(key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static void Delete(string key)
        {
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }
    }
}
