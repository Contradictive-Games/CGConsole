using System;
using UnityEngine;

namespace CG.Console
{
    internal sealed class ConsolePanelLayout
    {
        [Serializable]
        internal sealed class Data
        {
            public Vector2 Position;
            public Vector2 Size;
        }

        private readonly RectTransform panel;
        private readonly RectTransform parent;
        private readonly Vector2 minSize;
        private readonly Vector2 defaultPosition;
        private readonly Vector2 defaultSize;

        public RectTransform Parent => parent;
        public Vector2 Position => panel.anchoredPosition;
        public Vector2 Size => panel.sizeDelta;

        public ConsolePanelLayout(RectTransform panel, Vector2 minSize)
        {
            this.panel = panel;
            this.minSize = minSize;

            parent = (RectTransform)panel.parent;

            Rect rect = panel.rect;
            Vector2 topLeft = (Vector2)panel.localPosition + new Vector2(rect.xMin, rect.yMax);
            defaultPosition = topLeft - new Vector2(parent.rect.xMin, parent.rect.yMax);
            defaultSize = rect.size;

            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0f, 1f);
            Apply(defaultPosition, defaultSize);
        }

        public void Apply(Vector2 position, Vector2 size)
        {
            Vector2 available = parent.rect.size;
            size = ClampSize(size, minSize, available);
            panel.sizeDelta = size;
            panel.anchoredPosition = ClampPosition(position, size, available);
        }

        public void MoveTo(Vector2 position) => Apply(position, Size);

        public void ResizeTo(Vector2 size)
        {
            Vector2 available = parent.rect.size;
            var room = new Vector2(available.x - Position.x, available.y + Position.y);
            Apply(Position, ClampSize(size, minSize, room));
        }

        public void KeepOnScreen() => Apply(Position, Size);

        public void Load()
        {
            var data = ConsoleStorage.Load<Data>(ConsoleStorage.k_LayoutKey);
            if(data.Size.x > 0f && data.Size.y > 0f) Apply(data.Position, data.Size);
        }

        public void Save()
        {
            ConsoleStorage.Save(ConsoleStorage.k_LayoutKey, new Data { Position = Position, Size = Size });
        }

        public void Reset()
        {
            ConsoleStorage.Delete(ConsoleStorage.k_LayoutKey);
            Apply(defaultPosition, defaultSize);
        }

        public static Vector2 ClampSize(Vector2 size, Vector2 min, Vector2 max)
        {
            return Vector2.Max(Vector2.Min(size, max), Vector2.Max(min, max));
        }

        public static Vector2 ClampPosition(Vector2 position, Vector2 size, Vector2 available)
        {
            float x = Mathf.Clamp(position.x, 0f, Mathf.Max(0f, available.x - size.x));
            float y = Mathf.Clamp(position.y, Mathf.Max(0f, size.y - available.y), 0f);
            return new Vector2(x, y);
        }
    }
}
