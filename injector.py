#!/usr/bin/env python3
"""
Casualties: Unknown Mod Menu — Linux / Steam Proton / Omarchy (Wayland + Hyprland) Injector & Launcher.
"""

import argparse
import hashlib
import os
import re
import shutil
import subprocess
import sys
import time
import zipfile
from pathlib import Path

APP_ID = "4576490"
MOD_VERSION = "1.1.0"
APP_SHORTCUT_NAME = "Casualties Unknown Mod Menu"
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


def check_proton_mapping() -> tuple[bool, str]:
    steam_roots = [
        Path.home() / ".local/share/Steam",
        Path.home() / ".steam/steam",
        Path.home() / ".var/app/com.valvesoftware.Steam/.local/share/Steam",
    ]
    for root in steam_roots:
        cfg = root / "config/config.vdf"
        if not cfg.is_file():
            continue
        text = cfg.read_text(errors="ignore")
        m_map = re.search(
            rf'"{APP_ID}"\s*\{{\s*"name"\s*"([^"]+)"',
            text,
            re.MULTILINE,
        )
        if not m_map:
            return True, "Steam default Proton"
        tool = m_map.group(1)
        installed = set()
        compat_dir = root / "compatibilitytools.d"
        if compat_dir.is_dir():
            installed.update(p.name for p in compat_dir.iterdir() if p.is_dir())
        common_dir = root / "steamapps/common"
        if common_dir.is_dir():
            installed.update(p.name for p in common_dir.iterdir() if p.is_dir() and "proton" in p.name.lower())
        if tool in installed or tool.startswith("proton_"):
            return True, tool
        return False, f"MISSING '{tool}' (switch in Steam Compatibility)"
    return True, "Steam config not found"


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


def register_shortcut() -> tuple[bool, str]:
    cli_bin = Path.home() / ".local/bin/cu-mod"
    launcher = cli_bin if cli_bin.is_file() else (SCRIPT_DIR / "launch_injector.sh")
    if shutil.which("omarchy"):
        res = subprocess.run(
            ["omarchy", "tui", "install", APP_SHORTCUT_NAME, str(launcher), "float", "utilities-terminal"],
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            text=True,
        )
        if res.returncode == 0:
            return True, f"Registered Omarchy TUI shortcut '{APP_SHORTCUT_NAME}' -> {launcher}"
        return False, f"omarchy tui install failed: {res.stderr.strip() or res.stdout.strip()}"

    apps_dir = Path.home() / ".local/share/applications"
    apps_dir.mkdir(parents=True, exist_ok=True)
    desktop_file = apps_dir / "casualties-unknown-mod-menu.desktop"
    desktop_file.write_text(
        "[Desktop Entry]\n"
        f"Version={MOD_VERSION}\n"
        f"Name={APP_SHORTCUT_NAME}\n"
        "Comment=Casualties: Unknown Mod Menu CLI Installer & Runner\n"
        f"Exec={launcher}\n"
        "Terminal=true\n"
        "Type=Application\n"
        "Icon=utilities-terminal\n"
        "Categories=Game;Utility;\n"
    )
    return True, f"Created desktop shortcut: {desktop_file}"


def read_bepinex_log(tail_lines: int = 40) -> tuple[bool, str]:
    if not BEPINEX_LOG.is_file():
        return False, f"No BepInEx log found at {BEPINEX_LOG}"
    lines = BEPINEX_LOG.read_text(errors="ignore").splitlines()
    return True, "\n".join(lines[-tail_lines:])


def launch_game_vanilla() -> tuple[bool, str]:
    disable_injector()
    if is_game_running():
        return True, "Game is already running (restart to apply vanilla mode)."
    if not shutil.which("steam"):
        return False, "steam binary not found on PATH."
    subprocess.Popen(
        ["steam", "-applaunch", APP_ID],
        stdout=subprocess.DEVNULL,
        stderr=subprocess.DEVNULL,
        start_new_session=True,
    )
    return True, f"Launched Steam AppID {APP_ID} (Casualties: Unknown) in vanilla mode."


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
    proton_ok, proton_note = check_proton_mapping()

    w = 68
    print(f"{DARK_RED}┌{'─' * (w - 2)}┐{R}")
    title = f" CASUALTIES: UNKNOWN MOD MENU v{MOD_VERSION} // RUNNER "
    pad = (w - 2 - len(title))
    print(f"{DARK_RED}│{R}{BG_RED}{BOLD}{title}{' ' * max(0, pad)}{R}{DARK_RED}│{R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {GRAY}Session   :{R} {WHITE}{hypr}{R} {GRAY}(WAYLAND_DISPLAY={wayland}){R}")
    print(f"{DARK_RED}│{R} {GRAY}Game      :{R} {GREEN if GAME_DIR.is_dir() else RED}{'Found' if GAME_DIR.is_dir() else 'Missing'}{R} {GRAY}(AppID {APP_ID}){R}")
    print(f"{DARK_RED}│{R} {GRAY}Process   :{R} {GREEN + 'RUNNING' if running else GRAY + 'Not running'}{R}")
    print(f"{DARK_RED}│{R} {GRAY}BepInEx   :{R} {GREEN + 'Installed' if bep else YELLOW + 'Not installed'}{R}  {GRAY}Doorstop:{R} {GREEN + 'ARMED' if armed else RED + 'DISABLED'}{R}")
    print(f"{DARK_RED}│{R} {GRAY}Mod DLL   :{R} {GREEN + 'Installed' if dll_ok else YELLOW + 'Not installed'}{R}")
    print(f"{DARK_RED}│{R} {GRAY}Proton    :{R} {GREEN if proton_ok else RED}{proton_note}{R}")
    print(f"{DARK_RED}│{R} {GRAY}Steam Opt :{R} {GREEN + 'OK' if opt_ok else YELLOW + 'SET IN STEAM'}{R} {GRAY}({opt_note}){R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {RED}[1]{R} {BOLD}{WHITE}Install / update the menu{R}")
    print(f"{DARK_RED}│{R} {RED}[2]{R} {BOLD}{WHITE}Run the game and menu{R}")
    print(f"{DARK_RED}│{R} {RED}[3]{R} {BOLD}{WHITE}Run the game (vanilla){R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {GRAY}[K] Reset keybind  [V] Disable mod  [U] Uninstall  [L] Log{R}")
    print(f"{DARK_RED}│{R} {GRAY}[S] Reinstall shortcut  [C] Copy Steam opt  [Q] Quit{R}")
    print(f"{DARK_RED}├{'─' * (w - 2)}┤{R}")
    print(f"{DARK_RED}│{R} {GRAY}Steam Launch Option:{R} {WHITE}{LAUNCH_OPT}{R}")
    print(f"{DARK_RED}└{'─' * (w - 2)}┘{R}")
    if status_msg:
        print(f"\n{RED}>>{R} {WHITE}{status_msg}{R}")


