using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CasualtiesUnknownModMenu
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.casualtiesunknown.modmenu";
        public const string PluginName = "Casualties: Unknown Mod Menu";
        public const string PluginVersion = "1.1.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<KeyCode> MenuToggleKey;
        internal static ConfigEntry<bool> KeybindConfigured;

        private Harmony _harmony;
        private GameObject _hostObject;

        private void Awake()
        {
            Log = Logger;

            MenuToggleKey = Config.Bind(
                "Keybinds",
                "MenuToggleKey",
                KeyCode.Insert,
                "Keyboard key used to toggle the Casualties: Unknown Mod Menu."
            );

            KeybindConfigured = Config.Bind(
                "Keybinds",
                "KeybindConfigured",
                false,
                "Set to true once the user chooses a menu toggle key on first launch."
            );

            _harmony = new Harmony(PluginGuid);
            try
            {
                _harmony.PatchAll(typeof(Patches));
                Log.LogInfo($"{PluginName} v{PluginVersion} loaded (game v{Application.version}) and Harmony patches applied.");
            }
            catch (Exception ex)
            {
                Log.LogError($"Failed to apply Harmony patches: {ex}");
            }

            _hostObject = new GameObject("CasualtiesUnknownModMenuHost");
            DontDestroyOnLoad(_hostObject);
            _hostObject.hideFlags = HideFlags.HideAndDontSave;
            _hostObject.AddComponent<ModMenuBehaviour>();
        }

        private void OnDestroy()
        {
            try
            {
                _harmony?.UnpatchSelf();
            }
            catch (Exception ex)
            {
                Log?.LogWarning($"Error unpatching Harmony: {ex.Message}");
            }
        }
    }

    public class ModMenuBehaviour : MonoBehaviour
    {
        private void Update()
        {
            MenuUI.HandleInput();
            GameActions.Tick();
        }

        private void OnGUI()
        {
            EspRenderer.DrawEsp();
            MenuUI.Draw();
        }
    }
}
