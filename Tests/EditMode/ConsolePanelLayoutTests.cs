using NUnit.Framework;
using UnityEngine;

namespace CG.Console.Tests
{
    public class ConsolePanelLayoutTests
    {
        private static readonly Vector2 minSize = new(100f, 50f);

        private SavedConsolePrefs prefs;
        private GameObject root;
        private RectTransform panel;

        [SetUp]
        public void SetUp()
        {
            prefs = new SavedConsolePrefs();
            root = new GameObject("Parent", typeof(RectTransform));
            ((RectTransform)root.transform).sizeDelta = new Vector2(1000f, 600f);
            panel = NewPanel();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            prefs.Dispose();
        }

        [Test]
        public void Create_KeepsThePanelWhereItWas()
        {
            panel.anchorMin = panel.anchorMax = panel.pivot = Vector2.zero;
            panel.anchoredPosition = new Vector2(20f, 30f);
            var before = new Vector3[4];
            panel.GetWorldCorners(before);

            var layout = new ConsolePanelLayout(panel, minSize);
            var after = new Vector3[4];
            panel.GetWorldCorners(after);

            for(int i = 0; i < 4; i++)
            {
                Assert.Less(Vector3.Distance(before[i], after[i]), 0.01f);
            }
            Assert.AreEqual(new Vector2(20f, -370f), layout.Position);
        }

        [Test]
        public void Move_StopsAtTheEdges()
        {
            var layout = new ConsolePanelLayout(panel, minSize);
            layout.MoveTo(new Vector2(-50f, 50f));
            Assert.AreEqual(Vector2.zero, layout.Position);
            layout.MoveTo(new Vector2(5000f, -5000f));
            Assert.AreEqual(new Vector2(700f, -400f), layout.Position);
        }

        [Test]
        public void Resize_StopsAtMinSizeAndTheEdges_WithoutMoving()
        {
            var layout = new ConsolePanelLayout(panel, minSize);
            layout.MoveTo(new Vector2(200f, -100f));
            layout.ResizeTo(Vector2.zero);
            Assert.AreEqual(minSize, layout.Size);
            layout.ResizeTo(new Vector2(5000f, 5000f));
            Assert.AreEqual(new Vector2(800f, 500f), layout.Size);
            Assert.AreEqual(new Vector2(200f, -100f), layout.Position);
        }

        [Test]
        public void KeepOnScreen_ShrinksToASmallerScreen()
        {
            var layout = new ConsolePanelLayout(panel, minSize);
            layout.Apply(new Vector2(600f, -300f), new Vector2(400f, 300f));
            ((RectTransform)root.transform).sizeDelta = new Vector2(300f, 200f);
            layout.KeepOnScreen();
            Assert.AreEqual(new Vector2(300f, 200f), layout.Size);
            Assert.AreEqual(Vector2.zero, layout.Position);
        }

        [Test]
        public void SaveAndLoad_RestoreOnANewPanel()
        {
            var layout = new ConsolePanelLayout(panel, minSize);
            layout.Apply(new Vector2(40f, -60f), new Vector2(500f, 250f));
            layout.Save();

            var next = new ConsolePanelLayout(NewPanel(), minSize);
            next.Load();
            Assert.AreEqual(new Vector2(40f, -60f), next.Position);
            Assert.AreEqual(new Vector2(500f, 250f), next.Size);
        }

        [Test]
        public void Load_WithNothingSaved_ChangesNothing()
        {
            var layout = new ConsolePanelLayout(panel, minSize);
            Vector2 position = layout.Position;
            layout.Load();
            Assert.AreEqual(position, layout.Position);
            Assert.AreEqual(new Vector2(300f, 200f), layout.Size);
        }

        [Test]
        public void Reset_GoesBackAndForgets()
        {
            var layout = new ConsolePanelLayout(panel, minSize);
            Vector2 position = layout.Position;
            layout.Apply(Vector2.zero, new Vector2(500f, 250f));
            layout.Save();
            layout.Reset();
            Assert.AreEqual(position, layout.Position);
            Assert.AreEqual(new Vector2(300f, 200f), layout.Size);
            Assert.IsFalse(PlayerPrefs.HasKey(ConsoleStorage.k_LayoutKey));
        }

        private RectTransform NewPanel()
        {
            var rect = (RectTransform)new GameObject("Panel", typeof(RectTransform)).transform;
            rect.SetParent(root.transform, false);
            rect.sizeDelta = new Vector2(300f, 200f);
            return rect;
        }
    }
}
