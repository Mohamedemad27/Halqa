#!/bin/sh
set -eu

install_dir="$HOME/Applications/Halqa.app"
if [ -L "$install_dir" ] || [ ! -d "$install_dir" ]; then
    printf '%s\n' "No ordinary Halqa app bundle was found at $install_dir."
    exit 1
fi
resolved_parent=$(CDPATH= cd -- "$HOME/Applications" && pwd -P)
resolved_app=$(CDPATH= cd -- "$install_dir" && pwd -P)
if [ "$resolved_app" != "$resolved_parent/Halqa.app" ]; then
    printf '%s\n' 'Refusing to remove an app outside the expected Applications directory.'
    exit 1
fi
bundle_id=$(/usr/libexec/PlistBuddy -c 'Print :CFBundleIdentifier' "$install_dir/Contents/Info.plist")
if [ "$bundle_id" != 'com.halqa.app' ]; then
    printf '%s\n' 'The bundle is not Halqa.'
    exit 1
fi
"$install_dir/Contents/MacOS/Halqa" --uninstall-cleanup
if [ -L "$HOME/.local/bin/halqa" ] && [ "$(readlink "$HOME/.local/bin/halqa")" = "$install_dir/Contents/MacOS/halqa-cli" ]; then
    rm -- "$HOME/.local/bin/halqa"
fi
rm -rf -- "$install_dir"
printf '%s\n' 'Halqa was removed. Your settings and conversion results were kept.'
