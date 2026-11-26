#!/bin/sh
APP="$HOME/.local/share/file-commander/FileCommander.UI"
"$APP"
code=$?
if [ "$code" -ne 0 ]; then
    echo "File Commander exited with code $code. Press Enter to close."
    read -r _
fi
