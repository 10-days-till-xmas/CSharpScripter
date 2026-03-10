using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using GameConsole;
using GameConsole.CommandTree;
using UnityEngine;
using Console = GameConsole.Console;
using Object = UnityEngine.Object;

namespace CSharpScripter.Commands;

public sealed class ReplModeCommand(Console console) : CommandRoot(console)
{
    public override string Name => "repl";
    public override string Description => "Enter REPL mode, allowing you to execute C# code interactively.";

    public static bool ReplModeActive { get; private set; } = false;

    private static CSharpRepl? ReplInstance = null!;

    protected override Branch BuildTree(Console con)
    {
        return Branch("repl",
            Leaf("start", StartRepl),
            Leaf("reset", ResetRepl)
        );
    }

    private static void ResetRepl() => ReplInstance?.Reset();

    public static bool IsInReplMode([NotNullWhen(true)]out CSharpRepl? repl)
    {
        repl = ReplInstance;
        return ReplModeActive;
    }

    private static void StartRepl()
    {
        Plugin.Logger.LogInfo("Starting repl mode...");
        try
        {
            if (ReplInstance is null)
            {
                var obj = new GameObject("ReplState", typeof(CSharpRepl));
                ReplInstance = obj.GetComponent<CSharpRepl>();
                ReplInstance.OnReplExit += () => ReplModeActive = false;
            }

            ReplModeActive = true;
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            throw;
        }
    }
}