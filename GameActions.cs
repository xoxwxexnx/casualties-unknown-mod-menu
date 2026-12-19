using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace CasualtiesUnknownModMenu
{
    public static class GameActions
    {
        // Fallback list verified against Steam UserGameStatsSchema_4576490.bin (40 achievements, v1.1.0)
        private static readonly string[] AllAchievementIds = new string[]
        {
            "AINTTHATAKICKTOTHEHEAD", "BIOPOD", "CENTEROFATTENTION",
            "CERTAINTYOFSTEEL", "CHARWIN0", "CHARWIN1", "CHARWIN2",
            "COMPANYSWORST", "CONSEQUENCES", "CONSOLATIONPRIZE",
            "DEADMANWALKING", "EXPECTEDOUTCOME", "EXPRESSROUTE",
            "GOODASNEW", "GRADUATE", "HEAVYMETAL", "HOARDER",
            "INANDOUT", "ITREFUSED", "LEUKOCYTEOVERFLOW", "LEVELONEBREACH",
            "LIGHTFOOTED", "MILLIONSTOONE", "MINDWIPE", "MYSURVIVALOVERYOURS",
            "NEURALENHANCEMENT", "NOTACAREINTHEWORLD", "PACIFIST",
            "PLAYINGWITHFIRE", "READINGCOMPREHENSION", "REALSUCKUP",
            "ROUNDANDROUNDWEGO", "SURVIVALVETERAN", "THERMALCAMOUFLAGE",
            "TISBUTASCRATCH", "TOBECONTINUED", "TOPOFTHEFOODCHAIN",
            "TRANSHUMANIST", "WHATHAVEIDONE", "WRONGWAY"
        };

        public static Body GetPlayerBody()
        {
            if (PlayerCamera.main == null)
                return null;
            return PlayerCamera.main.body;
        }

        public static void Tick()
        {
            if (ModState.KeepAchievementsEnabled && SteamManager.disableAchievements)
            {
                SteamManager.disableAchievements = false;
            }

            if (ConsoleScript.instance != null && ConsoleScript.instance.fullBright != ModState.Fullbright)
            {
                ConsoleScript.instance.fullBright = ModState.Fullbright;
            }

            Body body = GetPlayerBody();
            if (body == null)
            {
                ModState.Noclip = false;
                return;
            }

            if (ModState.GodMode)
            {
                ApplyGodModeFrame(body);
            }
            else
            {
                if (ModState.InfiniteStamina)
                {
                    body.stamina = 100f;
                    body.energy = 100f;
                }
                if (ModState.InfiniteNeeds)
                {
                    body.hunger = 100f;
                    body.thirst = 100f;
                    body.energy = 100f;
                }
                if (ModState.InfiniteVitals)
                {
                    body.brainHealth = 100f;
                    body.bloodVolume = 100f;
                    body.bloodOxygen = 100f;
                    body.consciousness = 100f;
                    body.bloodPressure = 120f;
                    body.heartRate = 70f;
                    body.respiratoryRate = 100f;
                    body.temperature = 37f;
                    body.fibrillationProgress = 0f;
                    body.fibrillationForced = false;
                    body.strokeAmount = 0f;
                    body.hasPulmonaryEmbolism = false;
                }
                if (ModState.NoPainOrBleeding)
                {
                    CureBleedingAndPain(body);
                }
                if (ModState.NoSicknessOrRadiation)
                {
                    ClearSicknessAndRadiation(body);
                }
            }

            if (ModState.InfiniteAmmoAndBattery)
            {
                MaintainHeldAmmoAndBattery(body);
            }

            if (ModState.Noclip)
            {
                if (body.rb != null && body.rb.simulated)
                {
                    ModState.NoclipPos = body.transform.position;
                    body.rb.simulated = false;
                }

                Vector2 dir = Vector2.zero;
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) dir.y += 1f;
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) dir.y -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dir.x += 1f;
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) dir.x -= 1f;
                if (dir.sqrMagnitude > 1f) dir.Normalize();

                float mult = Input.GetKey(KeyCode.LeftShift) ? 3.5f : 1f;
                ModState.NoclipPos += dir * Time.unscaledDeltaTime * ModState.NoclipSpeed * mult;
                body.transform.position = ModState.NoclipPos;
            }
        }

        private static void ApplyGodModeFrame(Body body)
        {
            body.brainHealth = 100f;
            body.bloodVolume = 100f;
            body.bloodOxygen = 100f;
            body.bloodPressure = 120f;
            body.heartRate = 70f;
            body.bloodVesselSize = 1f;
            body.bloodViscosity = 0f;
            body.respiratoryRate = 100f;
            body.fibrillationProgress = 0f;
            body.fibrillationForced = false;
            body.strokeAmount = 0f;
            body.hasPulmonaryEmbolism = false;
            body.hunger = 100f;
            body.thirst = 100f;
            body.stamina = 100f;
            body.energy = 100f;
            body.consciousness = 100f;
            body.shock = 0f;
            body.temperature = 37f;
            body.internalBleeding = 0f;
            body.hemothorax = 0f;
            body.septicShock = 0f;
            body.sicknessAmount = 0f;
            body.radiationSickness = 0f;
            body.traumaAmount = 0f;
            body.brainGrowSickness = 0f;
            body.hearingLoss = 0f;
            body.venomCurrent = 0f;
            body.venomTotal = 0f;
            body.barotrauma = 0f;
            body.disfigured = false;
            body.eyeGone = false;
            body.bothEyesGone = false;

            if (body.limbs != null)
            {
                for (int i = 0; i < body.limbs.Length; i++)
                {
                    Limb limb = body.limbs[i];
                    if (limb == null) continue;
                    limb.skinHealth = 100f;
                    limb.muscleHealth = 100f;
                    limb.bleedAmount = 0f;
                    limb.pain = 0f;
                    limb.shrapnel = 0;
                    limb.infected = false;
                    limb.infectionAmount = 0f;
                    limb.broken = false;
                    limb.dislocated = false;
                    limb.boneHealTimer = 0f;
                    limb.dislocationTimer = 0f;
                    if (limb.dismembered)
                    {
                        limb.Reattach();
                    }
                }
            }
        }

        public static void FullHealPlayer()
        {
            Body body = GetPlayerBody();
            if (body == null)
            {
                ModState.SetStatus("No active player in world.");
                return;
            }
            body.Heal(false);
            body.bothEyesGone = false;
            body.shock = 0f;
            ModState.SetStatus("Player fully healed and all limbs restored.");
        }

        public static void CureBleedingAndPain(Body body)
        {
            if (body == null) return;
            body.internalBleeding = 0f;
            body.hemothorax = 0f;
            body.shock = 0f;
            if (body.limbs != null)
            {
                for (int i = 0; i < body.limbs.Length; i++)
                {
                    Limb limb = body.limbs[i];
                    if (limb == null) continue;
                    limb.bleedAmount = 0f;
                    limb.pain = 0f;
                    limb.shrapnel = 0;
                }
            }
        }

        public static void ClearSicknessAndRadiation(Body body)
        {
            if (body == null) return;
            body.sicknessAmount = 0f;
            body.septicShock = 0f;
            body.radiationSickness = 0f;
            body.brainGrowSickness = 0f;
            body.traumaAmount = 0f;
            if (body.limbs != null)
            {
                for (int i = 0; i < body.limbs.Length; i++)
                {
                    Limb limb = body.limbs[i];
                    if (limb == null) continue;
                    limb.infected = false;
                    limb.infectionAmount = 0f;
                }
            }
        }

        public static void MendAllBones()
        {
            Body body = GetPlayerBody();
            if (body == null || body.limbs == null)
            {
                ModState.SetStatus("No active player in world.");
                return;
            }
            for (int i = 0; i < body.limbs.Length; i++)
            {
                Limb limb = body.limbs[i];
                if (limb == null) continue;
                if (limb.broken) limb.MendBone();
                if (limb.dislocated) limb.UnDislocate();
                if (limb.dismembered) limb.Reattach();
            }
            ModState.SetStatus("Mended all fractures, dislocations, and amputations.");
        }

        public static void ToggleNoclip(bool enable)
        {
            Body body = GetPlayerBody();
            ModState.Noclip = enable;
            if (body == null)
            {
                ModState.Noclip = false;
                ModState.SetStatus("No active player in world.");
                return;
            }

            if (enable)
            {
                ModState.NoclipPos = body.transform.position;
                if (body.rb != null) body.rb.simulated = false;
                ModState.SetStatus("Noclip ON (WASD + Shift boost).");
            }
            else
            {
                if (body.rb != null)
                {
                    body.rb.velocity = Vector2.zero;
                    body.rb.simulated = true;
                }
                ModState.SetStatus("Noclip OFF.");
            }
        }

        public static void TeleportToCursor()
        {
            Body body = GetPlayerBody();
            if (body == null || Camera.main == null)
            {
                ModState.SetStatus("No active player/camera in world.");
                return;
            }
            Vector2 target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            body.transform.position = target;
            PlayerCamera.main.transform.position = new Vector3(target.x, target.y, PlayerCamera.main.transform.position.z);
            ModState.NoclipPos = target;
            ModState.SetStatus($"Teleported to ({target.x:F1}, {target.y:F1}).");
        }

        public static void TeleportToExit()
        {
            Body body = GetPlayerBody();
            if (body == null)
            {
                ModState.SetStatus("No active player in world.");
                return;
            }

            Component exitObj =
                (Component)UnityEngine.Object.FindObjectOfType<DrillPod>() ??
                (Component)UnityEngine.Object.FindObjectOfType<CargoDrillPod>() ??
                (Component)UnityEngine.Object.FindObjectOfType<LifepodController>() ??
                (Component)UnityEngine.Object.FindObjectOfType<BioTerminalScript>();

            if (exitObj == null)
            {
                ModState.SetStatus("No DrillPod / Lifepod / BioTerminal found on this layer.");
                return;
            }

            Vector3 target = exitObj.transform.position + Vector3.up * 2f;
            body.transform.position = target;
            PlayerCamera.main.transform.position = new Vector3(target.x, target.y, PlayerCamera.main.transform.position.z);
            ModState.NoclipPos = target;
            ModState.SetStatus($"Teleported to {exitObj.GetType().Name}.");
        }

        public static void ApplyTimeScale(float scale)
        {
            ModState.TimeScale = Mathf.Clamp(scale, 0.1f, 5.0f);
            Time.timeScale = ModState.TimeScale;
            ModState.SetStatus($"Time scale set to {ModState.TimeScale:F2}x.");
        }

        public static void CompleteCurrentLevel()
        {
            if (WorldGeneration.world == null)
            {
                ModState.SetStatus("No active world loaded.");
                return;
            }

            int nextDepth = WorldGeneration.world.biomeDepth + 1;
            int maxIndex = (WorldGeneration.world.biomeTitles != null && WorldGeneration.world.biomeTitles.Length > 0)
                ? WorldGeneration.world.biomeTitles.Length - 1
                : 12;

            if (nextDepth > maxIndex)
                nextDepth = maxIndex;

            WorldGeneration.world.biomeDepth = nextDepth - 1;
            WorldGeneration.world.StartCoroutine(WorldGeneration.world.RegenerateWorld());
            string title = (WorldGeneration.world.biomeTitles != null && nextDepth < WorldGeneration.world.biomeTitles.Length)
                ? WorldGeneration.world.biomeTitles[nextDepth]
                : $"Layer {nextDepth}";
            ModState.SetStatus($"Completed layer -> advancing to Layer {nextDepth} ({title}).");
        }

        public static void JumpToLayer(int targetDepth)
        {
            if (WorldGeneration.world == null)
            {
                ModState.SetStatus("No active world loaded.");
                return;
            }
            int maxIndex = (WorldGeneration.world.biomeTitles != null && WorldGeneration.world.biomeTitles.Length > 0)
                ? WorldGeneration.world.biomeTitles.Length - 1
                : 12;
            targetDepth = Mathf.Clamp(targetDepth, 0, maxIndex);
            WorldGeneration.world.biomeDepth = targetDepth - 1;
            WorldGeneration.world.StartCoroutine(WorldGeneration.world.RegenerateWorld());
            string title = (WorldGeneration.world.biomeTitles != null && targetDepth < WorldGeneration.world.biomeTitles.Length)
                ? WorldGeneration.world.biomeTitles[targetDepth]
                : $"Layer {targetDepth}";
            ModState.SetStatus($"Jumping to Layer {targetDepth} ({title}).");
        }

        public static void EnsureItemCatalogLoaded()
        {
            if (ModState.ItemCatalogLoaded && ModState.ItemCatalog.Count > 0)
                return;

            ModState.ItemCatalog.Clear();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (Item.GlobalItems != null && Item.GlobalItems.Count > 0)
            {
                foreach (var kvp in Item.GlobalItems)
                {
                    if (string.IsNullOrEmpty(kvp.Key) || !seen.Add(kvp.Key)) continue;
                    string display = kvp.Value != null ? kvp.Value.fullName : kvp.Key;
                    ModState.ItemCatalog.Add(new ItemCatalogEntry(kvp.Key, display));
                }
            }
            else
            {
                GameObject[] prefabs = Resources.LoadAll<GameObject>("");
                foreach (GameObject go in prefabs)
                {
                    if (go == null) continue;
                    Item it = go.GetComponent<Item>();
                    if (it != null && seen.Add(go.name))
                    {
                        ModState.ItemCatalog.Add(new ItemCatalogEntry(go.name, go.name));
                    }
                }
            }

            ModState.ItemCatalog.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            ModState.ItemCatalogLoaded = ModState.ItemCatalog.Count > 0;
        }

        public static void SpawnItem(string id, int count, float condition)
        {
            Body body = GetPlayerBody();
            if (body == null)
            {
                ModState.SetStatus("No active player in world.");
                return;
            }

            Vector2 pos = body.transform.position;
            if (ModState.SpawnAtCursor && Camera.main != null)
            {
                pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }

            int spawned = 0;
            for (int i = 0; i < Mathf.Clamp(count, 1, 50); i++)
            {
                try
                {
                    GameObject go = Utils.Create(id, pos, 0f);
                    if (go == null) continue;

                    if (go.TryGetComponent<Item>(out var item))
                    {
                        item.SetCondition(Mathf.Clamp01(condition));
                        if (go.TryGetComponent<AmmoScript>(out var ammo) && ammo.itemType == AmmoScript.AmmoItemType.Magazine)
                        {
                            ammo.rounds = Mathf.RoundToInt(ammo.maxRounds * Mathf.Clamp01(condition));
                        }
                        if (ModState.AutoPickupSpawned && !ModState.SpawnAtCursor)
                        {
                            body.AutoPickUpItem(item);
                        }
                    }
                    spawned++;
                }
                catch (Exception ex)
                {
                    Plugin.Log.LogWarning($"SpawnItem({id}) failed: {ex.Message}");
                }
            }

            ModState.SetStatus(spawned > 0 ? $"Spawned {id} x{spawned}." : $"Failed to spawn '{id}'.");
        }

        public static void RepairAndRefillAllItems()
        {
            int count = 0;
            if (Item.allItems != null)
            {
                for (int i = 0; i < Item.allItems.Count; i++)
                {
                    Item item = Item.allItems[i];
                    if (item == null) continue;
                    item.condition = 1f;
                    if (item.TryGetComponent<AmmoScript>(out var ammo) && ammo.itemType == AmmoScript.AmmoItemType.Magazine)
                    {
                        ammo.rounds = ammo.maxRounds;
                    }
                    count++;
                }
            }
            ModState.SetStatus($"Repaired and refilled {count} active items.");
        }

        private static void MaintainHeldAmmoAndBattery(Body body)
        {
            if (body.slots == null) return;
            for (int i = 0; i < body.slots.Length; i++)
            {
                Item item = body.GetItem(i);
                if (item == null) continue;
                if (item.TryGetComponent<AmmoScript>(out var ammo) && ammo.itemType == AmmoScript.AmmoItemType.Magazine)
                {
                    ammo.rounds = ammo.maxRounds;
                }
                if (item.battery != null && item.battery.hasBattery)
                {
                    item.condition = 1f;
                }
            }
        }

        public static void MaxPlayerSkills()
        {
            Body body = GetPlayerBody();
            if (body == null || body.skills == null)
            {
                ModState.SetStatus("No active player in world.");
                return;
            }
            body.skills.STR = 10;
            body.skills.RES = 10;
            body.skills.INT = 10;
            body.skills.UpdateExpBoundaries();
            ModState.SetStatus("Set STR / RES / INT skills to 10.");
        }

        public static void UnlockAllCharactersAndProgress()
        {
            for (int i = 0; i < 10; i++)
            {
                PlayerPrefs.SetInt("wonchar" + i, 1);
            }
            PlayerPrefs.SetInt("didbiopod", 1);
            PlayerPrefs.SetInt("didescape", 1);
            PlayerPrefs.SetInt("didmerc", 1);
            PlayerPrefs.SetInt("didbasiccourse", 1);
            PlayerPrefs.SetInt("tutorial", 1);
            PlayerPrefs.Save();

            if (PreRunScript.instance != null)
            {
                if (PreRunScript.instance.charImages != null)
                {
                    for (int i = 0; i < PreRunScript.instance.charImages.Count; i++)
                    {
                        if (PreRunScript.instance.charImages[i] != null)
                        {
                            Button btn = PreRunScript.instance.charImages[i].GetComponent<Button>();
                            if (btn != null) btn.interactable = true;
                        }
                    }
                }
                PreRunScript.instance.UpdateEndImages();
            }

            ModState.SetStatus("Unlocked all characters, endings, tutorial, and basic course.");
        }

        public static void UnlockAllSteamAchievements()
        {
            SteamManager.disableAchievements = false;

            HashSet<string> ids = new HashSet<string>(AllAchievementIds, StringComparer.Ordinal);
            try
            {
                uint steamCount = SteamUserStats.GetNumAchievements();
                for (uint i = 0; i < steamCount; i++)
                {
                    string name = SteamUserStats.GetAchievementName(i);
                    if (!string.IsNullOrEmpty(name))
                    {
                        ids.Add(name);
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"SteamUserStats.GetNumAchievements failed (using fallback list): {ex.Message}");
            }

            int setCount = 0;
            bool stored = false;
            try
            {
                foreach (string ach in ids)
                {
                    if (SteamUserStats.SetAchievement(ach))
                    {
                        setCount++;
                    }
                }
                stored = SteamUserStats.StoreStats();
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"Direct SteamUserStats unlock failed, falling back to SteamManager: {ex.Message}");
                foreach (string ach in ids)
                {
                    try
                    {
                        SteamManager.TryUnlockAchievement(ach, true);
                        setCount++;
                    }
                    catch (Exception inner)
                    {
                        Plugin.Log.LogWarning($"UnlockAchievement({ach}) failed: {inner.Message}");
                    }
                }
            }

            ModState.SetStatus($"Unlocked {setCount}/{ids.Count} Steam achievements (StoreStats={stored}).");
        }
    }
}
