using System;
using System.Linq;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Antlr4SyntaxBuilder.Tests
{
    [TestClass]
    public class ModelTests
    {
        [TestMethod]
        public void General_Simple()
        {
            const string grammar = @"
grammar test;
rule1: DIGIT*;
DIGIT: [0-9];
WS: ' ' | '\t';
";

            var parser = ParserFactory.Create(grammar);
            var builder = new ModelBuilder();
            builder.Visit(parser.grammarSpec());
            var node = builder.SyntaxNode;
            Console.WriteLine(node.PrintModel());

            node.Should().NotBeNull();
            node.Name.Should().Be("test");
            node.Kind.Should().Be(SyntaxNodeKind.Namespace);
            node.Children.Should().HaveCount(3);

            var child = node.Children.First();
            child.Name.Should().Be("rule1");
            child.Kind.Should().Be(SyntaxNodeKind.Rule);
            var sub = child.Children.First();
            sub.Name.Should().Be("DIGIT");
            sub.Cardinality.Should().Be(Cardinality.ZeroOrMore);

            child = node.Children.Skip(1).First();
            child.Name.Should().Be("DIGIT");
            child.Kind.Should().Be(SyntaxNodeKind.Token);
            child.Values.First().Should().Be("[0-9]");

            child = node.Children.Skip(2).First();
            child.Name.Should().Be("WS");
            child.Kind.Should().Be(SyntaxNodeKind.Token);
            child.Values.First().Should().Be("' '");
            child.Values.Skip(1).First().Should().Be("'\\t'");
        }

        [TestMethod]
        public void TokenChoice()
        {
            const string grammar = @"
grammar test;
rule1: DIGIT | ALPHA;
DIGIT: [0-9];
ALPHA: [A-Z];
";

            var parser = ParserFactory.Create(grammar);
            var builder = new ModelBuilder();
            builder.Visit(parser.grammarSpec());
            var node = builder.SyntaxNode;
            Console.WriteLine(node.PrintModel());

            var rule = node.Children.First();
            var choice = rule.Children.First();
            choice.Kind.Should().Be(SyntaxNodeKind.Operation);
            choice.Operation.Should().Be(NodeOperation.Or);
        }

        [TestMethod]
        public void TokenSequence()
        {
            const string grammar = @"
grammar test;
rule1: DIGIT ALPHA;
DIGIT: [0-9];
ALPHA: [A-Z];
";

            var parser = ParserFactory.Create(grammar);
            var builder = new ModelBuilder();
            builder.Visit(parser.grammarSpec());
            var node = builder.SyntaxNode;
            Console.WriteLine(node.PrintModel());

            var rule = node.Children.First();
            var choice = rule.Children.First();
            choice.Name.Should().Be("DIGIT");
            choice.Kind.Should().Be(SyntaxNodeKind.Token);

            choice = rule.Children.Skip(1).First();
            choice.Name.Should().Be("ALPHA");
            choice.Kind.Should().Be(SyntaxNodeKind.Token);
        }
    }
}
