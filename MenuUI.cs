using System;
using UnityEngine;

namespace CasualtiesUnknownModMenu
{
    public static class MenuUI
    {
        private enum Tab
        {
            Player,
            Movement,
            Items,
            WorldEsp,
            Unlocks,
            Settings
        }

        private static readonly string[] TabNames =
        {
            "PLAYER",
            "MOVEMENT",
            "ITEMS",
            "WORLD / ESP",
            "UNLOCKS",
            "SETTINGS"
        };

        private static Tab _activeTab = Tab.Player;
        private static bool _menuVisible = false;
        private static bool _waitingForRebind = false;
        private static bool _stylesReady = false;
        private static float _keyCaptureReadyTime = 0f;
        private static float _nextToggleAllowedTime = 0f;
        private static readonly KeyCode[] BindableKeys = BuildBindableKeyList();

        private static KeyCode[] BuildBindableKeyList()
        {
            var list = new System.Collections.Generic.List<KeyCode>();
            foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
            {
                if (k == KeyCode.None) continue;
                if (k == KeyCode.Numlock || k == KeyCode.CapsLock || k == KeyCode.ScrollLock) continue;
                if (k >= KeyCode.Mouse0 && k <= KeyCode.Mouse6) continue;
                if (k >= KeyCode.JoystickButton0) continue;
                list.Add(k);
            }
            return list.ToArray();
        }

        private static Rect _windowRect = new Rect(60f, 60f, 660f, 490f);
        private static Vector2 _scrollPos = Vector2.zero;
        private static Vector2 _itemScrollPos = Vector2.zero;
        private static int _selectedLayer = 0;

        // Sharp 1x1 solid textures (no rounded corners anywhere)
        private static Texture2D _texBg;
        private static Texture2D _texPanel;
        private static Texture2D _texControl;
        private static Texture2D _texControlHover;
        private static Texture2D _texRed;
        private static Texture2D _texRedBright;
        private static Texture2D _texBorder;
        private static Texture2D _texInput;
        private static Texture2D _texToggleOff;

        private static GUIStyle _windowStyle;
        private static GUIStyle _titleStyle;
        private static GUIStyle _tabStyle;
        private static GUIStyle _tabActiveStyle;
        private static GUIStyle _sectionHeaderStyle;
        private static GUIStyle _labelStyle;
        private static GUIStyle _mutedLabelStyle;
        private static GUIStyle _buttonStyle;
        private static GUIStyle _redButtonStyle;
        private static GUIStyle _textFieldStyle;
        private static GUIStyle _boxStyle;

        private static readonly Color ColBg = new Color(0.055f, 0.055f, 0.068f, 0.97f);
        private static readonly Color ColPanel = new Color(0.085f, 0.085f, 0.105f, 1f);
        private static readonly Color ColControl = new Color(0.125f, 0.125f, 0.155f, 1f);
        private static readonly Color ColControlHover = new Color(0.20f, 0.10f, 0.12f, 1f);
        private static readonly Color ColRed = new Color(0.78f, 0.11f, 0.17f, 1f);
        private static readonly Color ColRedBright = new Color(0.90f, 0.16f, 0.22f, 1f);
        private static readonly Color ColBorder = new Color(0.20f, 0.20f, 0.25f, 1f);
        private static readonly Color ColText = new Color(0.92f, 0.92f, 0.95f, 1f);
        private static readonly Color ColMuted = new Color(0.58f, 0.58f, 0.65f, 1f);

        private static Texture2D MakeTex(Color c)
        {
            Texture2D t = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }

        private static void EnsureStyles()
        {
            if (_stylesReady && _texBg != null) return;

            _texBg = MakeTex(ColBg);
            _texPanel = MakeTex(ColPanel);
            _texControl = MakeTex(ColControl);
            _texControlHover = MakeTex(ColControlHover);
            _texRed = MakeTex(ColRed);
            _texRedBright = MakeTex(ColRedBright);
            _texBorder = MakeTex(ColBorder);
            _texInput = MakeTex(new Color(0.065f, 0.065f, 0.085f, 1f));
            _texToggleOff = MakeTex(new Color(0.16f, 0.16f, 0.20f, 1f));

            _windowStyle = new GUIStyle
            {
                normal = { background = _texBg, textColor = ColText },
                padding = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(0, 0, 0, 0)
            };

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                normal = { textColor = ColText },
                padding = new RectOffset(10, 6, 0, 0)
            };

