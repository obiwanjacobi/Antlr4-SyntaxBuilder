using Antlr4.Runtime;
using Antlr4SyntaxBuilder.Grammar;
using System;
using System.IO;

namespace Antlr4SyntaxBuilder
{
    public static class ParserFactory
    {
        public static ANTLRv4Parser Create(string source, string sourceName = null)
        {
            var stream = new AntlrInputStream(source)
            {
                name = sourceName
            };
            return CreateInternal(stream);
        }

        public static ANTLRv4Parser Create(Stream source, string sourceName = null)
        {
            var stream = new AntlrInputStream(source)
            {
                name = sourceName
            };
            return CreateInternal(stream);
        }

        private static ANTLRv4Parser CreateInternal(ICharStream stream, string sourceName = null)
        {
            var lexer = new ANTLRv4Lexer(stream);
            var tokenStream = new CommonTokenStream(lexer);
            var parser = new ANTLRv4Parser(tokenStream);

            parser.RemoveErrorListeners();
            parser.AddErrorListener(new ThrowingErrorListener<IToken>());

            return parser;
        }
    }

    internal class ThrowingErrorListener<TSymbol> : IAntlrErrorListener<TSymbol>
    {
        public void SyntaxError(TextWriter output, IRecognizer recognizer,
            TSymbol offendingSymbol, int line, int charPositionInLine, string msg,
                RecognitionException e)
        {
            throw new Exception($"Syntax Error: {msg} ({line}:{charPositionInLine}).", e);
        }
    }
}
