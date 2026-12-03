#!/usr/bin/env bash
# Zkopíruje do každého úkolu soubory ze _shared/, které má uvedené v shared-files.txt.
set -euo pipefail
cd "$(dirname "$0")/.."

for task in U[0-9]*_*/; do
    list="${task}shared-files.txt"
    if [ ! -f "$list" ]; then
        echo "CHYBA: chybí $list" >&2
        exit 1
    fi

    while IFS= read -r file || [ -n "$file" ]; do
        [ -z "$file" ] && continue
        mkdir -p "$task$(dirname "$file")"
        cp "_shared/$file" "$task$file"
    done < "$list"

    echo "synchronizováno: $task"
done
