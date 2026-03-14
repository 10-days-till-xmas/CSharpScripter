using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using GameConsole;
using GameConsole.CommandTree;
using UnityEngine;
using Console = GameConsole.Console;
using Logger = plog.Logger;

namespace CSharpScripter.Commands;

public sealed class ReplModeCommand(Console console) : CommandRoot(console), IConsoleLogger
{
    public override string Name => "repl";
    public override string Description => "Enter REPL mode, allowing you to execute C# code interactively.";
    public Logger Log { get; } = new("ReplModeCommand");

    public static bool ReplModeActive { get; private set; } = false;

    private static CSharpRepl ReplInstance => _replInstance.Value;
    private static readonly Lazy<CSharpRepl> _replInstance = new(static () => {
        var obj = new GameObject("ReplState", typeof(CSharpRepl));
        var repl = obj.GetComponent<CSharpRepl>();
        repl.OnReplExit += static () => ReplModeActive = false;
        return repl;
    });
    protected override Branch BuildTree(Console con)
    {
        return Branch("repl",
            Leaf("start", StartRepl),
            Leaf("reset", ResetRepl), // Note that this doesn't unpatch anything or deload resources
            Leaf<string>("run-line", static line => ReplInstance.RunLine(line)),
            Leaf<string>("run-file", RunFile)
        );
    }

    private void RunFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) Log.Error("File name cannot be empty.");
        else if (!File.Exists(fileName)) Log.Error("File not found: " + fileName);
        else ReplInstance.RunLine(File.ReadAllText(fileName));
    }

    private static void ResetRepl() => ReplInstance.Reset();

    public static bool IsInReplMode([NotNullWhen(true)]out CSharpRepl? repl)
    {
        repl = _replInstance.IsValueCreated ? _replInstance.Value : null; // don't instantiate
        return ReplModeActive;
    }

    private static void StartRepl()
    {
        Plugin.Logger.LogInfo("Starting repl mode...");
        try
        {
            ReplInstance.Log.Info("Starting repl mode...");
            ReplModeActive = true;
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            throw;
        }
    }
}