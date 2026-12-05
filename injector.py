#!/usr/bin/env python3
"""
Casualties: Unknown Mod Menu — Linux / Steam Proton / Omarchy (Wayland + Hyprland) Injector & Launcher.
"""

import os
import re
import shutil
import subprocess
import sys
import time
import zipfile
from pathlib import Path

APP_ID = "4576490"
SCRIPT_DIR = Path(__file__).resolve().parent
VENDOR_BEPINEX_ZIP = SCRIPT_DIR / "vendor/BepInEx_win_x64_5.4.23.2.zip"
BEPINEX_URL = "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.2/BepInEx_win_x64_5.4.23.2.zip"


def find_game_dir() -> Path:
    candidates = [
        Path.home() / ".local/share/Steam/steamapps/common/Casualties Unknown",
        Path.home() / ".steam/steam/steamapps/common/Casualties Unknown",
        Path.home() / ".var/app/com.valvesoftware.Steam/.local/share/Steam/steamapps/common/Casualties Unknown",
    ]
    for steam_root in [
        Path.home() / ".local/share/Steam",
        Path.home() / ".steam/steam",
        Path.home() / ".var/app/com.valvesoftware.Steam/.local/share/Steam",
    ]:
        vdf = steam_root / "steamapps/libraryfolders.vdf"
        if vdf.is_file():
            for m in re.finditer(r'"path"\s+"([^"]+)"', vdf.read_text(errors="ignore")):
                candidates.append(Path(m.group(1)) / "steamapps/common/Casualties Unknown")
    for c in candidates:
        if c.is_dir():
            return c
    return candidates[0]


def find_built_dll() -> Path:
    for p in [
        SCRIPT_DIR / "bin/Release/netstandard2.1/CasualtiesUnknownModMenu.dll",
        SCRIPT_DIR / "dist/CasualtiesUnknownModMenu.dll",
        SCRIPT_DIR / "CasualtiesUnknownModMenu.dll",
    ]:
        if p.is_file():
            return p
    return SCRIPT_DIR / "dist/CasualtiesUnknownModMenu.dll"


GAME_DIR = find_game_dir()
BUILT_DLL = find_built_dll()
PLUGIN_DEST_DIR = GAME_DIR / "BepInEx/plugins/CasualtiesUnknownModMenu"
PLUGIN_DEST_DLL = PLUGIN_DEST_DIR / "CasualtiesUnknownModMenu.dll"
DOORSTOP_CFG = GAME_DIR / "doorstop_config.ini"
MOD_CFG = GAME_DIR / "BepInEx/config/com.casualtiesunknown.modmenu.cfg"
BEPINEX_LOG = GAME_DIR / "BepInEx/LogOutput.log"
LAUNCH_OPT = 'WINEDLLOVERRIDES="winhttp=n,b" %command%'

# Dark & Red sharp ANSI palette
R = "\033[0m"
BOLD = "\033[1m"
RED = "\033[38;5;196m"
DARK_RED = "\033[38;5;160m"
BG_RED = "\033[48;5;160m\033[38;5;255m"
GRAY = "\033[38;5;244m"
WHITE = "\033[38;5;255m"
GREEN = "\033[38;5;46m"
YELLOW = "\033[38;5;220m"


