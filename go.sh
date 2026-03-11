#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

dotnet build src/RoSS/RoSS.csproj -c Debug

if [[ -x "src/RoSS/bin/Debug/net10.0/RoSS" ]]; then
  exec "src/RoSS/bin/Debug/net10.0/RoSS" "$@"
fi

if [[ -f "src/RoSS/bin/Debug/net10.0/RoSS.exe" ]]; then
  exec "src/RoSS/bin/Debug/net10.0/RoSS.exe" "$@"
fi

exec dotnet "src/RoSS/bin/Debug/net10.0/RoSS.dll" "$@"

