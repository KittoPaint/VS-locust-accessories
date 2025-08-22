using Cairo;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.GameContent;


//[HarmonyPatch(typeof(AiTaskSeekEntity), "ShouldExecute")]
//public static class Patch_AiTaskSeekEntity
//{
//    static void Postfix(AiTaskSeekEntity __instance, ref bool __result)
//    {
//        if (!__result) return;
//        if (__instance.entity == null || __instance.targetEntity == null) return;

//        // Compare owners
//        string ownerSelf = __instance.entity.WatchedAttributes.GetString("guardedPlayerUid", null);

//        if (ownerSelf != null && ownerSelf == __instance.targetEntity.WatchedAttributes.GetString("guardedPlayerUid", null))
//        {
//            // Prevent them from attacking each other
//            __instance.entity.World.Logger.Debug("[SpooderAppreciation] Preventing locust friendly fire between {0} and {1}", __instance.entity.EntityId, __instance.targetEntity.EntityId);
//            __instance.ClearAttacker();
//            __instance.targetEntity = null;
//            __result = false;
//        }
//    }
//}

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

//[HarmonyPatch(typeof(AiTaskSeekTargetingEntity), "ShouldExecute")]
//public static class Patch_AiTaskSeekTargetingEntity
//{
//    static void Postfix(AiTaskSeekTargetingEntity __instance, ref bool __result)
//    {
//        if (!__result) return;
//        if (__instance.entity == null || __instance.targetEntity == null) return;

//        string ownerSelf = __instance.entity.WatchedAttributes.GetString("guardedPlayerUid", null);

//        if (ownerSelf != null && ownerSelf == __instance.targetEntity.WatchedAttributes.GetString("guardedPlayerUid", null))
//        {
//            __instance.entity.World.Logger.Debug("[SpooderAppreciation] Cancelled seeking targeting entity");
//            __instance.ClearAttacker();
//            __instance.targetEntity = null;
//            __result = false;
//        }
//    }
//}

//[HarmonyPatch(typeof(AiTaskMeleeAttack), "ShouldExecute")]
//public static class Patch_AiTaskMeleeAttack
//{
//    static void Postfix(AiTaskMeleeAttack __instance, ref bool __result)
//    {
//        if (!__result) return;
//        if (__instance.entity == null || __instance.targetEntity == null) return;

//        string ownerSelf = __instance.entity.WatchedAttributes.GetString("guardedPlayerUid", null);

//        if (ownerSelf != null && ownerSelf == __instance.targetEntity.WatchedAttributes.GetString("guardedPlayerUid", null))
//        {
//            __instance.entity.World.Logger.Debug("[SpooderAppreciation] Cancelled melee attack: same owner locusts.");
//            __instance.entity.GetBehavior<EntityBehaviorTaskAI>()?.TaskManager?.StopTask(typeof(AiTaskMeleeAttack));
//            __instance.ClearAttacker();
//            __instance.targetEntity = null;
//            __result = false;
//        }
//    }
//}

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