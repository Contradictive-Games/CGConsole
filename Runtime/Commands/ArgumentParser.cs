using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace CG.Console
{
    internal static class ArgumentParser
    {
        private const int k_MaxDepth = 8;

        public static bool TryParse(string text, Type type, out object value, out string error)
        {
            return TryParse(text, type, 0, out value, out error);
        }

        public static string Describe(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            if(type.IsEnum) return string.Join("|", Enum.GetNames(type));
            if(IsStruct(type)) return $"{type.Name}({DescribeValues(type)})";
            return type.Name;
        }

        private static bool TryParse(string text, Type type, int depth, out object value, out string error)
        {
            value = null;
            error = null;
            type = Nullable.GetUnderlyingType(type) ?? type;

            if(type == typeof(string))
            {
                value = text;
                return true;
            }

            bool isColor = type == typeof(Color) || type == typeof(Color32);
            if(isColor && text.IndexOf(',') < 0) return TryParseColor(text, type, out value, out error);
            if(IsStruct(type)) return TryParseStruct(text, type, depth, out value, out error);

            try
            {
                value = type.IsEnum
                    ? Enum.Parse(type, text, true)
                    : Convert.ChangeType(text, type, CultureInfo.InvariantCulture);
                return true;
            }
            catch(Exception)
            {
                error = type.IsEnum
                    ? $"`{text}` isn't one of {Describe(type)}"
                    : $"Failed to convert `{text}` to `{type.Name}`";
                return false;
            }
        }

        private static bool TryParseColor(string text, Type type, out object value, out string error)
        {
            value = null;
            error = null;
            if(!ColorUtility.TryParseHtmlString(text, out Color color))
            {
                error = $"`{text}` isn't a color. Use #RRGGBB, a name like red, or r,g,b from 0 to 1";
                return false;
            }
            value = type == typeof(Color32) ? (object)(Color32)color : color;
            return true;
        }

        private static bool TryParseStruct(string text, Type type, int depth, out object value, out string error)
        {
            value = null;
            error = null;
            if(depth >= k_MaxDepth)
            {
                error = $"`{type.Name}` is nested too deeply";
                return false;
            }

            List<string> parts = CommandTokenizer.SplitValues(text);

            foreach(ConstructorInfo constructor in GetConstructors(type))
            {
                Type[] types = constructor.GetParameters().Select(p => p.ParameterType).ToArray();
                if(types.Length != parts.Count) continue;
                if(!TryParseAll(parts, types, depth, out object[] args, out string reason))
                {
                    error ??= reason;
                    continue;
                }

                try
                {
                    value = constructor.Invoke(args);
                    error = null;
                    return true;
                }
                catch(TargetInvocationException e) when(e.InnerException != null)
                {
                    error = e.InnerException.Message;
                    return false;
                }
            }

            FieldInfo[] fields = GetFields(type);
            if(fields.Length == parts.Count)
            {
                Type[] types = fields.Select(f => f.FieldType).ToArray();
                if(TryParseAll(parts, types, depth, out object[] args, out string reason))
                {
                    object instance = Activator.CreateInstance(type);
                    for(int i = 0; i < fields.Length; i++)
                    {
                        fields[i].SetValue(instance, args[i]);
                    }
                    value = instance;
                    error = null;
                    return true;
                }
                error ??= reason;
            }

            error ??= $"`{type.Name}` takes ({DescribeValues(type)}), got {parts.Count} value(s)";
            return false;
        }

        private static bool TryParseAll(List<string> parts, Type[] types, int depth, out object[] values, out string error)
        {
            error = null;
            values = new object[types.Length];
            for(int i = 0; i < types.Length; i++)
            {
                string part = CommandTokenizer.TrimQuotes(parts[i]);
                if(!TryParse(part, types[i], depth + 1, out values[i], out error)) return false;
            }
            return true;
        }

        private static string DescribeValues(Type type)
        {
            FieldInfo[] fields = GetFields(type);
            if(fields.Length > 0) return string.Join(", ", fields.Select(f => f.Name));

            ConstructorInfo longest = GetConstructors(type).OrderByDescending(c => c.GetParameters().Length).FirstOrDefault();
            return longest == null ? "" : string.Join(", ", longest.GetParameters().Select(p => p.Name));
        }

        private static IEnumerable<ConstructorInfo> GetConstructors(Type type)
        {
            return type.GetConstructors()
                .Where(c => c.GetParameters().All(p => p.ParameterType != type && !p.ParameterType.IsByRef && !p.ParameterType.IsPointer))
                .OrderBy(c => c.MetadataToken);
        }

        private static FieldInfo[] GetFields(Type type)
        {
            return type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(f => f.IsPublic || f.IsDefined(typeof(SerializeField), false))
                .OrderBy(f => f.MetadataToken)
                .ToArray();
        }

        private static bool IsStruct(Type type) => type.IsValueType && !typeof(IConvertible).IsAssignableFrom(type);
    }
}
