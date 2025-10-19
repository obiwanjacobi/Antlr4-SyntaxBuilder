using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Antlr4SyntaxBuilder.Tests
{
    [TestClass]
    public class GrammarTests
    {
        [TestMethod]
        public void Parse()
        {
            var source = @"
grammar test;
rule: DIGIT;
DIGIT: [0-9];
";
            var parser = ParserFactory.Create(source);

            var grammarSpec = parser.grammarSpec();
            grammarSpec.Should().NotBeNull();
            grammarSpec.grammarDecl().Should().NotBeNull();
            var rules = grammarSpec.rules();
            rules.Should().NotBeNull();
            rules.ruleSpec().Should().HaveCount(2);
        }
    }
}
