using System;
using HarmonyLib;

namespace CasualtiesNewAscent;

public static class QolCompat
{
    public const string Guid = "org.bepinex.plugins.qol_unknown";

    public static void Patch(Harmony harmony)
    {
        PatchMethod(harmony, "QoL_Unknown.SeededRunPatcher", "EnsurePlayerOnSolidGroundLikeVanilla",
            prefix: nameof(DontEnsureOnSolidGroundInNewAscent));

        PatchMethod(harmony, "QoL_Unknown.MiscPatches", "Update_Postfix",
            prefix: nameof(DontCloseSavePanelInNewAscent));

        PatchMethod(harmony, "QoL_Unknown.LayerTransitionPatcher", "RegenerateWorld_Prefix",
            prefix: nameof(DontSaveLayerTransitionInNewAscent));
    }

    private static void PatchMethod(Harmony harmony, string typeName, string methodName, string prefix = null, string postfix = null, string transpiler = null, string finalizer = null, string ilmanipulator = null)
    {
        var type = AccessTools.TypeByName(typeName) ?? throw new Exception($"Could not find type {typeName}");
        var target = AccessTools.Method(type, methodName) ?? throw new Exception($"Could not find method {typeName}.{methodName}");
        harmony.Patch(target, Hm(prefix), Hm(postfix), Hm(transpiler), Hm(finalizer), Hm(ilmanipulator));
    }

    private static HarmonyMethod Hm(string name) => name == null ? null : new HarmonyMethod(typeof(QolCompat), name);

    public static bool DontEnsureOnSolidGroundInNewAscent()
    {
        if (WorldGeneration.world != null && Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
            return false; // Skip
        return true;
    }

    public static bool DontCloseSavePanelInNewAscent()
    {
        if (WorldGeneration.world != null && Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
            return false; // Skip
        return true;
    }

    public static bool DontSaveLayerTransitionInNewAscent(ref bool __result)
    {
        if (WorldGeneration.world != null && Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
        {
            __result = true; // Let WorldGeneration.RegenerateWorld proceed to our prefix
            return false; // Skip QoL's transition save
        }
        return true;
    }
}

