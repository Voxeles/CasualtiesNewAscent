using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace CasualtiesNewAscent;

[HarmonyPatch(typeof(Body), nameof(Body.Jump))]
public static class BodyPatches
{
    private static float GetJumpBoostWithCargo()
    {
        // Big boost for the ascent; Small boost for the lab since it wasn't designed for it, but I want the player to still feel a change
        // This is to upkeep the illusion of 'cargo gives you extra powers now' and not just 'oh shit there's no way you'll be able to do this with stock stats'
        return Plugin.CheckIfLab(WorldGeneration.world.biomeDepth) ? 0.4f : 2f;
    }

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            .MatchForward(false,
                new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(Body), nameof(Body.hasCargo))),
                new CodeMatch(OpCodes.Brfalse),
                new CodeMatch(OpCodes.Ldloc_0),
                new CodeMatch(OpCodes.Ldc_R4, 0.25f))
            .ThrowIfInvalid($"{nameof(BodyPatches)}.{nameof(Transpiler)} - could not find a match!")
            .Advance(4)
            .RemoveInstruction()
            .Insert(
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(BodyPatches), nameof(GetJumpBoostWithCargo))))
            .InstructionEnumeration();
    }
}

[HarmonyPatch(typeof(Body), nameof(Body.HandleBody))]
public static class MakeCaffeinated
{
    public static void Prefix(Body __instance)
    {
        if (!__instance.hasCargo)
            return;
        // The lab has its own way of handling this
        if (Plugin.CheckIfLab(WorldGeneration.world.biomeDepth))
            return;
        __instance.caffeinated = 200f;
        __instance.energy = 100f;
        __instance.stamina = 100f;
        __instance.hunger = Mathf.Max(100f, __instance.hunger);
        __instance.thirst = Mathf.Max(100f, __instance.thirst);
    }
}

[HarmonyPatch(typeof(Limb), nameof(Limb.ImpactDamage))]
public static class LimbImpactDamageReduce
{
    public static void Prefix(Limb __instance, ref float force)
    {
        if (__instance.body.hasCargo)
            force /= 3f;
    }
}

[HarmonyPatch(typeof(WorldGeneration), nameof(WorldGeneration.DamageBlock), typeof(Vector2Int), typeof(float), typeof(bool), typeof(bool), typeof(bool))]
public static class DamageTilesMore
{
    public static void Prefix(WorldGeneration __instance, ref float dmg)
    {
        if (!Plugin.CheckIfNewLayer(__instance.biomeDepth))
            return;
        dmg *= 2f;
    }
}
