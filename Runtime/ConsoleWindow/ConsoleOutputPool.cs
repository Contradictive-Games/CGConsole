using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CG.Console
{
    internal sealed class ConsoleOutputPool
    {
        private readonly struct Line
        {
            public readonly TMP_Text Text;
            public readonly LogType Type;

            public Line(TMP_Text text, LogType type)
            {
                Text = text;
                Type = type;
            }
        }

        private readonly TMP_Text prefab;
        private readonly RectTransform container;
        private readonly Queue<Line> lines = new();
        private readonly Stack<TMP_Text> free = new();

        public int Count => lines.Count;

        public ConsoleOutputPool(TMP_Text prefab, RectTransform container)
        {
            this.prefab = prefab;
            this.container = container;
        }

        public void Add(string message, LogType type, int maxLines, ConsoleLook look, ConsoleWindowSettings settings)
        {
            while(lines.Count > 0 && lines.Count >= maxLines)
            {
                Release(lines.Dequeue());
            }

            TMP_Text text = free.Count > 0 ? free.Pop() : Object.Instantiate(prefab, container);
            text.transform.SetAsLastSibling();
            text.gameObject.SetActive(true);

            var line = new Line(text, type);
            Style(line, look, settings);
            text.SetText(message);
            lines.Enqueue(line);
        }

        public void Clear()
        {
            while(lines.Count > 0)
            {
                Release(lines.Dequeue());
            }
        }

        public void Restyle(ConsoleLook look, ConsoleWindowSettings settings)
        {
            foreach(Line line in lines)
            {
                Style(line, look, settings);
            }
        }

        private void Release(Line line)
        {
            line.Text.gameObject.SetActive(false);
            free.Push(line.Text);
        }

        private static void Style(Line line, ConsoleLook look, ConsoleWindowSettings settings)
        {
            line.Text.color = look.GetColor(line.Type.ToColorPart(), settings);
            line.Text.fontSize = look.GetTextSize(settings);
        }
    }
}
