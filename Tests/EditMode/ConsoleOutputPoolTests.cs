using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace CG.Console.Tests
{
    public class ConsoleOutputPoolTests
    {
        private GameObject root;
        private GameObject prefab;
        private RectTransform container;
        private ConsoleWindowSettings settings;
        private ConsoleLook look;
        private ConsoleOutputPool pool;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("Container", typeof(RectTransform));
            container = (RectTransform)root.transform;
            prefab = new GameObject("Line", typeof(RectTransform), typeof(TextMeshProUGUI));
            settings = ScriptableObject.CreateInstance<ConsoleWindowSettings>();
            look = new ConsoleLook();
            pool = new ConsoleOutputPool(prefab.GetComponent<TMP_Text>(), container);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(prefab);
            Object.DestroyImmediate(settings);
        }

        [Test]
        public void PastMaxLines_ReusesObjectsInOrder()
        {
            Add(10, 3);
            Assert.AreEqual(3, pool.Count);
            Assert.AreEqual(3, container.childCount);
            CollectionAssert.AreEqual(new[] { "7", "8", "9" }, Visible());
        }

        [Test]
        public void Clear_HidesLines_AndReusesThem()
        {
            Add(3, 3);
            Transform[] before = container.Cast<Transform>().ToArray();
            pool.Clear();
            Assert.AreEqual(0, pool.Count);
            Assert.IsEmpty(Visible());

            Add(3, 3);
            CollectionAssert.AreEquivalent(before, container.Cast<Transform>());
            CollectionAssert.AreEqual(new[] { "0", "1", "2" }, Visible());
        }

        [Test]
        public void LoweredMaxLines_HidesTheOldest()
        {
            Add(5, 5);
            pool.Add("new", LogType.Log, 2, look, settings);
            CollectionAssert.AreEqual(new[] { "4", "new" }, Visible());
        }

        [Test]
        public void Restyle_ChangesExistingLinesByType()
        {
            pool.Add("a", LogType.Log, 5, look, settings);
            pool.Add("b", LogType.Error, 5, look, settings);
            look.SetColor(ConsoleColorPart.Error, Color.blue);
            look.TrySetTextSize(40);
            pool.Restyle(look, settings);

            TMP_Text[] lines = container.GetComponentsInChildren<TMP_Text>();
            Assert.AreEqual(settings.NormalColor, lines[0].color);
            Assert.AreEqual(Color.blue, lines[1].color);
            Assert.AreEqual(40f, lines[1].fontSize);
        }

        private void Add(int count, int maxLines)
        {
            for(int i = 0; i < count; i++)
            {
                pool.Add(i.ToString(), LogType.Log, maxLines, look, settings);
            }
        }

        private string[] Visible() => container.GetComponentsInChildren<TMP_Text>().Select(t => t.text).ToArray();
    }
}
