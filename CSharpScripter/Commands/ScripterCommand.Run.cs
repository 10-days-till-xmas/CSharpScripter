using System;
using System.Reflection;
using CSharpScripter.Helpers;
using GameConsole.CommandTree;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace CSharpScripter.Commands;

public sealed partial class ScripterCommand
{
    private Branch RunSubcommand => Branch("run",
        Leaf<string>(RunScript), // all scripts are compiled to delegates by default so they can be optionally re-ran
        Leaf<string>("from-key", RunFromKey),
        Leaf<int>("from-id", RunFromId),
        Leaf("list-cache-keys", ListCacheKeys),
        Leaf("get-max-id", () => Log.Info("Current max auto-cache ID: " + autoCache.Count)));

    private void ListCacheKeys()
    {
        if (_cache.Count == 0)
            Log.Info("No cached scripts.");
        else
            Log.Info("Cached script keys: " + string.Join(", ", _cache.Keys));
    }

    private void RunFromId(int id)
    {
        if (!autoCache.Range.Contains(id))
        {
            Log.Error("ID out of range. Valid range: " + autoCache.Range);
            return;
        }

        try
        {
            var result = autoCache[id].DynamicInvoke();
            Log.Info(result is not null
                         ? $"Result of script with ID {id}: {result}"
                         : $"Script with ID {id} executed successfully with no return value.");
        }
        catch (Exception e)
        {
            Log.Error($"Error executing script with ID {id}: {e.Message}");
        }
    }

    private void RunFromKey(string key)
    {
        if (!_cache.TryGetValue(key, out var value))
        {
            Log.Error("No script found for key: " + key);
            return;
        }

        switch (value)
        {
            case Action action: action(); break;
            case string compiledFilePath:     RunCompiledScript(compiledFilePath); break;
        }
    }

    private void RunScript(string filePath)
    {
        if (!TryReadFile(filePath, out var text)) return;
        var script = CSharpScript.Create(text);
        var action = ScriptRunnerToAction(script.CreateDelegate(), useGlobalsType);
        autoCache.Add(action);
        action();
    }

    private static void RunCompiledScript(string filePath)
    {
        var assembly = Assembly.LoadFrom(filePath);
        var entryPoint = assembly.EntryPoint;
        if (entryPoint is null)
        {
            Plugin.Logger.LogError("No entry point found in assembly: " + filePath);
            return;
        }
        entryPoint.Invoke(null, []);
    }

    private Action ScriptRunnerToAction(ScriptRunner<object> runner, bool useGlobals)
    {
        var globals = useGlobals ? new ScripterGlobals() : null;
        return async void () => // catches everything so its okay!!
        { // btw maybe try to reduce closures
            try
            {
                var res = await runner(globals);
                Log.Info(res is not null
                             ? $"Result of script: {res}"
                             : "Script executed successfully with no return value.");
            }
            catch (Exception e)
            {
                Log.Error("Error executing script: " + e.Message);
            }
        };
    }
}