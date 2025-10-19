using Antlr4SyntaxBuilder.Grammar;
using System.IO;

namespace Antlr4SyntaxBuilder
{
    public class Generator
    {
        private readonly ANTLRv4Parser _parser;
        private readonly CodeBuilder _codeBuilder = new CSharpCodeBuilder("");

        public Generator(string grammar)
        {
            _parser = ParserFactory.Create(grammar);
        }

        public Generator(Stream grammar)
        {
            _parser = ParserFactory.Create(grammar);
        }

        public void Run(TextWriter writer)
        {
            var builder = new ModelBuilder();
            builder.Visit(_parser.grammarSpec());
            _codeBuilder.Write(builder.SyntaxNode, writer);
        }
    }
}
