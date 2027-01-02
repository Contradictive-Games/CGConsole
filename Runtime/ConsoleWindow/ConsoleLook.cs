using System;
using System.Collections.Generic;
using UnityEngine;

namespace CG.Console
{
    public enum ConsoleColorPart
    {
        Background,
        TopBar,
        Input,
        InputText,
        Placeholder,
        Log,
        Warning,
        Error,
        Exception,
        Assert,
        Suggestion
    }

    [Serializable]
    internal sealed class ConsoleLook
    {
        [Serializable]
        private struct ColorOverride
        {
            public ConsoleColorPart Part;
            public Color Color;
        }

        public const int k_MinTextSize = 8;
        public const int k_MaxTextSize = 72;
        public const float k_MinOpacity = 0.1f;

        [SerializeField] private List<ColorOverride> colors = new();
        [SerializeField] private int textSize;
        [SerializeField] private float opacity;

        public int GetTextSize(ConsoleWindowSettings settings) => textSize > 0 ? textSize : settings.TextSize;
        public float GetOpacity(ConsoleWindowSettings settings) => opacity > 0f ? opacity : settings.Opacity;

        public Color GetColor(ConsoleColorPart part, ConsoleWindowSettings settings)
        {
            for(int i = 0; i < colors.Count; i++)
            {
                if(colors[i].Part == part) return colors[i].Color;
            }

            return settings.GetColor(part);
        }

        public void SetColor(ConsoleColorPart part, Color color)
        {
            colors.RemoveAll(c => c.Part == part);
            colors.Add(new ColorOverride { Part = part, Color = color });
        }

        public bool TrySetTextSize(int size)
        {
            if(size < k_MinTextSize || size > k_MaxTextSize) return false;
            textSize = size;
            return true;
        }

        public bool TrySetOpacity(float value)
        {
            if(!(value >= k_MinOpacity && value <= 1f)) return false;
            opacity = value;
            return true;
        }
    }
}
