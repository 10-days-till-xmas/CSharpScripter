using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;
using Microsoft.CodeAnalysis;
using TypeInfo = System.Reflection.TypeInfo;

namespace CSharpScripter;

[PublicAPI]
public class Globals(CSharpRepl replRoot)
{
    public void RunOnUpdate(Action action)
    {
        replRoot.StartCoroutine(UpdateCoroutine(action));
    }
    private static readonly string TempDir = Path.Combine(Path.GetTempPath(), "CSharpScripter");
    private Dictionary<string, string> _savedReplStates = new();
    public void SaveReplStateToDisk(string id, string? path = null)
    {
        path ??= Path.Combine(TempDir, $"repl_state_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.dll");

        Directory.CreateDirectory(TempDir);
        var compilation = replRoot.CompileAll();
        var res = compilation.Emit(path);
        if (!res.Success)
        {
            var errors = string.Join(Environment.NewLine,
                res.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error));
            Plugin.Logger.LogError($"Failed to save repl state: {errors}");
            return;
        }
        Plugin.Logger.LogInfo($"Repl state: {id} -> {path}");
        _savedReplStates[id] = path;
    }
    // Example usage:
    // using System; using HarmonyLib;
    // public static class Heck{public static void Uhh() => NewMovement.Instance.GetHurt(1000, false);}
    // SaveReplStateToDisk("heck");
    // var m = GetFixedMethodInfoFromDynamicMethod(((Delegate)Heck.Uhh).Method, "heck");
    // var h = new Harmony("heck");
    // h.Patch(AccessTools.Method(typeof(NewMovement), "Jump"), postfix: new HarmonyMethod(m));
    public MethodInfo GetFixedMethodInfoFromDynamicMethod(MethodInfo dynamicMethod, string assemblyId)
    {
        var assemblies = Assembly.LoadFrom(_savedReplStates[assemblyId]);
        TypeInfo? typeInfo = null;
        var typesToCheck = new Stack<TypeInfo>(assemblies.DefinedTypes);
        while (typesToCheck.TryPop(out var ti))
        {
            Plugin.Logger.LogInfo($"Type: {ti.FullName}");
            if (ti.Name == dynamicMethod.DeclaringType!.Name)
            {
                typeInfo = ti;
                break;
            }
            foreach (var nested in ti.DeclaredNestedTypes)
                typesToCheck.Push(nested);
        }
        if (typeInfo is null)
            throw new InvalidOperationException($"Could not find type for dynamic method {dynamicMethod.Name} in assembly {assemblyId}");
        return typeInfo.GetMethod(dynamicMethod.Name, dynamicMethod.GetParameters().Select(p => p.ParameterType).ToArray())!;
    }
    
    private static IEnumerator UpdateCoroutine(Action action)
    {
        while (true)
        {
            action();
            yield return null;
        }
        // ReSharper disable once IteratorNeverReturns
    }
}