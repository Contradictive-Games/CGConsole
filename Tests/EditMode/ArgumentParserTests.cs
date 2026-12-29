using System;
using NUnit.Framework;
using UnityEngine;

namespace CG.Console.Tests
{
    public class ArgumentParserTests
    {
        [Serializable]
        private struct Damage
        {
            public int Amount;
            public TestElement Element;
            [SerializeField] private string source;
            public string Source => source;
        }

        private struct Nested
        {
            public string Name;
            public Vector2 Point;
        }

        private readonly struct Percent
        {
            public readonly float Value;

            public Percent(float value)
            {
                if(value > 100f) throw new ArgumentException("too big");
                Value = value;
            }
        }

        private readonly struct SelfCopy
        {
            public readonly int Value;
            public SelfCopy(SelfCopy other) => Value = other.Value;
        }

        [Test]
        public void SimpleTypes()
        {
            Assert.AreEqual(5, Parse<int>("5"));
            Assert.AreEqual(1.5f, Parse<float>("1.5"));
            Assert.AreEqual(1.5m, Parse<decimal>("1.5"));
            Assert.AreEqual(true, Parse<bool>("TRUE"));
            Assert.AreEqual("a b", Parse<string>("a b"));
            Assert.AreEqual(TestElement.Ice, Parse<TestElement>("ice"));
            Assert.AreEqual(7, Parse<int?>("7"));
        }

        [Test]
        public void UnityStructs()
        {
            Assert.AreEqual(new Vector3(1f, 2.5f, -3f), Parse<Vector3>("1,2.5,-3"));
            Assert.AreEqual(new Vector3(1f, 2f, 0f), Parse<Vector3>("(1, 2)"));
            Assert.AreEqual(new Vector2(1f, 2f), Parse<Vector2>("(1, 2)"));
            Assert.AreEqual(new Vector2Int(1, 2), Parse<Vector2Int>("1,2"));
            Assert.AreEqual(new Vector3Int(1, 2, 3), Parse<Vector3Int>("1,2,3"));
            Assert.AreEqual(new Quaternion(0f, 0f, 0f, 1f), Parse<Quaternion>("0,0,0,1"));
            Assert.AreEqual(new Rect(1f, 2f, 3f, 4f), Parse<Rect>("1,2,3,4"));
            Assert.AreEqual(new Bounds(Vector3.one, Vector3.one * 2f), Parse<Bounds>("(1,1,1),(2,2,2)"));
        }

        [Test]
        public void Colors()
        {
            Assert.AreEqual(Color.red, Parse<Color>("red"));
            Assert.AreEqual(Color.green, Parse<Color>("#00FF00"));
            Assert.AreEqual(new Color(0f, 0.5f, 1f, 1f), Parse<Color>("0,0.5,1"));
            Assert.AreEqual(new Color(0f, 0.5f, 1f, 0.25f), Parse<Color>("(0, 0.5, 1, 0.25)"));
            Assert.AreEqual(new Color32(255, 0, 0, 255), Parse<Color32>("#FF0000"));
        }

        [Test]
        public void CustomStruct_UsesFieldsInOrder()
        {
            var damage = Parse<Damage>("(25, fire, \"big, red dragon\")");
            Assert.AreEqual(25, damage.Amount);
            Assert.AreEqual(TestElement.Fire, damage.Element);
            Assert.AreEqual("big, red dragon", damage.Source);
        }

        [Test]
        public void NestedStruct()
        {
            var nested = Parse<Nested>("(spawn, (1, 2))");
            Assert.AreEqual("spawn", nested.Name);
            Assert.AreEqual(new Vector2(1f, 2f), nested.Point);
        }

        [Test]
        public void ConstructorStruct()
        {
            Assert.AreEqual(50f, Parse<Percent>("50").Value);
            Assert.AreEqual("too big", Fail<Percent>("101"));
        }

        [Test]
        public void CopyConstructor_DoesNotRecurse()
        {
            Assert.AreEqual(3, Parse<SelfCopy>("3").Value);
        }

        [Test]
        public void Errors_SayWhatIsWrong()
        {
            StringAssert.Contains("x, y, z", Fail<Vector3>("1,2,3,4"));
            StringAssert.Contains("got 1", Fail<Vector3>("1"));
            StringAssert.Contains("`b`", Fail<Vector3>("1,b,3"));
            StringAssert.Contains("Fire|Ice|Lightning", Fail<TestElement>("water"));
            StringAssert.Contains("color", Fail<Color>("nope"));
            StringAssert.Contains("Int32", Fail<int>("1.5"));
        }

        [Test]
        public void Describe_ListsChoicesAndValues()
        {
            Assert.AreEqual("Fire|Ice|Lightning", ArgumentParser.Describe(typeof(TestElement)));
            Assert.AreEqual("Vector3(x, y, z)", ArgumentParser.Describe(typeof(Vector3)));
            Assert.AreEqual("Damage(Amount, Element, source)", ArgumentParser.Describe(typeof(Damage)));
            Assert.AreEqual("Int32", ArgumentParser.Describe(typeof(int)));
        }

        private static T Parse<T>(string text)
        {
            Assert.IsTrue(ArgumentParser.TryParse(text, typeof(T), out object value, out string error), error);
            Assert.IsNull(error);
            return (T)value;
        }

        private static string Fail<T>(string text)
        {
            Assert.IsFalse(ArgumentParser.TryParse(text, typeof(T), out _, out string error));
            return error;
        }
    }
}
