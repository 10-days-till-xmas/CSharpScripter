using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using GameConsole;
using GameConsole.CommandTree;
using plog;
using Console = GameConsole.Console;

namespace CSharpScripter.Commands;

public sealed partial class ScripterCommand(Console con) : CommandRoot(con), IConsoleLogger
{
    public override string Name => "scripter";
    public override string Description => "Run a C# script file. Usage: script-run <file-path>";
    public Logger Log { get; } = new("ScripterCommand");
    private readonly Dictionary<string, object> _cache = new();
    private readonly List<Action> autoCache = [];
    protected override Branch BuildTree(Console con)
    {
        return Branch("scripter",
            RunSubcommand,
            CompileSubcommand,
            SettingsSubcommand
        );
    }

    private bool TryReadFile(string filePath, [NotNullWhen(true)] out string? text)
    {
        text = null;
        if (string.IsNullOrEmpty(filePath))
        {
            Log.Error("File path cannot be empty.");
            return false;
        }
        if (!File.Exists(filePath))
        {
            Log.Error("File not found: " + filePath);
            return false;
        }

        try
        {
            text = File.ReadAllText(filePath);
            return true;
        }
        catch (Exception e)
        {
            Log.Error($"Unexpected error reading file: {e.Message}");
            return false;
        }
    }
}