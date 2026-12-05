using HarmonyLib;
using UnityEngine;

namespace CasualtiesUnknownModMenu
{
    public static class Patches
    {
        private static bool IsLocalPlayerLimb(Limb limb)
        {
            if (limb == null || PlayerCamera.main == null || PlayerCamera.main.body == null)
                return false;
            return limb.body == PlayerCamera.main.body;
        }

        [HarmonyPatch(typeof(Limb), nameof(Limb.ImpactDamage))]
        [HarmonyPrefix]
        public static bool Prefix_Limb_ImpactDamage(Limb __instance)
        {
            if (ModState.GodMode && IsLocalPlayerLimb(__instance))
                return false;
            return true;
        }

        [HarmonyPatch(typeof(Limb), nameof(Limb.BreakBone))]
        [HarmonyPrefix]
        public static bool Prefix_Limb_BreakBone(Limb __instance)
        {
            if (ModState.GodMode && IsLocalPlayerLimb(__instance))
                return false;
            return true;
        }

        [HarmonyPatch(typeof(Limb), nameof(Limb.Dislocate))]
        [HarmonyPrefix]
        public static bool Prefix_Limb_Dislocate(Limb __instance)
        {
            if (ModState.GodMode && IsLocalPlayerLimb(__instance))
                return false;
            return true;
        }

        [HarmonyPatch(typeof(Limb), nameof(Limb.Dismember))]
        [HarmonyPrefix]
        public static bool Prefix_Limb_Dismember(Limb __instance)
        {
            if (ModState.GodMode && IsLocalPlayerLimb(__instance))
                return false;
            return true;
        }

        [HarmonyPatch(typeof(Limb), nameof(Limb.DamageWearables))]
        [HarmonyPrefix]
        public static bool Prefix_Limb_DamageWearables(Limb __instance)
        {
            if ((ModState.GodMode || ModState.InfiniteDurability) && IsLocalPlayerLimb(__instance))
                return false;
            return true;
        }

        [HarmonyPatch(typeof(Body), nameof(Body.actualMaxSpeed), MethodType.Getter)]
        [HarmonyPostfix]
        public static void Postfix_Body_ActualMaxSpeed(Body __instance, ref float __result)
        {
            if (ModState.SpeedHack && PlayerCamera.main != null && __instance == PlayerCamera.main.body)
            {
                __result *= ModState.SpeedMultiplier;
            }
        }

        [HarmonyPatch(typeof(Body), nameof(Body.actualMoveForce), MethodType.Getter)]
        [HarmonyPostfix]
        public static void Postfix_Body_ActualMoveForce(Body __instance, ref float __result)
        {
            if (ModState.SpeedHack && PlayerCamera.main != null && __instance == PlayerCamera.main.body)
            {
                __result *= ModState.SpeedMultiplier;
            }
        }

        [HarmonyPatch(typeof(Body), nameof(Body.actualJumpSpeed), MethodType.Getter)]
        [HarmonyPostfix]
        public static void Postfix_Body_ActualJumpSpeed(Body __instance, ref float __result)
        {
            if (ModState.JumpHack && PlayerCamera.main != null && __instance == PlayerCamera.main.body)
            {
                __result *= ModState.JumpMultiplier;
            }
        }

        [HarmonyPatch(typeof(Item), nameof(Item.SetCondition))]
        [HarmonyPrefix]
        public static void Prefix_Item_SetCondition(Item __instance, ref float newCond)
        {
            if (ModState.InfiniteDurability && __instance != null && newCond < __instance.condition)
            {
                newCond = Mathf.Max(__instance.condition, 1f);
            }
        }

        [HarmonyPatch(typeof(Item), nameof(Item.HandleDecay))]
        [HarmonyPrefix]
        public static bool Prefix_Item_HandleDecay()
        {
            return !ModState.InfiniteDurability;
        }

        [HarmonyPatch(typeof(BatteryItem), nameof(BatteryItem.DrainCharge))]
        [HarmonyPrefix]
        public static bool Prefix_BatteryItem_DrainCharge()
        {
            return !(ModState.InfiniteDurability || ModState.InfiniteAmmoAndBattery);
        }

        [HarmonyPatch(typeof(Damageable), nameof(Damageable.Damage))]
        [HarmonyPrefix]
        public static bool Prefix_Damageable_Damage(Damageable __instance)
        {
            if (ModState.InfiniteDurability && __instance != null && __instance.GetComponent<Item>() != null)
                return false;
            return true;
        }

        [HarmonyPatch(typeof(ConsoleScript), "CheckForCheats")]
        [HarmonyPrefix]
        public static bool Prefix_ConsoleScript_CheckForCheats()
        {
            return !ModState.KeepAchievementsEnabled;
        }
    }
}
