using System;
using System.Text;

namespace Antlr4SyntaxBuilder.Tests
{
    internal static class Extensions
    {
        public static string PrintModel(this SyntaxNode node)
        {
            var builder = new StringBuilder();

            PrintNode(builder, node, String.Empty);

            return builder.ToString();
        }

        private static void PrintNode(StringBuilder builder, SyntaxNode node, string indent)
        {
            builder.Append(indent);
            builder.Append(node.ToString());
            builder.Append(Environment.NewLine);

            indent += "    ";
            foreach (var child in node.Children)
            {
                PrintNode(builder, child, indent);
            }
        }
    }
}