            _tabStyle = new GUIStyle
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { background = _texPanel, textColor = ColMuted },
                hover = { background = _texControlHover, textColor = ColText },
                active = { background = _texRed, textColor = Color.white },
                margin = new RectOffset(0, 0, 0, 0),
                padding = new RectOffset(6, 6, 6, 6)
            };

            _tabActiveStyle = new GUIStyle(_tabStyle)
            {
                normal = { background = _texRed, textColor = Color.white },
                hover = { background = _texRedBright, textColor = Color.white }
            };

            _sectionHeaderStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                normal = { textColor = ColRedBright },
                margin = new RectOffset(0, 0, 6, 3)
            };

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = ColText },
                alignment = TextAnchor.MiddleLeft
            };

            _mutedLabelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 11,
                normal = { textColor = ColMuted },
                alignment = TextAnchor.MiddleLeft
            };

            _buttonStyle = new GUIStyle
            {
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { background = _texControl, textColor = ColText },
                hover = { background = _texControlHover, textColor = Color.white },
                active = { background = _texRed, textColor = Color.white },
                padding = new RectOffset(8, 8, 5, 5),
                margin = new RectOffset(2, 2, 2, 2)
            };

            _redButtonStyle = new GUIStyle(_buttonStyle)
            {
                normal = { background = _texRed, textColor = Color.white },
                hover = { background = _texRedBright, textColor = Color.white },
                active = { background = ColRed.a > 0 ? _texRed : _texRedBright, textColor = Color.white }
            };

            _textFieldStyle = new GUIStyle(GUI.skin.textField)
            {
                fontSize = 12,
                normal = { background = _texInput, textColor = ColText },
                focused = { background = _texInput, textColor = Color.white },
                hover = { background = _texInput, textColor = ColText },
                padding = new RectOffset(6, 6, 4, 4),
                border = new RectOffset(0, 0, 0, 0)
            };

            _boxStyle = new GUIStyle
            {
                normal = { background = _texPanel },
                padding = new RectOffset(8, 8, 8, 8),
                margin = new RectOffset(0, 0, 4, 4)
            };

            _stylesReady = true;
        }

        public static void HandleInput()
        {
            if (_keyCaptureReadyTime <= 0f)
            {
                _keyCaptureReadyTime = Time.unscaledTime + 0.4f;
            }

            if (!Plugin.KeybindConfigured.Value)
            {
                if (Time.unscaledTime < _keyCaptureReadyTime) return;
                KeyCode pressed = PollPressedBindableKey();
                if (pressed != KeyCode.None)
                {
                    KeyCode chosen = (pressed == KeyCode.Escape) ? KeyCode.Insert : pressed;
                    Plugin.MenuToggleKey.Value = chosen;
                    Plugin.KeybindConfigured.Value = true;
                    _menuVisible = true;
                    _nextToggleAllowedTime = Time.unscaledTime + 0.25f;
                    ModState.SetStatus($"Menu toggle key bound to [{chosen}].");
                }
                return;
            }

            if (_waitingForRebind)
            {
                if (Time.unscaledTime < _keyCaptureReadyTime) return;
                KeyCode pressed = PollPressedBindableKey();
                if (pressed != KeyCode.None)
                {
                    if (pressed == KeyCode.Escape)
                    {
                        _waitingForRebind = false;
                        ModState.SetStatus("Keybind change cancelled.");
                    }
                    else
                    {
                        Plugin.MenuToggleKey.Value = pressed;
                        _waitingForRebind = false;
                        _nextToggleAllowedTime = Time.unscaledTime + 0.25f;
                        ModState.SetStatus($"Menu toggle key rebound to [{pressed}].");
                    }
                }
                return;
            }

            if (Time.unscaledTime < _nextToggleAllowedTime) return;

            KeyCode toggleKey = Plugin.MenuToggleKey.Value;
            if (toggleKey != KeyCode.None && Input.GetKeyDown(toggleKey))
            {
                _menuVisible = !_menuVisible;
                _nextToggleAllowedTime = Time.unscaledTime + 0.12f;
            }
        }

        private static KeyCode PollPressedBindableKey()
        {
            for (int i = 0; i < BindableKeys.Length; i++)
            {
                KeyCode k = BindableKeys[i];
                if (Input.GetKeyDown(k))
                {
                    return k;
                }
            }
            return KeyCode.None;
        }

        public static void Draw()
        {
            EnsureStyles();

            if (!Plugin.KeybindConfigured.Value)
            {
                DrawFirstRunKeybindPrompt();
                return;
            }

            if (!_menuVisible) return;

            _windowRect.x = Mathf.Clamp(_windowRect.x, 0f, Mathf.Max(0f, Screen.width - _windowRect.width));
            _windowRect.y = Mathf.Clamp(_windowRect.y, 0f, Mathf.Max(0f, Screen.height - _windowRect.height));

            _windowRect = GUI.Window(94821, _windowRect, DrawMainWindow, "", _windowStyle);
        }

        private static void DrawFirstRunKeybindPrompt()
        {
            float w = 440f;
            float h = 170f;
            Rect r = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

            GUI.DrawTexture(r, _texBg);
            DrawBorder(r, _texRed, 1f);

            // Top red accent bar
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, 28f), _texRed);
            GUI.Label(new Rect(r.x + 10f, r.y, r.width - 20f, 28f), "Casualties: Unknown Mod Menu", _titleStyle);

            GUI.Label(new Rect(r.x + 14f, r.y + 40f, r.width - 28f, 22f), "FIRST-RUN KEYBIND SETUP", _sectionHeaderStyle);
            GUI.Label(new Rect(r.x + 14f, r.y + 66f, r.width - 28f, 40f),
                "Press any keyboard key now to set your menu toggle button.\nPress ESC to use Insert by default.",
                _labelStyle);

            Rect hintBox = new Rect(r.x + 14f, r.y + 118f, r.width - 28f, 32f);
            GUI.DrawTexture(hintBox, _texPanel);
            DrawBorder(hintBox, _texBorder, 1f);
            GUI.Label(new Rect(hintBox.x + 10f, hintBox.y + 6f, hintBox.width - 20f, 20f),
                "Waiting for key press (e.g. RightShift, Insert, F1)...", _mutedLabelStyle);
        }

        private static void DrawMainWindow(int id)
        {
            Rect full = new Rect(0f, 0f, _windowRect.width, _windowRect.height);
            DrawBorder(full, _texBorder, 1f);

            // Header bar (draggable, no permanent close button — toggle only via keybind)
            Rect headerRect = new Rect(1f, 1f, _windowRect.width - 2f, 28f);
            GUI.DrawTexture(headerRect, _texPanel);
            GUI.DrawTexture(new Rect(1f, 1f, 4f, 28f), _texRed);
            GUI.Label(new Rect(8f, 1f, _windowRect.width - 170f, 28f), "Casualties: Unknown Mod Menu", _titleStyle);
            GUI.Label(new Rect(_windowRect.width - 155f, 1f, 148f, 28f), $"[{Plugin.MenuToggleKey.Value}] Hide/Show", _mutedLabelStyle);

            GUI.DragWindow(new Rect(0f, 0f, _windowRect.width, 28f));

            // Top category bar (Linusware style)
            float tabY = 29f;
            float tabH = 26f;
            float tabW = (_windowRect.width - 2f) / TabNames.Length;
            GUI.DrawTexture(new Rect(1f, tabY, _windowRect.width - 2f, tabH), _texPanel);

            for (int i = 0; i < TabNames.Length; i++)
            {
                Rect tr = new Rect(1f + i * tabW, tabY, tabW, tabH);
                bool active = (int)_activeTab == i;
                if (GUI.Button(tr, TabNames[i], active ? _tabActiveStyle : _tabStyle))
                {
                    _activeTab = (Tab)i;
                    _scrollPos = Vector2.zero;
                }
                if (i < TabNames.Length - 1)
                {
                    GUI.DrawTexture(new Rect(tr.xMax - 1f, tr.y, 1f, tr.height), _texBorder);
                }
            }

            // Red separator line under top category bar
            GUI.DrawTexture(new Rect(1f, tabY + tabH, _windowRect.width - 2f, 2f), _texRed);

            // Content area
            float contentY = tabY + tabH + 8f;
            float contentH = _windowRect.height - contentY - 30f;
            Rect contentRect = new Rect(10f, contentY, _windowRect.width - 20f, contentH);

            GUILayout.BeginArea(contentRect);
            _scrollPos = GUILayout.BeginScrollView(_scrollPos, false, false);

            switch (_activeTab)
            {
                case Tab.Player: DrawPlayerTab(); break;
                case Tab.Movement: DrawMovementTab(); break;
                case Tab.Items: DrawItemsTab(); break;
                case Tab.WorldEsp: DrawWorldEspTab(); break;
                case Tab.Unlocks: DrawUnlocksTab(); break;
                case Tab.Settings: DrawSettingsTab(); break;
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();

            // Bottom status bar
            Rect statusRect = new Rect(1f, _windowRect.height - 25f, _windowRect.width - 2f, 24f);
            GUI.DrawTexture(statusRect, _texPanel);
            GUI.DrawTexture(new Rect(1f, statusRect.y, _windowRect.width - 2f, 1f), _texBorder);

            string layerInfo = (WorldGeneration.world != null)
                ? $"Layer {WorldGeneration.world.biomeDepth}"
                : "Main Menu";
            string statusText = $" [{layerInfo}]  {ModState.LastStatus}";
            GUI.Label(new Rect(6f, statusRect.y + 2f, _windowRect.width - 150f, 20f), statusText, _mutedLabelStyle);
            GUI.Label(new Rect(_windowRect.width - 140f, statusRect.y + 2f, 134f, 20f),
                $"Toggle: [{Plugin.MenuToggleKey.Value}]", _mutedLabelStyle);
        }

        private static void DrawPlayerTab()
        {
            GUILayout.Label("SURVIVAL & GOD MODE", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            ModState.GodMode = DrawToggle("God Mode (No Damage, Fractures, Dismemberment, Full Vitals)", ModState.GodMode);
            ModState.InfiniteStamina = DrawToggle("Infinite Stamina & Energy", ModState.InfiniteStamina);
            ModState.InfiniteNeeds = DrawToggle("Infinite Hunger & Thirst", ModState.InfiniteNeeds);
            ModState.InfiniteVitals = DrawToggle("Lock Blood, Oxygen, Temp & Consciousness", ModState.InfiniteVitals);
            ModState.NoPainOrBleeding = DrawToggle("No Pain, Shock, or Bleeding", ModState.NoPainOrBleeding);
            ModState.NoSicknessOrRadiation = DrawToggle("No Infection, Sickness, or Radiation", ModState.NoSicknessOrRadiation);
            ModState.InfiniteDurability = DrawToggle("Infinite Item & Armor Durability (No Decay)", ModState.InfiniteDurability);
            ModState.InfiniteAmmoAndBattery = DrawToggle("Infinite Held Magazine Ammo & Battery", ModState.InfiniteAmmoAndBattery);

            GUILayout.EndVertical();

            GUILayout.Label("MEDICAL & SKILLS ACTIONS", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("FULL HEAL & REATTACH ALL", _redButtonStyle, GUILayout.Height(28f)))
                GameActions.FullHealPlayer();
            if (GUILayout.Button("MEND BONES & JOINTS", _buttonStyle, GUILayout.Height(28f)))
                GameActions.MendAllBones();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("STOP BLEEDING & PAIN", _buttonStyle, GUILayout.Height(26f)))
            {
                Body b = GameActions.GetPlayerBody();
                if (b != null) { GameActions.CureBleedingAndPain(b); ModState.SetStatus("Cleared bleeding and pain."); }
                else ModState.SetStatus("No active player in world.");
            }
            if (GUILayout.Button("CURE INFECTION & RADS", _buttonStyle, GUILayout.Height(26f)))
            {
                Body b = GameActions.GetPlayerBody();
                if (b != null) { GameActions.ClearSicknessAndRadiation(b); ModState.SetStatus("Cleared sickness, infection, and radiation."); }
                else ModState.SetStatus("No active player in world.");
            }
            if (GUILayout.Button("MAX SKILLS (10/10/10)", _buttonStyle, GUILayout.Height(26f)))
                GameActions.MaxPlayerSkills();
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
        }

        private static void DrawMovementTab()
        {
            GUILayout.Label("MOVEMENT & PHYSICS", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            ModState.SpeedHack = DrawToggle($"Speed Multiplier ({ModState.SpeedMultiplier:F2}x)", ModState.SpeedHack);
            ModState.SpeedMultiplier = DrawSlider("Move Speed", ModState.SpeedMultiplier, 1.0f, 5.0f);

            ModState.JumpHack = DrawToggle($"Jump Multiplier ({ModState.JumpMultiplier:F2}x)", ModState.JumpHack);
            ModState.JumpMultiplier = DrawSlider("Jump Boost", ModState.JumpMultiplier, 1.0f, 4.0f);

            bool noclipNow = DrawToggle($"Noclip / Free Fly (WASD + Shift) [{ModState.NoclipSpeed:F0}]", ModState.Noclip);
            if (noclipNow != ModState.Noclip)
            {
                GameActions.ToggleNoclip(noclipNow);
            }
            ModState.NoclipSpeed = DrawSlider("Noclip Speed", ModState.NoclipSpeed, 5f, 60f);

            ModState.Fullbright = DrawToggle("Fullbright (Disable Darkness)", ModState.Fullbright);

            GUILayout.EndVertical();

            GUILayout.Label("TELEPORT & TIME", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("TELEPORT TO CURSOR", _redButtonStyle, GUILayout.Height(28f)))
                GameActions.TeleportToCursor();
            if (GUILayout.Button("TELEPORT TO EXIT / POD", _buttonStyle, GUILayout.Height(28f)))
                GameActions.TeleportToExit();
            GUILayout.EndHorizontal();

            float newScale = DrawSlider("Game Time Scale", ModState.TimeScale, 0.25f, 4.0f);
            if (Mathf.Abs(newScale - ModState.TimeScale) > 0.01f)
            {
                GameActions.ApplyTimeScale(newScale);
            }
            if (GUILayout.Button("RESET TIME SCALE (1.0x)", _buttonStyle, GUILayout.Height(24f)))
                GameActions.ApplyTimeScale(1.0f);

            GUILayout.EndVertical();
        }

        private static void DrawItemsTab()
        {
            GameActions.EnsureItemCatalogLoaded();

            GUILayout.Label("ITEM SPAWNER & INVENTORY TOOLS", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Search:", _labelStyle, GUILayout.Width(55f));
            ModState.ItemSearch = GUILayout.TextField(ModState.ItemSearch ?? "", _textFieldStyle);
            if (GUILayout.Button("CLEAR", _buttonStyle, GUILayout.Width(60f)))
                ModState.ItemSearch = "";
            GUILayout.EndHorizontal();

            ModState.SpawnQuantity = Mathf.RoundToInt(DrawSlider("Quantity", ModState.SpawnQuantity, 1f, 20f));
            ModState.SpawnCondition = DrawSlider("Condition", ModState.SpawnCondition, 0.1f, 1.0f);

            GUILayout.BeginHorizontal();
            ModState.SpawnAtCursor = DrawToggle("Spawn At Cursor", ModState.SpawnAtCursor);
            ModState.AutoPickupSpawned = DrawToggle("Auto-Pickup", ModState.AutoPickupSpawned);
            GUILayout.EndHorizontal();

            if (GUILayout.Button("REPAIR & REFILL ALL ACTIVE ITEMS / MAGS", _redButtonStyle, GUILayout.Height(26f)))
                GameActions.RepairAndRefillAllItems();

            GUILayout.EndVertical();

            GUILayout.Label($"ITEM CATALOG ({ModState.ItemCatalog.Count} ITEMS)", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            _itemScrollPos = GUILayout.BeginScrollView(_itemScrollPos, GUILayout.Height(175f));
            string q = (ModState.ItemSearch ?? "").Trim();
            int shown = 0;

            for (int i = 0; i < ModState.ItemCatalog.Count; i++)
            {
                ItemCatalogEntry entry = ModState.ItemCatalog[i];
                if (!string.IsNullOrEmpty(q) &&
                    entry.Id.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                    entry.DisplayName.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                GUILayout.BeginHorizontal();
                GUILayout.Label($"{entry.DisplayName}  [{entry.Id}]", _labelStyle);
                if (GUILayout.Button("SPAWN", _buttonStyle, GUILayout.Width(68f), GUILayout.Height(20f)))
                {
                    GameActions.SpawnItem(entry.Id, ModState.SpawnQuantity, ModState.SpawnCondition);
                }
                GUILayout.EndHorizontal();

                shown++;
                if (shown >= 80)
                {
                    GUILayout.Label("... refine search to see more items ...", _mutedLabelStyle);
                    break;
                }
            }

            if (shown == 0)
            {
                GUILayout.Label("No items matched (load into a world if catalog is empty).", _mutedLabelStyle);
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        private static void DrawWorldEspTab()
        {
            GUILayout.Label("LEVEL / LAYER PROGRESSION", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            string curLayer = (WorldGeneration.world != null)
                ? $"Current Layer: {WorldGeneration.world.biomeDepth}"
                : "Current Layer: Not in world";
            GUILayout.Label(curLayer, _labelStyle);

            if (GUILayout.Button("COMPLETE LEVEL (ADVANCE TO NEXT LAYER)", _redButtonStyle, GUILayout.Height(30f)))
            {
                GameActions.CompleteCurrentLevel();
            }

            int maxLayer = (WorldGeneration.world != null && WorldGeneration.world.biomeTitles != null && WorldGeneration.world.biomeTitles.Length > 0)
                ? WorldGeneration.world.biomeTitles.Length - 1
                : 10;
            _selectedLayer = Mathf.RoundToInt(DrawSlider("Target Layer Index", _selectedLayer, 0f, maxLayer));

            string targetName = (WorldGeneration.world != null && WorldGeneration.world.biomeTitles != null && _selectedLayer < WorldGeneration.world.biomeTitles.Length)
                ? WorldGeneration.world.biomeTitles[_selectedLayer]
                : $"Layer {_selectedLayer}";

            if (GUILayout.Button($"JUMP TO LAYER {_selectedLayer} ({targetName})", _buttonStyle, GUILayout.Height(26f)))
            {
                GameActions.JumpToLayer(_selectedLayer);
            }

            GUILayout.EndVertical();

            GUILayout.Label("2D ESP OVERLAY", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            ModState.EspEnabled = DrawToggle("Enable ESP Master Switch", ModState.EspEnabled);
            ModState.EspEnemies = DrawToggle("Show Enemies, Turrets & Traps (Red)", ModState.EspEnemies);
            ModState.EspExits = DrawToggle("Show Exits, DrillPods, Traders & MedStations", ModState.EspExits);
            ModState.EspItems = DrawToggle("Show World Items (Orange)", ModState.EspItems);
            ModState.EspBoxes = DrawToggle("Draw 2D Sharp Boxes", ModState.EspBoxes);
            ModState.EspDistance = DrawToggle("Show Distance (m)", ModState.EspDistance);
            ModState.EspMaxDistance = DrawSlider("ESP Max Distance", ModState.EspMaxDistance, 15f, 200f);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Item ESP Filter:", _labelStyle, GUILayout.Width(100f));
            ModState.EspItemFilter = GUILayout.TextField(ModState.EspItemFilter ?? "", _textFieldStyle);
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
        }

        private static void DrawUnlocksTab()
        {
            GUILayout.Label("UNLOCKER", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            ModState.KeepAchievementsEnabled = DrawToggle("Keep Steam Achievements Enabled While Cheating", ModState.KeepAchievementsEnabled);

            GUILayout.Space(6f);
            if (GUILayout.Button("UNLOCK ALL CHARACTERS, ENDINGS & COURSES", _redButtonStyle, GUILayout.Height(30f)))
            {
                GameActions.UnlockAllCharactersAndProgress();
            }

            GUILayout.Space(4f);
            if (GUILayout.Button("UNLOCK ALL STEAM ACHIEVEMENTS", _buttonStyle, GUILayout.Height(28f)))
            {
                GameActions.UnlockAllSteamAchievements();
            }

            GUILayout.Space(4f);
            GUILayout.Label("Unlocks all playable characters (wonchar0..9), Biopod/Escape/Merc endings, tutorial, and basic course in PlayerPrefs.", _mutedLabelStyle);

            GUILayout.EndVertical();
        }

        private static void DrawSettingsTab()
        {
            GUILayout.Label("MENU KEYBIND & CONFIG", _sectionHeaderStyle);
            GUILayout.BeginVertical(_boxStyle);

            GUILayout.BeginHorizontal();
            GUILayout.Label($"Current Menu Toggle Key: [{Plugin.MenuToggleKey.Value}]", _labelStyle);
            string bindBtnLabel = _waitingForRebind ? "PRESS ANY KEY (ESC CANCEL)..." : "REBIND MENU KEY";
            if (GUILayout.Button(bindBtnLabel, _waitingForRebind ? _redButtonStyle : _buttonStyle, GUILayout.Width(210f), GUILayout.Height(26f)))
            {
                _waitingForRebind = !_waitingForRebind;
                _keyCaptureReadyTime = Time.unscaledTime + 0.25f;
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            if (GUILayout.Button("DISABLE ALL ACTIVE CHEATS", _buttonStyle, GUILayout.Height(26f)))
            {
                ModState.GodMode = false;
                ModState.InfiniteStamina = false;
                ModState.InfiniteNeeds = false;
                ModState.InfiniteVitals = false;
                ModState.NoPainOrBleeding = false;
                ModState.NoSicknessOrRadiation = false;
                ModState.InfiniteDurability = false;
                ModState.InfiniteAmmoAndBattery = false;
                ModState.SpeedHack = false;
                ModState.JumpHack = false;
                ModState.Fullbright = false;
                ModState.EspEnabled = false;
                if (ModState.Noclip) GameActions.ToggleNoclip(false);
                GameActions.ApplyTimeScale(1.0f);
                ModState.SetStatus("All cheats disabled.");
            }

            GUILayout.Space(8f);
            GUILayout.Label($"Plugin: {Plugin.PluginName} v{Plugin.PluginVersion}", _mutedLabelStyle);
            GUILayout.Label("Config saved in BepInEx/config/com.casualtiesunknown.modmenu.cfg", _mutedLabelStyle);

            GUILayout.EndVertical();
        }

        private static bool DrawToggle(string label, bool value)
        {
            GUILayout.BeginHorizontal(GUILayout.Height(22f));
            Rect boxRect = GUILayoutUtility.GetRect(16f, 16f, GUILayout.Width(16f), GUILayout.Height(16f));
            boxRect.y += 3f;

            GUI.DrawTexture(boxRect, value ? _texRed : _texToggleOff);
            DrawBorder(boxRect, value ? _texRedBright : _texBorder, 1f);

            GUILayout.Space(6f);
            bool clicked = GUILayout.Button(label, _labelStyle, GUILayout.ExpandWidth(true), GUILayout.Height(20f));
            if (Event.current.type == EventType.MouseDown && boxRect.Contains(Event.current.mousePosition))
            {
                clicked = true;
                Event.current.Use();
            }

            GUILayout.EndHorizontal();
            return clicked ? !value : value;
        }

        private static float DrawSlider(string label, float value, float min, float max)
        {
            GUILayout.BeginHorizontal(GUILayout.Height(22f));
            GUILayout.Label($"{label}: {value:F2}", _labelStyle, GUILayout.Width(160f));
            float res = GUILayout.HorizontalSlider(value, min, max);
            GUILayout.EndHorizontal();
            return res;
        }

        private static void DrawBorder(Rect r, Texture2D tex, float t)
        {
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, t), tex);
            GUI.DrawTexture(new Rect(r.x, r.yMax - t, r.width, t), tex);
            GUI.DrawTexture(new Rect(r.x, r.y, t, r.height), tex);
            GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, r.height), tex);
        }
    }
}
