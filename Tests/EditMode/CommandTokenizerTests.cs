using System.Collections.Generic;
using NUnit.Framework;

namespace CG.Console.Tests
{
    public class CommandTokenizerTests
    {
        [TestCase("give sword 5", new[] { "give", "sword", "5" })]
        [TestCase("  give   sword  ", new[] { "give", "sword" })]
        [TestCase("say \"hello there\" 1", new[] { "say", "hello there", "1" })]
        [TestCase("say \"\"", new[] { "say", "" })]
        [TestCase("say it's :)", new[] { "say", "it's", ":)" })]
        [TestCase("save {\"a\":1}", new[] { "save", "{\"a\":1}" })]
        [TestCase("tp (1, 2, 3) fast", new[] { "tp", "(1, 2, 3)", "fast" })]
        [TestCase("tp ((1, 2), (3, 4))", new[] { "tp", "((1, 2), (3, 4))" })]
        [TestCase("tp (\"a ) b\", 2)", new[] { "tp", "(\"a ) b\", 2)" })]
        [TestCase("", new string[0])]
        public void Words(string input, string[] expected)
        {
            var words = new List<string>();
            Assert.IsTrue(CommandTokenizer.TrySplitWords(input, words, out _));
            CollectionAssert.AreEqual(expected, words);
        }

        [TestCase("say \"hello")]
        [TestCase("tp (1, 2")]
        [TestCase("tp (\"a, 2)")]
        public void Words_Unclosed_Fails(string input)
        {
            Assert.IsFalse(CommandTokenizer.TrySplitWords(input, new List<string>(), out string error));
            StringAssert.Contains("closing", error);
        }

        [TestCase("1,2,3", new[] { "1", "2", "3" })]
        [TestCase("( 1 , 2 )", new[] { "1", "2" })]
        [TestCase("(1, 2), (3, 4)", new[] { "(1, 2)", "(3, 4)" })]
        [TestCase("((1, 2), (3, 4))", new[] { "(1, 2)", "(3, 4)" })]
        [TestCase("\"a, b\", 2", new[] { "\"a, b\"", "2" })]
        [TestCase("5", new[] { "5" })]
        public void Values(string input, string[] expected)
        {
            CollectionAssert.AreEqual(expected, CommandTokenizer.SplitValues(input));
        }
    }
}
