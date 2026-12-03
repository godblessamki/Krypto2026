#!/usr/bin/env bash
# Ověří, že kopie sdílených souborů v úkolech jsou bajt po bajtu stejné jako ve _shared/.
set -euo pipefail
cd "$(dirname "$0")/.."
errors=0

for task in U[0-9]*_*/; do
    list="${task}shared-files.txt"
    if [ ! -f "$list" ]; then
        echo "CHYBÍ: $list"
        errors=1
        continue
    fi

    # uvedené soubory musí existovat a shodovat se
    while IFS= read -r file || [ -n "$file" ]; do
        [ -z "$file" ] && continue
        if ! cmp -s "_shared/$file" "$task$file"; then
            echo "LIŠÍ SE nebo CHYBÍ: $task$file"
            errors=1
        fi
    done < "$list"

    # ve sdílených složkách nesmí být nic navíc
    for folder in Shared Styles Assets; do
        [ -d "$task$folder" ] || continue
        while IFS= read -r path; do
            file="${path#"$task"}"
            if ! grep -qxF "$file" "$list"; then
                echo "NAVÍC: $path"
                errors=1
            fi
        done < <(find "$task$folder" -type f ! -name .DS_Store)
    done
done

if [ "$errors" -ne 0 ]; then
    exit 1
fi
echo "Sdílené soubory jsou ve všech úkolech identické."
