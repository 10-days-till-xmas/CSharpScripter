using CSharpScripter.Commands;
using GameConsole;
using HarmonyLib;

namespace CSharpScripter.Patchers;
[HarmonyPatch(typeof(Console))]
public static class ConsolePatcher
{
    [HarmonyPostfix]
    [HarmonyPatch("Awake")]
    public static void AwakePostfix(Console __instance)
    {
        __instance.RegisterCommand(new ReplModeCommand(__instance));
        __instance.RegisterCommand(new ScripterCommand(__instance));
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(Console.ProcessInput))]
    public static bool ProcessInputPrefix(Console __instance, string text)
    {
        if (!ReplModeCommand.IsInReplMode(out var repl)) return true;

        repl.RunLine(text);
        return false;
    }
}