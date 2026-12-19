using System;
using System.Collections.Generic;
using UnityEngine;

namespace CasualtiesUnknownModMenu
{
    public static class EspRenderer
    {
        private static Texture2D _pixelTex;
        private static GUIStyle _labelStyle;
        private static float _nextCacheTime = 0f;
        private static readonly List<EspEntry> _cachedEntities = new List<EspEntry>();

        private readonly struct EspEntry
        {
            public readonly Transform Transform;
            public readonly string Label;
            public readonly Color Color;
            public readonly BuildingEntity Building;

            public EspEntry(Transform t, string label, Color color, BuildingEntity b = null)
            {
                Transform = t;
                Label = label;
                Color = color;
                Building = b;
            }
        }

        private static void EnsureAssets()
        {
            if (_pixelTex == null)
            {
                _pixelTex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _pixelTex.SetPixel(0, 0, Color.white);
                _pixelTex.Apply();
            }
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 11,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.UpperCenter,
                    clipping = TextClipping.Overflow
                };
            }
        }

        private static void RefreshEntityCache()
        {
            _cachedEntities.Clear();

            if (ModState.EspEnemies)
            {
                BuildingEntity[] buildings = UnityEngine.Object.FindObjectsOfType<BuildingEntity>();
                for (int i = 0; i < buildings.Length; i++)
                {
                    BuildingEntity b = buildings[i];
                    if (b == null || !b.gameObject.activeInHierarchy) continue;

                    bool isHostile =
                        b.animal ||
                        b.GetComponent<TurretScript>() != null ||
                        b.GetComponent<CeilingTurret>() != null ||
                        b.GetComponent<DroneScript>() != null ||
                        b.GetComponent<LaserDroneScript>() != null ||
                        b.GetComponent<GuardScript>() != null ||
                        b.GetComponent<CrystalEnemy>() != null ||
                        b.GetComponent<BloodSuckerScript>() != null ||
                        b.GetComponent<CaveTicks>() != null ||
                        b.GetComponent<SpiderHandler>() != null ||
                        b.GetComponent<SpiderHandlerTBE>() != null ||
                        b.GetComponent<ElderThornbackBehaviour>() != null ||
                        b.GetComponent<MineScript>() != null ||
                        b.GetComponent<GunmineScript>() != null ||
                        b.GetComponent<BearTrap>() != null ||
                        b.GetComponent<SpikeStabberScript>() != null ||
                        b.GetComponent<FanTrap>() != null ||
                        b.GetComponent<SawbladeScript>() != null ||
                        b.GetComponent<CactusScript>() != null;

                    if (isHostile)
                    {
                        string name = string.IsNullOrEmpty(b.fullName) ? b.name : b.fullName;
                        _cachedEntities.Add(new EspEntry(b.transform, name, new Color(0.95f, 0.2f, 0.25f, 1f), b));
                    }
                }
            }

            if (ModState.EspExits)
            {
                AddComponents<DrillPod>("DRILL POD", new Color(0.2f, 0.95f, 0.45f, 1f));
                AddComponents<CargoDrillPod>("CARGO POD", new Color(0.2f, 0.95f, 0.45f, 1f));
                AddComponents<LifepodController>("LIFEPOD", new Color(0.2f, 0.95f, 0.45f, 1f));
                AddComponents<BioTerminalScript>("BIOTERMINAL", new Color(0.3f, 0.85f, 1f, 1f));
                AddComponents<TraderScript>("TRADER", new Color(1f, 0.8f, 0.2f, 1f));
                AddComponents<MedStationScript>("MEDSTATION", new Color(0.3f, 1f, 0.8f, 1f));
            }
        }

        private static void AddComponents<T>(string label, Color color) where T : Component
        {
            T[] found = UnityEngine.Object.FindObjectsOfType<T>();
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject.activeInHierarchy)
                {
                    _cachedEntities.Add(new EspEntry(found[i].transform, label, color));
                }
            }
        }

        public static void DrawEsp()
        {
            if (!ModState.EspEnabled) return;
            Camera cam = Camera.main;
            Body player = GameActions.GetPlayerBody();
            if (cam == null || player == null) return;

            EnsureAssets();

            if (Time.unscaledTime >= _nextCacheTime)
            {
                _nextCacheTime = Time.unscaledTime + 0.5f;
                RefreshEntityCache();
            }

            Vector3 playerPos = player.transform.position;
            float maxDist = ModState.EspMaxDistance;

            for (int i = 0; i < _cachedEntities.Count; i++)
            {
                EspEntry entry = _cachedEntities[i];
                if (entry.Transform == null || !entry.Transform.gameObject.activeInHierarchy) continue;

                float dist = Vector2.Distance(playerPos, entry.Transform.position);
                if (dist > maxDist) continue;

                string text = entry.Label;
                if (entry.Building != null)
                {
                    text += $" [{Mathf.RoundToInt(entry.Building.health)} HP]";
                }
                if (ModState.EspDistance)
                {
                    text += $" ({dist:F0}m)";
                }

                DrawWorldMarker(cam, entry.Transform.position, text, entry.Color, 34f, 34f);
            }

            if (ModState.EspItems && Item.allItems != null)
            {
                string filter = ModState.EspItemFilter?.Trim() ?? "";
                Color itemColor = new Color(0.95f, 0.65f, 0.25f, 0.95f);

                for (int i = 0; i < Item.allItems.Count; i++)
                {
                    Item item = Item.allItems[i];
                    if (item == null || !item.gameObject.activeInHierarchy) continue;
                    if (item.TryGetParentContainer(out _)) continue;

                    float dist = Vector2.Distance(playerPos, item.transform.position);
                    if (dist > maxDist) continue;

                    string label = item.Stats != null && !string.IsNullOrEmpty(item.Stats.fullName) ? item.Stats.fullName : item.id;
                    if (!string.IsNullOrEmpty(filter) &&
                        label.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                        (item.id == null || item.id.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0))
                    {
                        continue;
                    }

                    if (ModState.EspDistance)
                    {
                        label += $" ({dist:F0}m)";
                    }

                    DrawWorldMarker(cam, item.transform.position, label, itemColor, 18f, 18f);
                }
            }
        }

        private static void DrawWorldMarker(Camera cam, Vector3 worldPos, string text, Color color, float boxW, float boxH)
        {
            Vector3 sp = cam.WorldToScreenPoint(worldPos);
            if (sp.z <= 0f) return;

            float sx = sp.x;
            float sy = Screen.height - sp.y;
            if (sx < -60f || sx > Screen.width + 60f || sy < -60f || sy > Screen.height + 60f) return;

            if (ModState.EspBoxes)
            {
                Rect box = new Rect(sx - boxW * 0.5f, sy - boxH * 0.5f, boxW, boxH);
                DrawRectOutline(box, color, 1f);
            }

            Rect labelRect = new Rect(sx - 90f, sy - boxH * 0.5f - 16f, 180f, 16f);
            _labelStyle.normal.textColor = Color.black;
            GUI.Label(new Rect(labelRect.x + 1f, labelRect.y + 1f, labelRect.width, labelRect.height), text, _labelStyle);
            _labelStyle.normal.textColor = color;
            GUI.Label(labelRect, text, _labelStyle);
        }

        private static void DrawRectOutline(Rect r, Color c, float thickness)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, thickness), _pixelTex);
            GUI.DrawTexture(new Rect(r.x, r.yMax - thickness, r.width, thickness), _pixelTex);
            GUI.DrawTexture(new Rect(r.x, r.y, thickness, r.height), _pixelTex);
            GUI.DrawTexture(new Rect(r.xMax - thickness, r.y, thickness, r.height), _pixelTex);
            GUI.color = prev;
        }
    }
}
