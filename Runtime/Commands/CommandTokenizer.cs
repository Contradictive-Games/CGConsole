using System.Collections.Generic;

namespace CG.Console
{
    internal static class CommandTokenizer
    {
        public static bool TrySplitWords(string input, List<string> results, out string error)
        {
            error = null;
            int i = 0;
            while(i < input.Length)
            {
                if(char.IsWhiteSpace(input[i]))
                {
                    i++;
                    continue;
                }

                if(input[i] == '"')
                {
                    int end = input.IndexOf('"', i + 1);
                    if(end < 0)
                    {
                        error = "Missing a closing \"";
                        return false;
                    }
                    results.Add(input.Substring(i + 1, end - i - 1));
                    i = end + 1;
                    continue;
                }

                int start = i;
                int depth = 0;
                bool grouped = input[i] == '(';
                bool quoted = false;
                while(i < input.Length && (depth > 0 || quoted || !char.IsWhiteSpace(input[i])))
                {
                    if(grouped) Track(input[i], ref depth, ref quoted);
                    i++;
                }

                if(depth > 0 || quoted)
                {
                    error = quoted ? "Missing a closing \"" : "Missing a closing )";
                    return false;
                }
                results.Add(input.Substring(start, i - start));
            }
            return true;
        }

        public static List<string> SplitValues(string text)
        {
            var results = new List<string>();
            text = TrimParentheses(text.Trim());

            int start = 0;
            int depth = 0;
            bool quoted = false;
            for(int i = 0; i < text.Length; i++)
            {
                if(text[i] == ',' && depth == 0 && !quoted)
                {
                    results.Add(text.Substring(start, i - start).Trim());
                    start = i + 1;
                    continue;
                }
                Track(text[i], ref depth, ref quoted);
            }
            results.Add(text.Substring(start).Trim());
            return results;
        }

        public static string TrimQuotes(string text)
        {
            bool quoted = text.Length >= 2 && text[0] == '"' && text[text.Length - 1] == '"';
            return quoted ? text.Substring(1, text.Length - 2) : text;
        }

        private static string TrimParentheses(string text)
        {
            if(text.Length < 2 || text[0] != '(') return text;

            int depth = 0;
            bool quoted = false;
            for(int i = 0; i < text.Length; i++)
            {
                Track(text[i], ref depth, ref quoted);
                if(depth == 0) return i == text.Length - 1 ? text.Substring(1, text.Length - 2) : text;
            }
            return text;
        }

        private static void Track(char character, ref int depth, ref bool quoted)
        {
            if(character == '"') quoted = !quoted;
            if(quoted) return;
            if(character == '(') depth++;
            if(character == ')') depth--;
        }
    }
}
