#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd -- "$script_dir/.." && pwd)"
app_id="com.example.Sudoku"
bundle="$repo_root/publish/$app_id.flatpak"

if ! command -v flatpak >/dev/null 2>&1; then
    printf 'Required command not found: flatpak\n' >&2
    exit 1
fi

if [[ ! -f "$bundle" ]]; then
    printf 'Flatpak bundle not found: %s\nRun flatpak/publish.sh first.\n' "$bundle" >&2
    exit 1
fi

flatpak install --user --bundle --or-update --assumeyes "$bundle"
