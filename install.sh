#!/usr/bin/env bash
set -euo pipefail

# ==============================================================================
# Casualties: Unknown Mod Menu — Linux / Steam Proton Installer
# Usage: curl -fsSL https://YOUR_DOMAIN/install.sh | bash
# ==============================================================================

# Change BASE_URL to your GitHub raw URL or your own domain hosting the repo files:
#   GitHub raw: https://raw.githubusercontent.com/xoxwxexnx/casualties-unknown-mod-menu/main
#   Self-hosted: https://yourdomain.com/casualties-unknown
BASE_URL="${BASE_URL:-https://raw.githubusercontent.com/xoxwxexnx/casualties-unknown-mod-menu/main}"

BEPINEX_URL="https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.2/BepInEx_win_x64_5.4.23.2.zip"
INSTALL_DIR="$HOME/.local/share/casualties-unknown-mod-menu"
LAUNCH_OPT='WINEDLLOVERRIDES="winhttp=n,b" %command%'

RED='\033[0;31m'
WHITE='\033[1;37m'
GRAY='\033[0;37m'
GREEN='\033[0;32m'
NC='\033[0m'

log()  { printf "${RED}[+]${NC} ${WHITE}%s${NC}\n" "$*"; }
warn() { printf "${RED}[!]${NC} %s\n" "$*"; }
die()  { printf "${RED}[ERROR]${NC} %s\n" "$*" >&2; exit 1; }

need_cmd() {
    command -v "$1" >/dev/null 2>&1 || die "Required command '$1' is not installed."
}

find_game_dir() {
    local candidates=(
        "$HOME/.local/share/Steam/steamapps/common/Casualties Unknown"
        "$HOME/.steam/steam/steamapps/common/Casualties Unknown"
        "$HOME/.var/app/com.valvesoftware.Steam/.local/share/Steam/steamapps/common/Casualties Unknown"
    )

    for root in \
        "$HOME/.local/share/Steam" \
        "$HOME/.steam/steam" \
        "$HOME/.var/app/com.valvesoftware.Steam/.local/share/Steam"; do
        local vdf="$root/steamapps/libraryfolders.vdf"
        if [ -f "$vdf" ]; then
            while IFS= read -r lib; do
                candidates+=("$lib/steamapps/common/Casualties Unknown")
            done < <(grep -oE '"path"[[:space:]]+"[^"]+"' "$vdf" | sed -E 's/"path"[[:space:]]+"([^"]+)"/\1/')
        fi
    done

    for dir in "${candidates[@]}"; do
        if [ -d "$dir" ] && [ -f "$dir/CasualtiesUnknown.exe" ]; then
            printf '%s\n' "$dir"
            return 0
        fi
    done
    return 1
}

main() {
    need_cmd curl
    need_cmd unzip
    need_cmd python3

    log "Installing Casualties: Unknown Mod Menu..."

    GAME_DIR="$(find_game_dir || true)"
    if [ -z "$GAME_DIR" ]; then
        die "Could not locate 'Casualties Unknown' in any Steam library. Install it in Steam first."
    fi
    log "Found game: $GAME_DIR"

    mkdir -p "$INSTALL_DIR/dist" "$INSTALL_DIR/vendor"

    log "Downloading mod menu DLL and injector from $BASE_URL ..."
    curl -fsSL "$BASE_URL/dist/CasualtiesUnknownModMenu.dll" -o "$INSTALL_DIR/dist/CasualtiesUnknownModMenu.dll"
    curl -fsSL "$BASE_URL/injector.py" -o "$INSTALL_DIR/injector.py"
    curl -fsSL "$BASE_URL/launch_injector.sh" -o "$INSTALL_DIR/launch_injector.sh"
    chmod +x "$INSTALL_DIR/injector.py" "$INSTALL_DIR/launch_injector.sh"

    if [ ! -f "$GAME_DIR/winhttp.dll" ] || [ ! -d "$GAME_DIR/BepInEx/core" ]; then
        log "Downloading and installing BepInEx 5.4.23.2 (win_x64)..."
        curl -fsSL "$BEPINEX_URL" -o "$INSTALL_DIR/vendor/BepInEx_win_x64_5.4.23.2.zip"
        unzip -qo "$INSTALL_DIR/vendor/BepInEx_win_x64_5.4.23.2.zip" -d "$GAME_DIR"
    else
        log "BepInEx already installed in game directory."
    fi

    mkdir -p "$GAME_DIR/BepInEx/plugins/CasualtiesUnknownModMenu"
    cp -f "$INSTALL_DIR/dist/CasualtiesUnknownModMenu.dll" \
          "$GAME_DIR/BepInEx/plugins/CasualtiesUnknownModMenu/CasualtiesUnknownModMenu.dll"

    log "Installed plugin DLL into $GAME_DIR/BepInEx/plugins/CasualtiesUnknownModMenu/"

    if command -v omarchy >/dev/null 2>&1; then
        log "Detected Omarchy — registering Quickshell / Hyprland floating shortcut..."
        omarchy tui install "Casualties Unknown Injector" "$INSTALL_DIR/launch_injector.sh" float utilities-terminal
    else
        log "Registering desktop application shortcut..."
        mkdir -p "$HOME/.local/share/applications"
        cat > "$HOME/.local/share/applications/casualties-unknown-injector.desktop" <<EOF
[Desktop Entry]
Version=1.0
Name=Casualties Unknown Injector
Comment=Casualties: Unknown Mod Menu Injector
Exec=$INSTALL_DIR/launch_injector.sh
Terminal=true
Type=Application
Icon=utilities-terminal
Categories=Game;Utility;
EOF
    fi

    if command -v wl-copy >/dev/null 2>&1; then
        printf '%s' "$LAUNCH_OPT" | wl-copy 2>/dev/null || true
    fi

    printf "\n${GREEN}Installation complete.${NC}\n"
    printf "${GRAY}Set this once in Steam -> Casualties: Unknown -> Properties -> Launch Options:${NC}\n"
    printf "  ${WHITE}%s${NC}\n\n" "$LAUNCH_OPT"
    printf "${GRAY}Then launch 'Casualties Unknown Injector' from your app launcher (or run %s/launch_injector.sh).${NC}\n" "$INSTALL_DIR"
}

main "$@"
