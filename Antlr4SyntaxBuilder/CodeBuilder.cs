using System.IO;

namespace Antlr4SyntaxBuilder
{
    public abstract class CodeBuilder
    {
        public void Write(SyntaxNode syntaxNode, TextWriter writer)
        {
            var node = PreProcess(syntaxNode);
            WriteSyntaxNode(node, writer);
        }

        protected virtual SyntaxNode PreProcess(SyntaxNode rootNode)
        {
            return rootNode;
        }

        protected virtual void WriteNamespace(SyntaxNode node, TextWriter writer)
        {
            WriteSyntaxNodeChildren(node, writer);
        }

        protected virtual void WriteRule(SyntaxNode node, TextWriter writer)
        {
            WriteSyntaxNodeChildren(node, writer);
        }

        protected virtual void WriteToken(SyntaxNode node, TextWriter writer)
        {
            WriteSyntaxNodeChildren(node, writer);
        }

        protected virtual void WriteSyntaxNode(SyntaxNode node, TextWriter writer)
        {
            switch (node.Kind)
            {
                case SyntaxNodeKind.Namespace:
                    WriteNamespace(node, writer);
                    break;
                case SyntaxNodeKind.Token:
                    WriteToken(node, writer);
                    break;
                case SyntaxNodeKind.Rule:
                    WriteRule(node, writer);
                    break;
                default:
                    break;
            }
        }

        protected virtual void WriteSyntaxNodeChildren(SyntaxNode node, TextWriter writer)
        {
            foreach (var child in node.Children)
            {
                WriteSyntaxNode(child, writer);
            }
        }
    }
}