def is_game_running() -> bool:
    res = subprocess.run(["pgrep", "-f", "CasualtiesUnknown.exe"], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    return res.returncode == 0


def is_bepinex_installed() -> bool:
    return (GAME_DIR / "winhttp.dll").is_file() and (GAME_DIR / "BepInEx/core/BepInEx.dll").is_file()


def is_doorstop_enabled() -> bool:
    if not DOORSTOP_CFG.is_file():
        return False
    text = DOORSTOP_CFG.read_text(errors="ignore")
    m = re.search(r"^\s*enabled\s*=\s*(\w+)", text, re.MULTILINE | re.IGNORECASE)
    return bool(m and m.group(1).lower() == "true")


def set_doorstop_enabled(enabled: bool) -> bool:
    if not DOORSTOP_CFG.is_file():
        return False
    text = DOORSTOP_CFG.read_text(errors="ignore")
    val = "true" if enabled else "false"
    if re.search(r"^\s*enabled\s*=\s*\w+", text, re.MULTILINE | re.IGNORECASE):
        new_text = re.sub(r"^(\s*enabled\s*=\s*)\w+", rf"\g<1>{val}", text, count=1, flags=re.MULTILINE | re.IGNORECASE)
    else:
        new_text = text + f"\nenabled = {val}\n"
    DOORSTOP_CFG.write_text(new_text)
    return True


def check_steam_launch_options() -> tuple[bool, str]:
    userdata = Path.home() / ".local/share/Steam/userdata"
    if not userdata.is_dir():
        return False, "Steam userdata directory not found"
    for vdf in userdata.glob("*/config/localconfig.vdf"):
        try:
            content = vdf.read_text(errors="ignore")
            idx = content.find(f'"{APP_ID}"')
            if idx != -1:
                snippet = content[idx : idx + 2000]
                if "winhttp" in snippet and "WINEDLLOVERRIDES" in snippet:
                    return True, f"Configured in {vdf.parent.parent.name}"
        except OSError:
            pass
    return False, "WINEDLLOVERRIDES not detected in localconfig.vdf"


def copy_to_wayland_clipboard(text: str) -> bool:
    if shutil.which("wl-copy"):
        p = subprocess.run(["wl-copy"], input=text.encode(), stderr=subprocess.DEVNULL)
        return p.returncode == 0
    return False


def install_and_arm() -> tuple[bool, str]:
    if not GAME_DIR.is_dir():
        return False, f"Game folder missing: {GAME_DIR}"
    if not BUILT_DLL.is_file():
        return False, f"Built DLL missing: {BUILT_DLL}"
    if not is_bepinex_installed():
        zip_path = VENDOR_BEPINEX_ZIP
        if not zip_path.is_file():
            zip_path.parent.mkdir(parents=True, exist_ok=True)
            dl = subprocess.run(["curl", "-fsSL", BEPINEX_URL, "-o", str(zip_path)], stderr=subprocess.PIPE)
            if dl.returncode != 0 or not zip_path.is_file():
                return False, f"Failed to download BepInEx 5.4.23.2 from GitHub."
        with zipfile.ZipFile(zip_path, "r") as zf:
            zf.extractall(GAME_DIR)
    PLUGIN_DEST_DIR.mkdir(parents=True, exist_ok=True)
    shutil.copy2(BUILT_DLL, PLUGIN_DEST_DLL)
    set_doorstop_enabled(True)
    return True, "BepInEx 5.4.23.2 armed and CasualtiesUnknownModMenu.dll installed."


def disable_injector() -> tuple[bool, str]:
    if not DOORSTOP_CFG.is_file():
        return False, "doorstop_config.ini not found (BepInEx not installed)."
    set_doorstop_enabled(False)
    return True, "Injector disabled (doorstop_config.ini enabled=false). Next launch will be vanilla."


def reset_keybind() -> tuple[bool, str]:
    if not MOD_CFG.is_file():
        return True, "No saved config yet — first-run keybind prompt is already armed."
    text = MOD_CFG.read_text(errors="ignore")
    new_text = re.sub(r"(KeybindConfigured\s*=\s*)\w+", r"\g<1>false", text, flags=re.IGNORECASE)
    MOD_CFG.write_text(new_text)
    return True, "Reset KeybindConfigured=false. Next launch will ask for a menu toggle key."


def uninstall_all() -> tuple[bool, str]:
    removed = []
    for rel in ["BepInEx", "winhttp.dll", "doorstop_config.ini", ".doorstop_version", "changelog.txt"]:
        p = GAME_DIR / rel
        if p.is_dir():
            shutil.rmtree(p)
            removed.append(rel + "/")
        elif p.is_file():
            p.unlink()
            removed.append(rel)
    if not removed:
        return True, "Nothing to remove (game directory is already clean)."
    return True, "Removed: " + ", ".join(removed)


def launch_game_with_mod() -> tuple[bool, str]:
    ok, msg = install_and_arm()
    if not ok:
        return False, msg
    if is_game_running():
        return True, "Game is already running (BepInEx loads on game start; restart the game if you just installed)."
    if not shutil.which("steam"):
        return False, "steam binary not found on PATH."
    env = os.environ.copy()
    env["WINEDLLOVERRIDES"] = "winhttp=n,b"
    subprocess.Popen(
        ["steam", "-applaunch", APP_ID],
        env=env,
        stdout=subprocess.DEVNULL,
        stderr=subprocess.DEVNULL,
        start_new_session=True,
    )
    return True, f"Launched Steam AppID {APP_ID} (Casualties: Unknown) with BepInEx armed."


def print_banner(status_msg: str = ""):
    os.system("clear")
    wayland = os.environ.get("WAYLAND_DISPLAY", "unset")
    hypr = "Hyprland" if os.environ.get("HYPRLAND_INSTANCE_SIGNATURE") else "Other WM"
    running = is_game_running()
    bep = is_bepinex_installed()
    armed = is_doorstop_enabled()
    dll_ok = PLUGIN_DEST_DLL.is_file()
    opt_ok, opt_note = check_steam_launch_options()

    w = 68
    print(f"{DARK_RED}┌{'─' * (w - 2)}┐{R}")
    title = " CASUALTIES: UNKNOWN MOD MENU // PROTON INJECTOR "
    pad = (w - 2 - len(title))
    print(f"{DARK_RED}│{R}{BG_RED}{BOLD}{title}{' ' * max(0, pad)}{R}{DARK_RED}│{R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {GRAY}Session   :{R} {WHITE}{hypr}{R} {GRAY}(WAYLAND_DISPLAY={wayland}){R}")
    print(f"{DARK_RED}│{R} {GRAY}Game      :{R} {GREEN if GAME_DIR.is_dir() else RED}{'Found' if GAME_DIR.is_dir() else 'Missing'}{R} {GRAY}(AppID {APP_ID}){R}")
    print(f"{DARK_RED}│{R} {GRAY}Process   :{R} {GREEN + 'RUNNING' if running else GRAY + 'Not running'}{R}")
    print(f"{DARK_RED}│{R} {GRAY}BepInEx   :{R} {GREEN + 'Installed' if bep else YELLOW + 'Not installed'}{R}  {GRAY}Doorstop:{R} {GREEN + 'ARMED' if armed else RED + 'DISABLED'}{R}")
    print(f"{DARK_RED}│{R} {GRAY}Mod DLL   :{R} {GREEN + 'Installed' if dll_ok else YELLOW + 'Not installed'}{R}")
    print(f"{DARK_RED}│{R} {GRAY}Steam Opt :{R} {GREEN + 'OK' if opt_ok else YELLOW + 'SET IN STEAM'}{R} {GRAY}({opt_note}){R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {RED}[1]{R} {BOLD}{WHITE}Install the menu{R}")
    print(f"{DARK_RED}│{R} {RED}[2]{R} {BOLD}{WHITE}Run the game and menu{R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {GRAY}[K] Reset keybind  [V] Vanilla mode  [C] Copy Steam opt  [Q] Quit{R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {GRAY}Steam Launch Option:{R} {WHITE}{LAUNCH_OPT}{R}")
    print(f"{DARK_RED}└{'─' * (w - 2)}┘{R}")
    if status_msg:
        print(f"\n{RED}>>{R} {WHITE}{status_msg}{R}")


def interactive_loop():
    status = "Ready. Pick [1] to install/update or [2] to run the game and menu."
    while True:
        print_banner(status)
        try:
            choice = input(f"\n{RED}Select [1/2] > {R}").strip().lower()
        except (EOFError, KeyboardInterrupt):
            print()
            return

        if choice == "1":
            _, status = install_and_arm()
        elif choice == "2":
            _, status = launch_game_with_mod()
        elif choice == "k":
            _, status = reset_keybind()
        elif choice == "v":
            _, status = disable_injector()
        elif choice == "c":
            if copy_to_wayland_clipboard(LAUNCH_OPT):
                status = f"Copied to Wayland clipboard: {LAUNCH_OPT}"
            else:
                status = f"wl-copy unavailable; set manually: {LAUNCH_OPT}"
        elif choice == "q":
            return
        else:
            status = f"Unknown option '{choice}'."


def main():
    if "--install" in sys.argv:
        ok, msg = install_and_arm()
        print(msg)
        sys.exit(0 if ok else 1)
    if "--disable" in sys.argv:
        ok, msg = disable_injector()
        print(msg)
        sys.exit(0 if ok else 1)
    if "--status" in sys.argv:
        print(f"game_dir={GAME_DIR.is_dir()} bepinex={is_bepinex_installed()} armed={is_doorstop_enabled()} dll={PLUGIN_DEST_DLL.is_file()} running={is_game_running()}")
        sys.exit(0)
    interactive_loop()


if __name__ == "__main__":
    main()
