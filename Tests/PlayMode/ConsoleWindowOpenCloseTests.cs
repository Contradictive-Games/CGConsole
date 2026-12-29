using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;

namespace CG.Console.Tests
{
    public class ConsoleWindowOpenCloseTests
    {
        private ConsoleRig rig;

        [TearDown]
        public void TearDown() => rig?.Dispose();

        [UnityTest]
        public IEnumerator OpenOnEnable_DecidesHowItStarts([Values] bool openOnEnable)
        {
            rig = new ConsoleRig(openOnEnable: openOnEnable);
            yield return null;
            Assert.AreEqual(openOnEnable, rig.Window.IsOpen);
            Assert.AreEqual(openOnEnable ? 1f : 0f, Group.alpha);
            Assert.AreEqual(openOnEnable, Group.blocksRaycasts);
            Assert.AreEqual(openOnEnable, Group.interactable);
            yield return null;
            yield return null;
            yield return null;
            Assert.AreEqual(openOnEnable, rig.Input.isFocused);
        }

        [UnityTest]
        public IEnumerator CloseButton_ClosesAndStaysActive()
        {
            rig = new ConsoleRig();
            yield return null;
            rig.CloseButton.onClick.Invoke();
            Assert.IsFalse(rig.Window.IsOpen);
            Assert.AreEqual(0f, Group.alpha);
            Assert.IsTrue(rig.Window.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator Open_FocusesInput_AndCloseReleasesIt()
        {
            rig = new ConsoleRig(openOnEnable: false);
            yield return null;
            Assert.IsFalse(ConsoleWindow.IsTyping);

            rig.Window.Open();
            Assert.IsTrue(ConsoleWindow.IsTyping);
            yield return null;
            yield return null;
            yield return null;
            yield return null;
            Assert.IsTrue(rig.Input.isFocused);
            Assert.IsTrue(ConsoleWindow.IsTyping);

            rig.Window.Close();
            Assert.IsFalse(ConsoleWindow.IsTyping);
            Assert.IsFalse(rig.Input.isFocused);
            Assert.IsNull(EventSystem.current.currentSelectedGameObject);
        }

        [UnityTest]
        public IEnumerator LosingFocus_StopsTyping()
        {
            rig = new ConsoleRig();
            for(int i = 0; i < 5; i++)
            {
                yield return null;
            }
            EventSystem.current.SetSelectedGameObject(null);
            yield return null;
            Assert.IsTrue(rig.Window.IsOpen);
            Assert.IsFalse(ConsoleWindow.IsTyping);
        }

        [UnityTest]
        public IEnumerator LogsWhileClosed_ShowOnOpen()
        {
            rig = new ConsoleRig(maxLines: 3, openOnEnable: false);
            yield return null;
            for(int i = 0; i < 6; i++)
            {
                Debug.Log($"hidden {i}");
            }
            yield return null;
            Assert.AreEqual(0, rig.VisibleLines());

            rig.Window.Open();
            yield return null;
            Assert.AreEqual(3, rig.VisibleLines());
            StringAssert.Contains("hidden 5", rig.LastLine());
        }

        [UnityTest]
        public IEnumerator Lines_AreReused()
        {
            rig = new ConsoleRig(maxLines: 4);
            for(int i = 0; i < 20; i++)
            {
                Debug.Log($"line {i}");
                yield return null;
            }
            Assert.AreEqual(4, rig.Output.childCount);
        }

        [UnityTest]
        public IEnumerator OpenChanged_FiresOncePerChange()
        {
            rig = new ConsoleRig(openOnEnable: false);
            yield return null;
            var changes = new List<bool>();
            void Record(bool open) => changes.Add(open);

            ConsoleWindow.OpenChanged += Record;
            rig.Window.Open();
            rig.Window.Open();
            rig.Window.Toggle();
            rig.Window.Close();
            ConsoleWindow.OpenChanged -= Record;
            CollectionAssert.AreEqual(new[] { true, false }, changes);
        }

        [UnityTest]
        public IEnumerator SetActive_StillOpensAndCloses()
        {
            rig = new ConsoleRig();
            yield return null;
            rig.Window.gameObject.SetActive(false);
            Assert.IsFalse(rig.Window.IsOpen);
            rig.Window.gameObject.SetActive(true);
            Assert.IsTrue(rig.Window.IsOpen);
            for(int i = 0; i < 4; i++)
            {
                yield return null;
            }
            Assert.IsTrue(rig.Input.isFocused);
        }

        [UnityTest]
        public IEnumerator Open_OnAnInactiveObject_TurnsItOn()
        {
            rig = new ConsoleRig(openOnEnable: false);
            yield return null;
            rig.Window.gameObject.SetActive(false);
            rig.Window.Open();
            Assert.IsTrue(rig.Window.IsOpen);
        }

        private CanvasGroup Group => rig.Window.GetComponent<CanvasGroup>();
    }
}
