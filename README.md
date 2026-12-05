# Casualties: Unknown Mod Menu

BepInEx 5 (`win_x64`) mod menu and Linux/Steam Proton TUI injector for **Casualties: Unknown** (Unity 2022.3 Mono), with native Omarchy (Quickshell + Wayland + Hyprland) launcher support.

## Quick Install (Linux / Steam Proton)

```bash
curl -fsSL https://raw.githubusercontent.com/xoxwxexnx/casualties-unknown-mod-menu/main/install.sh | bash
```

Then in Steam, right-click **Casualties: Unknown → Properties → Launch Options** and set:

```bash
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

Open **Casualties Unknown Injector** from your app launcher (Quickshell on Omarchy) and pick `[2] Run the game and menu`.

## Features
- Sharp-cornered dark & red IMGUI menu with Linusware-style top category bar (`PLAYER`, `MOVEMENT`, `ITEMS`, `WORLD / ESP`, `UNLOCKS`, `SETTINGS`)
- First-run keyboard keybind prompt (toggle hide/show anytime)
- God mode, full heal & limb reattachment, infinite stamina/needs/vitals/durability/ammo/battery
- Speed & jump multipliers, noclip, teleport to cursor/exit, fullbright, timescale
- Searchable item spawner & repair/refill tools
- Complete level / jump to layer & 2D ESP (enemies/traps, exits/traders, world items)
- Character, ending, course, and Steam achievement unlocker
