using System;
using System.Reflection;
using HarmonyLib;

namespace CasualtiesNewAscent;

public static class QolCompat
{
    public const string Guid = "org.bepinex.plugins.qol_unknown";

    public static bool Patch(Harmony harmony)
    {
        var type = AccessTools.TypeByName("QoL_Unknown.SeededRunPatcher");
        if (type == null)
            return false;

        var target = AccessTools.Method(type, "EnsurePlayerOnSolidGroundLikeVanilla");
        if (target == null)
            return false;

        Patch(harmony, target, prefix: nameof(DontEnsureOnSolidGroundInNewAscent));

        return true;
    }

    private static void Patch(Harmony harmony, MethodBase original, string prefix = null, string postfix = null, string transpiler = null, string finalizer = null, string ilmanipulator = null)
    {
        try
        {
            harmony.Patch(original, Hm(prefix), Hm(postfix), Hm(transpiler), Hm(finalizer), Hm(ilmanipulator));
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError($"Failed to patch {original.DeclaringType?.Name}.{original.Name}: {e}");
        }
    }

    private static HarmonyMethod Hm(string name) => name == null ? null : new HarmonyMethod(typeof(QolCompat), name);

    public static bool DontEnsureOnSolidGroundInNewAscent()
    {
        if (Plugin.CheckIfNewLayer(WorldGeneration.world.biomeDepth))
            return false; // Skip
        return true;
    }

    // TODO: Check why ascent isn't proceeding to the next layer
}

