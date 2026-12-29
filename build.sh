#!/usr/bin/env bash
# Builds the single-file Windows launcher: dist/AJTrainGame.exe
# Needs the .NET SDK (8.x is what this was built with) and zip.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")" && pwd)"
DIST="$ROOT/dist"
rm -rf "$DIST"
mkdir -p "$DIST/app"

dotnet publish "$ROOT/src/AJTrainGameApp/AJTrainGameApp.csproj" -c Release -o "$DIST/app"

rm -f "$ROOT/src/AJTrainGameLauncher/payload.zip"
( cd "$DIST/app" && zip -qr "$ROOT/src/AJTrainGameLauncher/payload.zip" . )

dotnet publish "$ROOT/src/AJTrainGameLauncher/AJTrainGameLauncher.csproj" -c Release -o "$DIST"
echo "Built: $DIST/AJTrainGame.exe"
