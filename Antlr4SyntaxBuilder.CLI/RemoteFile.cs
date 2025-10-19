using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace Antlr4SyntaxBuilder.CLI
{
    internal static class RemoteFile
    {
        public static async Task<Stream> OpenFromAsync(Uri location)
        {
            using var client = new HttpClient();
            return await client.GetStreamAsync(location);
        }
    }
}