def interactive_loop():
    status = "Ready. Pick [1] install/update, [2] run with menu, or [3] vanilla."
    while True:
        print_banner(status)
        try:
            choice = input(f"\n{RED}Select [1/2/3] > {R}").strip().lower()
        except (EOFError, KeyboardInterrupt):
            print()
            return

        if choice == "1":
            _, status = install_and_arm()
        elif choice == "2":
            _, status = launch_game_with_mod()
        elif choice == "3":
            _, status = launch_game_vanilla()
        elif choice == "k":
            _, status = reset_keybind()
        elif choice == "v":
            _, status = disable_injector()
        elif choice == "u":
            _, status = uninstall_all()
        elif choice == "s":
            _, status = register_shortcut()
        elif choice == "l":
            ok, log_text = read_bepinex_log(30)
            print("\n" + log_text + "\n")
            input(f"{GRAY}Press Enter to return...{R}")
            status = "Displayed BepInEx log." if ok else log_text
        elif choice == "c":
            if copy_to_wayland_clipboard(LAUNCH_OPT):
                status = f"Copied to Wayland clipboard: {LAUNCH_OPT}"
            else:
                status = f"wl-copy unavailable; set manually: {LAUNCH_OPT}"
        elif choice == "q":
            return
        else:
            status = f"Unknown option '{choice}'."


def format_status() -> str:
    dll_hash = "missing"
    if PLUGIN_DEST_DLL.is_file():
        dll_hash = hashlib.sha256(PLUGIN_DEST_DLL.read_bytes()).hexdigest()[:12]
    opt_ok, opt_note = check_steam_launch_options()
    proton_ok, proton_note = check_proton_mapping()
    return (
        f"mod_version={MOD_VERSION} "
        f"game_dir={GAME_DIR.is_dir()} "
        f"bepinex={is_bepinex_installed()} "
        f"armed={is_doorstop_enabled()} "
        f"dll={PLUGIN_DEST_DLL.is_file()} "
        f"dll_sha256={dll_hash} "
        f"proton_ok={proton_ok} ({proton_note}) "
        f"steam_opt={opt_ok} ({opt_note}) "
        f"running={is_game_running()}"
    )


def main():
    # Legacy flag compatibility
    if "--install" in sys.argv:
        ok, msg = install_and_arm()
        print(msg)
        sys.exit(0 if ok else 1)
    if "--disable" in sys.argv:
        ok, msg = disable_injector()
        print(msg)
        sys.exit(0 if ok else 1)
    if "--status" in sys.argv:
        print(format_status())
        sys.exit(0)

    parser = argparse.ArgumentParser(
        prog="cu-mod",
        description=f"Casualties: Unknown Mod Menu v{MOD_VERSION} — CLI Installer & Runner",
    )
    sub = parser.add_subparsers(dest="command")
    sub.add_parser("install", help="Install/update BepInEx and the mod DLL, and arm Doorstop")
    sub.add_parser("run", help="Ensure mod is installed/armed and launch Casualties: Unknown via Steam")
    p_van = sub.add_parser("vanilla", help="Disable Doorstop (and optionally launch vanilla with --launch)")
    p_van.add_argument("--launch", action="store_true", help="Also launch the game in vanilla mode")
    sub.add_parser("status", help="Show current installation, Doorstop, DLL hash, and process status")
    sub.add_parser("log", help="Print the tail of BepInEx/LogOutput.log")
    sub.add_parser("reset-keybind", help="Reset the first-run menu keybind prompt")
    sub.add_parser("shortcut", help="Create or refresh the desktop / Omarchy application shortcut")
    sub.add_parser("uninstall", help="Remove BepInEx and the mod menu from the game directory")

    args = parser.parse_args()
    if args.command is None:
        interactive_loop()
        return

    if args.command == "install":
        ok, msg = install_and_arm()
    elif args.command == "run":
        ok, msg = launch_game_with_mod()
    elif args.command == "vanilla":
        ok, msg = launch_game_vanilla() if args.launch else disable_injector()
    elif args.command == "status":
        print(format_status())
        sys.exit(0)
    elif args.command == "log":
        ok, msg = read_bepinex_log(60)
    elif args.command == "reset-keybind":
        ok, msg = reset_keybind()
    elif args.command == "shortcut":
        ok, msg = register_shortcut()
    elif args.command == "uninstall":
        ok, msg = uninstall_all()
    else:
        parser.print_help()
        sys.exit(1)

    print(msg)
    sys.exit(0 if ok else 1)


if __name__ == "__main__":
    main()
