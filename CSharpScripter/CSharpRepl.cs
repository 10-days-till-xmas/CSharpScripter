using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameConsole;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using UnityEngine;
using Logger = plog.Logger;

namespace CSharpScripter;

public sealed class CSharpRepl : MonoBehaviour, IConsoleLogger
{
    public Logger Log { get; set; } = new(nameof(CSharpRepl));
    private ScriptState? _scriptState;
    private readonly Queue<string> _scriptRunQueue = [];
    public event Action? OnReplExit = null;
    private static readonly ScriptOptions ScriptOptions = // maybe add common usings
        ScriptOptions.Default.WithReferences(
            AppDomain.CurrentDomain
                     .GetAssemblies()
                     .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location)));

    private void Awake()
    {
        DontDestroyOnLoad(this);
        gameObject.hideFlags |= HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
    }
    public void RunLine(string line)
    {
        if (!line.Equals("exit", StringComparison.OrdinalIgnoreCase))
            _scriptRunQueue.Enqueue(line);
        else
            OnReplExit?.Invoke();
    }

    private async Task? ActuallyRunLine(string line)
    {
        _scriptState = _scriptState is null
                           ? await CSharpScript.RunAsync(line,
                                 ScriptOptions,
                                 globals: new Globals(this))
                           : await _scriptState.ContinueWithAsync(line, ScriptOptions);
    }
    
    private Task? _currentScriptRunTask = null;
    private void Update()
    {
        switch (_currentScriptRunTask?.Status)
        {
            case null:
                if (_scriptRunQueue.TryDequeue(out var line))
                {
                    Log.Info("> " + line);
                    _currentScriptRunTask = ActuallyRunLine(line);
                }
                break;
            case TaskStatus.Canceled:
                Log.Warning("Script execution was canceled.");
                _currentScriptRunTask = null;
                break;
            case TaskStatus.Faulted:
                LogException(_currentScriptRunTask.Exception!);
                _currentScriptRunTask = null;
                break;
            case TaskStatus.RanToCompletion:
                if (_scriptState!.ReturnValue is not null)
                    Log.Info("=> " + _scriptState.ReturnValue);
                else if (_scriptState.Exception is not null)
                    LogException(_currentScriptRunTask.Exception!);
                _currentScriptRunTask = null;
                break;
            case >= TaskStatus.Created or <= TaskStatus.WaitingToRun: break; // HURRY UP!!!!
        }
    }
    private void LogException(Exception e)
    {
        Log.Exception($"Script execution failed.\n {e}", stackTrace: e.StackTrace);
        Plugin.Logger.LogError(e);
    }

    public void Reset()
    {
        _scriptState = null;
        _scriptRunQueue.Clear();
        OnReplExit = null;
    }

    public Compilation CompileAll()
    {
        var sb = new StringBuilder();
        Stack<string> stack = new();
        var current = _scriptState?.Script;
        while (current is not null)
        {
            stack.Push(current.Code);
            current = current.Previous;
        }

        while (stack.TryPop(out var str)) sb.Append(str);
        var script = CSharpScript.Create(sb.ToString(), ScriptOptions);
        return script.GetCompilation();
    }
}