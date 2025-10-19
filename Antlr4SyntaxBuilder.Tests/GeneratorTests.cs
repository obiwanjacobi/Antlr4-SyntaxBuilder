using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace Antlr4SyntaxBuilder.Tests
{
    [TestClass]
    public class GeneratorTests
    {
        [TestMethod]
        public void Run()
        {
            const string grammar = @"
grammar test;
rule1: DIGIT*;
DIGIT: [0-9];
WS: ' ' | '\t';
";

            var writer = new StringWriter();
            var gen = new Generator(grammar);

            gen.Run(writer);

            Console.WriteLine(writer.ToString());
        }
    }
}
