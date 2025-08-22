using HarmonyLib;
using Vintagestory.GameContent;

[HarmonyPatch(typeof(AiTaskJealousSeekEntity), "ShouldExecute")]
public static class Patch_AiTaskJealousSeekEntity
{
    static void Postfix(AiTaskJealousSeekEntity __instance, ref bool __result)
    {
        if (!__result) return;
        if (__instance.entity == null || __instance.targetEntity == null) return;

        string ownerSelf = __instance.entity.WatchedAttributes.GetString("guardedPlayerUid", null);

        if (ownerSelf != null && ownerSelf == __instance.targetEntity.WatchedAttributes.GetString("guardedPlayerUid", null))
        {
            __instance.entity.World.Logger.Debug("[SpooderAppreciation] Cancelled jealous seeking behaviour");
            __instance.entity.GetBehavior<EntityBehaviorTaskAI>()?.TaskManager?.StopTask(typeof(AiTaskJealousSeekEntity));
            __instance.ClearAttacker();
            __instance.targetEntity = null;
            __result = false;
        }
    }
}

[HarmonyPatch(typeof(AiTaskJealousMeleeAttack), "ShouldExecute")]
public static class Patch_AiTaskJealousMeleeAttack
{
    static void Postfix(AiTaskJealousMeleeAttack __instance, ref bool __result)
    {
        if (!__result) return;
        if (__instance.entity == null || __instance.targetEntity == null) return;

        string ownerSelf = __instance.entity.WatchedAttributes.GetString("guardedPlayerUid", null);

        if (ownerSelf != null && ownerSelf == __instance.targetEntity.WatchedAttributes.GetString("guardedPlayerUid", null))
        {
            __instance.entity.World.Logger.Debug("[SpooderAppreciation] Cancelled jelous melee attack: same owner locusts.");
            __instance.entity.GetBehavior<EntityBehaviorTaskAI>()?.TaskManager?.StopTask(typeof(AiTaskJealousMeleeAttack));
            __instance.ClearAttacker();
            __instance.targetEntity = null;
            __result = false;
        }
    }
}