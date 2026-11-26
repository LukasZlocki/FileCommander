#!/bin/sh
set -eu

SCRIPT_DIR=$(cd "$(dirname "$0")" && pwd)
PUBLISH_DIR="$SCRIPT_DIR/../src/FileCommander.UI/bin/Release/net10.0/linux-x64/publish"
if [ -x "$SCRIPT_DIR/FileCommander.UI" ]; then
    PUBLISH_DIR="$SCRIPT_DIR"
fi
SHARE_DIR="$HOME/.local/share/file-commander"
BIN_DIR="$HOME/.local/bin"
APPS_DIR="$HOME/.local/share/applications"

if [ "${1:-}" = "--uninstall" ]; then
    rm -f "$BIN_DIR/file-commander" "$APPS_DIR/file-commander.desktop"
    rm -rf "$SHARE_DIR"
    echo "File Commander has been removed."
    exit 0
fi

if [ ! -x "$PUBLISH_DIR/FileCommander.UI" ]; then
    echo "Published binary not found. Build it first with:" >&2
    echo "  dotnet publish src/FileCommander.UI -r linux-x64 -c Release -p:PublishAot=true" >&2
    exit 1
fi

mkdir -p "$SHARE_DIR" "$BIN_DIR" "$APPS_DIR"
cp "$PUBLISH_DIR/FileCommander.UI" "$SHARE_DIR/FileCommander.UI"
chmod +x "$SHARE_DIR/FileCommander.UI"
cp "$SCRIPT_DIR/file-commander.sh" "$BIN_DIR/file-commander"
chmod +x "$BIN_DIR/file-commander"
sed "s|@HOME@|$HOME|g" "$SCRIPT_DIR/file-commander.desktop" > "$APPS_DIR/file-commander.desktop"
chmod +x "$APPS_DIR/file-commander.desktop"

echo "File Commander has been installed."
echo "Start it from the application menu, or run: file-commander"
