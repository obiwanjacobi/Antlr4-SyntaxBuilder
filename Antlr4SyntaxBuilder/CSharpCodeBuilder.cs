using System;
using System.IO;

namespace Antlr4SyntaxBuilder
{
    public class CSharpCodeBuilder : CodeBuilder
    {
        private readonly NameBuilder _nameBuilder = new NameBuilder();

        public CSharpCodeBuilder(string codeNamespace)
        {
            Namespace = codeNamespace;
        }

        public string Namespace { get; }

        protected override void WriteNamespace(SyntaxNode node, TextWriter writer)
        {
            writer.WriteLine("using System;");
            writer.WriteLine("using System.IO;");
            writer.WriteLine();
            writer.WriteLine($"namespace {Namespace}.{node.Name}");
            writer.WriteLine("{");

            base.WriteNamespace(node, writer);

            writer.WriteLine("}");
        }

        protected override void WriteRule(SyntaxNode node, TextWriter writer)
        {

            using (var builder = new ClassBuilder(writer))
            {
                var name = _nameBuilder.RuleName(node.Name);
                builder.BeginClass(name);

                base.WriteRule(node, writer);
            }
        }

        protected override void WriteToken(SyntaxNode node, TextWriter writer)
        {
            var name = _nameBuilder.TokenName(node.Name);
        }
    }

    public sealed class ClassBuilder : IDisposable
    {
        private readonly TextWriter _writer;

        public ClassBuilder(TextWriter writer)
        {
            _writer = writer;
        }

        public string ClassName { get; private set; }

        public ClassBuilder BeginClass(string className)
        {
            ClassName = className;
            _writer.WriteLine($"public sealed class {className}");
            _writer.WriteLine("{");
            _writer.WriteLine("private readonly TextWriter _writer;");
            _writer.WriteLine($"public {className}(TextWriter writer) => _writer = writer ?? throw new ArgumentNullException(nameof(writer))");
            return this;
        }

        public ClassBuilder Method(string methodName, string retVal, params string[] parameters)
        {
            return this;
        }

        public void Dispose()
        {
            _writer.WriteLine("}");
        }
    }
}
