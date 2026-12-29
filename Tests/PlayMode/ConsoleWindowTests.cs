using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CG.Console.Tests
{
    public class ConsoleWindowTests
    {
        private ConsoleRig rig;

        [SetUp]
        public void SetUp() => rig = new ConsoleRig(maxLines: 5);

        [TearDown]
        public void TearDown() => rig.Dispose();

        [UnityTest]
        public IEnumerator Log_ShowsAsALine()
        {
            Debug.Log("hello console");
            yield return null;
            StringAssert.Contains("hello console", rig.LastLine());
        }

        [UnityTest]
        public IEnumerator Lines_StopAtMaxLines_KeepingTheNewest()
        {
            for(int i = 0; i < 12; i++)
            {
                Debug.Log($"line {i}");
            }
            yield return null;
            Assert.AreEqual(5, rig.VisibleLines());
            StringAssert.Contains("line 11", rig.LastLine());
        }

        [UnityTest]
        public IEnumerator Clear_RemovesEveryLine()
        {
            Debug.Log("one");
            yield return null;
            ConsoleCommands.TryExecute("clear");
            yield return null;
            Assert.AreEqual(0, rig.VisibleLines());
        }

        [UnityTest]
        public IEnumerator Submit_RunsTheCommandAndClearsTheField()
        {
            yield return null;
            rig.Input.text = "clear";
            rig.Input.onSubmit.Invoke(rig.Input.text);
            Assert.IsEmpty(rig.Input.text);
        }

        [UnityTest]
        public IEnumerator Submit_BadCommand_KeepsTheTextAndShowsWhy()
        {
            yield return null;
            rig.Input.text = "cgtest_missing";
            rig.Input.onSubmit.Invoke(rig.Input.text);
            yield return null;
            Assert.AreEqual("cgtest_missing", rig.Input.text);
            StringAssert.Contains("was not found", rig.LastLine());
        }

        [UnityTest]
        public IEnumerator Typing_ShowsSuggestions_UntilASpace()
        {
            yield return null;
            rig.Input.text = "intkey";
            Assert.IsTrue(rig.Popup.activeSelf);
            StringAssert.Contains("set_intkey", rig.PopupText.text);

            rig.Input.text = "set_intkey ";
            Assert.IsFalse(rig.Popup.activeSelf);
        }

        [UnityTest]
        public IEnumerator SecondWindow_DestroysItself()
        {
            yield return null;
            using(var second = new ConsoleRig())
            {
                yield return null;
                Assert.IsTrue(second.Window == null);
                Assert.AreSame(rig.Window, ConsoleWindow.Instance);
            }
        }
    }
}
