using CSharpScripter.Helpers;
using GameConsole.CommandTree;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;

namespace CSharpScripter.Commands;

public sealed partial class ScripterCommand
{
    private Branch CompileSubcommand =>
        Branch("compile",
            Leaf<string, string>("to-file", CompileScriptToFile), // allows harmony patching
            Leaf<string, string>("to-delegate", CompileScriptToDelegate));

    private void CompileScriptToDelegate(string scriptPath, string key)
    {
        if (!TryReadFile(scriptPath, out var text)) return;
        var script = CSharpScript.Create(text, scriptOptions, globalsType);
        var runner = script.CreateDelegate();
        _cache[key] = runner;
    }

    private void CompileScriptToFile(string filePath, string key)
    {
        if (!TryReadFile(filePath, out var text)) return;
        var script = CSharpScript.Create(text, scriptOptions, globalsType);
        script.GetCompilation().Emit(filePath.ChangeExtension("dll"));
    }
}