using System;
using System.IO;
using System.Threading.Tasks;

namespace Antlr4SyntaxBuilder.CLI
{
    static class Program
    {
        // magic of system.commandline.dragenfruit
        /// <summary>
        /// Command Line Interface for the Syntax Builder Generator.
        /// </summary>
        /// <param name="grammar">The (remote) location of the grammar file. Either URL or file path.</param>
        /// <param name="filePath">Target to generate the code into.</param>
        /// <returns></returns>
        static async Task Main(string grammar, string filePath)
        {
            Console.WriteLine("Antlr4 Syntax Builder");
            Console.WriteLine("Copyright (C) 2021 Jacobi Software");
            Console.WriteLine();

            var err = String.Empty;
            if (String.IsNullOrEmpty(grammar))
                err += "No Antlr4 source grammar file specified (*.g4)" + Environment.NewLine;
            if (String.IsNullOrEmpty(filePath))
                err += "No output file path was specified." + Environment.NewLine;

            if (!String.IsNullOrEmpty(err))
            {
                Print(err, ConsoleColor.White);
                return;
            }

            try
            {
                var location = new Uri(grammar, UriKind.RelativeOrAbsolute);
                var file = await RemoteFile.OpenFromAsync(location);
                var gen = new Generator(file);

                var writer = new StringWriter();
                gen.Run(writer);
                File.WriteAllText(filePath, writer.ToString());
            }
            catch (Exception e)
            {
                Print(e.ToString(), ConsoleColor.Red);
            }
        }


        private static void Print(string text, ConsoleColor color)
        {
            var wasColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = wasColor;
        }
    }
}
