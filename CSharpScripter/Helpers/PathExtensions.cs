using System.IO;

namespace CSharpScripter.Helpers;

public static class PathExtensions
{
    extension(string path)
    {
        public string ChangeExtension(string newExtension) => Path.ChangeExtension(path, newExtension);
    }
}