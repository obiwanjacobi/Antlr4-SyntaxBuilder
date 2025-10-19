using Antlr4.Runtime.Misc;
using Antlr4SyntaxBuilder.Grammar;
using System;
using System.Collections.Generic;
using static Antlr4SyntaxBuilder.Grammar.ANTLRv4Parser;

namespace Antlr4SyntaxBuilder
{
    public class ModelBuilder : ANTLRv4ParserBaseVisitor<object>
    {
        private readonly CurrentStack<SyntaxNode> _stack = new CurrentStack<SyntaxNode>();

        public SyntaxNode SyntaxNode => _stack.Current;

        public override object VisitGrammarDecl(GrammarDeclContext context)
        {
            // root, never removed.
            _stack.SetCurrent(new SyntaxNode(SyntaxNodeKind.Namespace));
            return base.VisitGrammarDecl(context);
        }

        public override object VisitLexerRuleSpec(LexerRuleSpecContext context)
        {
            var tokenName = context.TOKEN_REF().GetText();
            var node = _stack.Current;
            using (var scope = _stack.SetCurrent(node.AddToken(tokenName)))
            {
                return base.VisitLexerRuleSpec(context);
            }
        }

        public override object VisitParserRuleSpec(ParserRuleSpecContext context)
        {
            var ruleName = context.RULE_REF().GetText();
            var node = _stack.Current;
            using (var scope = _stack.SetCurrent(node.AddRule(ruleName)))
            {
                return base.VisitParserRuleSpec(context);
            }
        }

        public override object VisitRuleAltList(RuleAltListContext context)
        {
            IDisposable scope = null;

            if (context.labeledAlt().Length > 1)
            {
                scope = _stack.SetCurrent(_stack.Current.AddOperation(NodeOperation.Or));
            }

            using (scope)
            {
                return base.VisitRuleAltList(context);
            }
        }

        public override object VisitTerminal(TerminalContext context)
        {
            var node = _stack.Current;

            var token = context.TOKEN_REF()?.GetText();
            if (token != null)
                node.AddToken(token);

            var strLit = context.STRING_LITERAL()?.GetText();
            if (strLit != null)
                node.AddValue(strLit);

            return base.VisitTerminal(context);
        }

        public override object VisitCharacterRange(CharacterRangeContext context)
        {
            _stack.Current.AddValue(context.GetText());

            return base.VisitCharacterRange(context);
        }

        public override object VisitRuleref(RulerefContext context)
        {
            var ruleName = context.RULE_REF().GetText();
            var node = _stack.Current;
            using (var scope = _stack.SetCurrent(node.AddRule(ruleName)))
            {
                return base.VisitRuleref(context);
            }
        }

        public override object VisitIdentifier(IdentifierContext context)
        {
            if (!String.IsNullOrEmpty(_stack.Current.Name))
                throw new InvalidOperationException("Identifier: Current Name already set.");

            _stack.Current.Name = context.GetText();
            return base.VisitIdentifier(context);
        }

        public override object VisitEbnfSuffix(EbnfSuffixContext context)
        {
            var node = _stack.Current.LastChild;

            if (context.QUESTION() != null)
                node.Cardinality = Cardinality.ZeroOrOne;
            if (context.STAR() != null)
                node.Cardinality = Cardinality.ZeroOrMore;
            if (context.PLUS() != null)
                node.Cardinality = Cardinality.OneOrMore;

            return base.VisitEbnfSuffix(context);
        }

        public override object VisitLexerAtom([NotNull] LexerAtomContext context)
        {
            var charSet = context.LEXER_CHAR_SET();
            if (charSet != null)
                _stack.Current.AddValue(charSet.GetText());

            return base.VisitLexerAtom(context);
        }

        //public override object VisitAtom(AtomContext context)
        //{
        //    return base.VisitAtom(context);
        //}

        //public override object VisitBlock([NotNull] BlockContext context)
        //{
        //    return base.VisitBlock(context);
        //}

        //public override object VisitLexerBlock([NotNull] LexerBlockContext context)
        //{
        //    return base.VisitLexerBlock(context);
        //}
    }

    public class SyntaxNode
    {
        public SyntaxNode(SyntaxNodeKind kind)
        {
            Kind = kind;
        }
        public SyntaxNode(string name, SyntaxNodeKind kind)
            : this(kind)
        {
            Name = name;
        }
        public SyntaxNode(NodeOperation operation)
            : this(SyntaxNodeKind.Operation)
        {
            switch (operation)
            {
                case NodeOperation.And:
                    Name = "_AND";
                    break;
                case NodeOperation.Or:
                    Name = "_OR";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(operation), $"Invalid operation: {operation}.");
            }
            Operation = operation;
        }

        public string Name { get; set; }
        public SyntaxNodeKind Kind { get; }
        public Cardinality Cardinality { get; set; }
        public NodeOperation Operation { get; set; }
        public bool IsEmpty => _children.Count == 0;

        private readonly List<SyntaxNode> _children = new List<SyntaxNode>();
        public IEnumerable<SyntaxNode> Children => _children;
        public SyntaxNode LastChild => _children[_children.Count - 1];

        private readonly List<string> _values = new List<string>();
        public IEnumerable<string> Values => _values;
        public bool HasValues => _values.Count > 0;
        public void AddValue(string value) => _values.Add(value);
        public void AddValue(IEnumerable<string> values) => _values.AddRange(values);

        public SyntaxNode AddRule(string ruleName)
        {
            var node = new SyntaxNode(ruleName, SyntaxNodeKind.Rule);
            _children.Add(node);
            return node;
        }

        public SyntaxNode AddToken(string tokenName)
        {
            var node = new SyntaxNode(tokenName, SyntaxNodeKind.Token);
            _children.Add(node);
            return node;
        }

        public SyntaxNode AddOperation(NodeOperation operation)
        {
            var node = new SyntaxNode(operation);
            _children.Add(node);
            return node;
        }

        public override string ToString()
        {
            if (HasValues)
                return $"{Kind} {Name}{CardinalityChar()}: {String.Join("|", Values)}";

            return $"{Kind} {Name}{CardinalityChar()}";
        }

        private string CardinalityChar()
        {
            switch (Cardinality)
            {
                case Cardinality.ZeroOrOne:
                    return "?";
                case Cardinality.OneOrMore:
                    return "+";
                case Cardinality.ZeroOrMore:
                    return "*";
                default:
                    return String.Empty;
            }
        }
    }

    public enum SyntaxNodeKind
    {
        Operation,
        Namespace,
        Token,
        Rule
    }

    public enum Cardinality
    {
        ExactlyOne,
        ZeroOrOne,
        OneOrMore,
        ZeroOrMore
    }

    public enum NodeOperation
    {
        Or,
        And,
    }
}
