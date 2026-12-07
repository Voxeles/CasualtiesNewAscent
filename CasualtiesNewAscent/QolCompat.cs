using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;

namespace CasualtiesNewAscent;

public static class QolCompat
{
    public const string Guid = "org.bepinex.plugins.qol_unknown";

    public static void Patch(Harmony harmony)
    {
        PatchMethod(harmony, "QoL_Unknown.SeededRunPatcher", "EnsurePlayerOnSolidGroundLikeVanilla",
            prefix: nameof(DontEnsureOnSolidGroundPrefix));

        PatchMethod(harmony, "QoL_Unknown.SeededRunPatcher", "RemoveNearbyTrapsLikeVanilla",
            prefix: nameof(DontRemoveTrapsPrefix));

        PatchMethod(harmony, "QoL_Unknown.MiscPatches", "Update_Postfix",
            prefix: nameof(DontCloseSavePanelPrefix));

        PatchMethod(harmony, "QoL_Unknown.LayerTransitionPatcher", "RegenerateWorld_Prefix",
            prefix: nameof(DontSaveLayerTransitionPrefix));

        PatchMethod(harmony, "QoL_Unknown.LayerModifierPatcher", "ApplyLayerModifiers_Prefix",
            prefix: nameof(DontApplyLayerModifiersPrefix));
    }

    private static void PatchMethod(Harmony harmony, string typeName, string methodName, string prefix = null, string postfix = null, string transpiler = null, string finalizer = null, string ilmanipulator = null)
    {
        var type = AccessTools.TypeByName(typeName) ?? throw new Exception($"Could not find type {typeName}");
        var target = AccessTools.Method(type, methodName) ?? throw new Exception($"Could not find method {typeName}.{methodName}");
        harmony.Patch(target, Hm(prefix), Hm(postfix), Hm(transpiler), Hm(finalizer), Hm(ilmanipulator));
    }

    private static HarmonyMethod Hm(string name) => name == null ? null : new HarmonyMethod(typeof(QolCompat), name);

    public static bool DontEnsureOnSolidGroundPrefix()
    {
        if (Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
            return false; // Skip
        return true;
    }

    public static bool DontRemoveTrapsPrefix()
    {
        if (Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
            return false;
        return true;
    }

    public static bool DontCloseSavePanelPrefix()
    {
        if (Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
            return false;
        return true;
    }

    public static bool DontSaveLayerTransitionPrefix(ref bool __result)
    {
        if (Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
        {
            __result = true; // Let WorldGeneration.RegenerateWorld proceed to our prefix
            return false; // Skip QoL's transition save
        }
        return true;
    }

    public static bool DontApplyLayerModifiersPrefix(ref bool __result)
    {
        if (Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
        {
            __result = false;
            return false;
        }
        return true;
    }

    // QoL wraps worldgen coroutines in a rng-preserving coro called SeededCoroutine
    // Issue is that it doesn't support nested coroutines, so any patch that replaces a worldgen coroutine needs to be flattened into a single coro
    public static IEnumerator FlattenCoro(IEnumerator root)
    {
        var stack = new Stack<IEnumerator>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var current = stack.Peek();
            if (!current.MoveNext())
            {
                stack.Pop();
                continue;
            }

            if (current.Current is IEnumerator nested)
                stack.Push(nested);
            else
                yield return current.Current;
        }
    }
}

