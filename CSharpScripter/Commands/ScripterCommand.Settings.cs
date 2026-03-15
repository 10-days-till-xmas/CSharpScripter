using System;
using System.Linq;
using GameConsole.CommandTree;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Scripting;

namespace CSharpScripter.Commands;

public sealed partial class ScripterCommand
{   // TODO: perhaps make this apply to the REPL too
    // TODO: add a command to list current references and settings
    // TODO: let these settings exist in a config file too
    private Branch SettingsSubcommand =>
        Branch("settings",
            Leaf<string>("add-assembly-reference",
                assemblyName => scriptOptions = scriptOptions.AddReferences(assemblyName)),
            Leaf<string>("remove-assembly-reference", assemblyName =>
                    scriptOptions = scriptOptions.WithReferences(
                        scriptOptions.MetadataReferences.Where(mr => mr.Display != assemblyName))),
            Leaf<bool>("use-globals-type", useGlobals => useGlobalsType = useGlobals),
            Leaf<OptimizationLevel>("with-optimization-level", level => scriptOptions = scriptOptions.WithOptimizationLevel(level)));
    private ScriptOptions scriptOptions = ScriptOptions.Default;
    private bool useGlobalsType = false;
    private Type? globalsType => useGlobalsType ? typeof(ScripterGlobals) : null;
}