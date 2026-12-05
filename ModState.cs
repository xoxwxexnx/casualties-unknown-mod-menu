using System;
using System.Collections.Generic;
using UnityEngine;

namespace CasualtiesUnknownModMenu
{
    public static class ModState
    {
        // Player / Medical toggles
        public static bool GodMode = false;
        public static bool InfiniteStamina = false;
        public static bool InfiniteNeeds = false; // Hunger, thirst, energy
        public static bool InfiniteVitals = false; // Blood volume, oxygen, consciousness, temp
        public static bool NoPainOrBleeding = false;
        public static bool NoSicknessOrRadiation = false;
        public static bool InfiniteDurability = false;
        public static bool InfiniteAmmoAndBattery = false;
        public static bool KeepAchievementsEnabled = true;

        // Movement / World toggles
        public static bool SpeedHack = false;
        public static float SpeedMultiplier = 1.75f;
        public static bool JumpHack = false;
        public static float JumpMultiplier = 1.5f;
        public static bool Noclip = false;
        public static float NoclipSpeed = 20f;
        public static Vector2 NoclipPos = Vector2.zero;
        public static bool Fullbright = false;
        public static float TimeScale = 1.0f;

        // ESP toggles
        public static bool EspEnabled = false;
        public static bool EspEnemies = true;
        public static bool EspItems = false;
        public static bool EspExits = true;
        public static bool EspBoxes = true;
        public static bool EspDistance = true;
        public static float EspMaxDistance = 80f;
        public static string EspItemFilter = "";

        // Item spawner state
        public static string ItemSearch = "";
        public static int SpawnQuantity = 1;
        public static float SpawnCondition = 1.0f;
        public static bool SpawnAtCursor = false;
        public static bool AutoPickupSpawned = true;
        public static List<ItemCatalogEntry> ItemCatalog = new List<ItemCatalogEntry>();
        public static bool ItemCatalogLoaded = false;

        // Status message
        public static string LastStatus = "Ready";
        public static float LastStatusTime = 0f;

        public static void SetStatus(string msg)
        {
            LastStatus = msg;
            LastStatusTime = Time.unscaledTime;
        }
    }

    public readonly struct ItemCatalogEntry
    {
        public readonly string Id;
        public readonly string DisplayName;

        public ItemCatalogEntry(string id, string displayName)
        {
            Id = id;
            DisplayName = string.IsNullOrEmpty(displayName) ? id : displayName;
        }
    }
}
