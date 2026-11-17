#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd -- "$script_dir/.." && pwd)"
app_id="com.example.Sudoku"
publish_dir="$repo_root/publish"
manifest="$script_dir/$app_id.yml"
repo_dir="$publish_dir/flatpak-repo"
build_dir="$publish_dir/flatpak-build"
bundle="$publish_dir/$app_id.flatpak"

for command in dotnet flatpak-builder flatpak; do
    if ! command -v "$command" >/dev/null 2>&1; then
        printf 'Required command not found: %s\n' "$command" >&2
        exit 1
    fi
done

dotnet publish "$repo_root/Sudoku/Sudoku.csproj" \
    --configuration Release \
    --runtime linux-x64 \
    --self-contained true \
    --output "$publish_dir/linux-x64"

flatpak-builder \
    --force-clean \
    --default-branch=stable \
    --repo="$repo_dir" \
    "$build_dir" \
    "$manifest"

flatpak build-bundle "$repo_dir" "$bundle" "$app_id" stable

printf 'Flatpak bundle created: %s\n' "$bundle"
