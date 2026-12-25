#!/bin/sh
set -eu

data_dir=${XDG_DATA_HOME:-"$HOME/.local/share"}
# A relative XDG_DATA_HOME is invalid (XDG spec); Halqa ignores it too (#2125).
case $data_dir in /*) ;; *) data_dir="$HOME/.local/share" ;; esac
install_dir="$data_dir/halqa/application"
desktop_file="$data_dir/applications/com.halqa.app.desktop"
gnome_extension_id="halqa-donut@halqa"
gnome_extension_dir="$data_dir/gnome-shell/extensions/$gnome_extension_id"
python3 - "$data_dir" "$install_dir" <<'PY'
import pathlib
import sys

root, target = map(pathlib.Path, sys.argv[1:])
expected = root.resolve() / 'halqa' / 'application'
if target.is_symlink() or target.resolve() != expected:
    raise SystemExit('Refusing to remove an installation outside its expected directory.')
if (target / '.halqa-package').read_text(encoding='utf-8').strip() != 'com.halqa.app':
    raise SystemExit('The directory is not an installation created by Halqa.')
PY
"$install_dir/Halqa" --uninstall-cleanup
if [ -f "$gnome_extension_dir/.halqa-package" ] && [ "$(cat "$gnome_extension_dir/.halqa-package")" = 'com.halqa.app' ]; then
    if command -v gnome-extensions >/dev/null 2>&1; then
        gnome-extensions disable "$gnome_extension_id" >/dev/null 2>&1 || true
    fi
    rm -rf -- "$gnome_extension_dir"
fi
if [ -L "$HOME/.local/bin/halqa" ] && [ "$(readlink "$HOME/.local/bin/halqa")" = "$install_dir/halqa-cli" ]; then
    rm -- "$HOME/.local/bin/halqa"
fi
if [ -f "$desktop_file" ] && grep -q '^X-Halqa-Managed=true$' "$desktop_file"; then
    rm -- "$desktop_file"
fi
rm -rf -- "$install_dir"
printf '%s\n' 'Halqa was removed. Your settings and conversion results were kept.'
