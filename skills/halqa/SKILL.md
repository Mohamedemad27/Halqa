---
name: halqa
description: Convert files offline with the Halqa command-line tool (images, documents, PDF, audio, video, ebooks). Use when the user asks to convert a file to another format, check whether Halqa can convert a format, or read Halqa's JSON result. Not for editing file contents.
---

# Halqa

Halqa converts files offline. The `halqa` command shares formats, presets and engines with the Halqa app.

The command is `halqa` on every OS. If the shell can't find it, Halqa may be installed but not on PATH. On Linux and macOS the installer links it as `$HOME/.local/bin/halqa`, so that folder has to be on PATH. On Windows, run `cli\halqa.cmd` (or `halqa-cli.exe`) from the Halqa folder by its full path.

## 1. Check that Halqa is installed

```sh
halqa version
```

It prints something like `halqa 2.2.0` and exits with 0. If the command doesn't exist and you can't find the install, tell the user to download Halqa from https://filee.sh and stop.

## 2. Check the conversion first

Ask Halqa what a format can become before you convert:

```sh
halqa formats md --json
```

Look at two lists in the result:

- `targets`: formats Halqa can make right now.
- `withEngines`: formats Halqa can make once the user gets an extra engine in the app.
- `needsEngines`: for each target in `withEngines`, the engines it needs, for example `{ "pptx": [ "pandoc" ] }`. If the user wants one of those targets, tell them which engine to get in Settings → Engines.

If the target is in neither list, Halqa can't do this conversion. Say so instead of trying.

## 3. Convert

Always pass `--json --quiet` and `-o <folder>`:

```sh
halqa convert <files or folders...> --to <format> -o <folder> --json --quiet
```

Why `--quiet`: without it `--json` also writes progress events to stderr, one object per line, which get in the way when a shell merges stderr into stdout. The JSON result on stdout stays the same.

Why `-o`: results land in one folder you chose instead of wherever the app's output settings put them (usually next to the originals), so you can find them.

Other useful flags: `--preset <preset>` instead of `--to` (see `halqa presets --json`), `-r` for sub folders, `--sort <name|name-desc|modified|modified-desc|created|created-desc>` for the order files merge in, `--skip` to leave existing outputs alone, `--overwrite` to replace them. By default Halqa adds a number rather than overwriting.

## 4. Read the result

Exit code 0 doesn't mean every file was converted. It means no file failed or was cancelled. Always read the JSON on stdout.

| Exit code | Meaning | What to do |
|---|---|---|
| 0 | No file failed or was cancelled | Check `converted` and each file's `state`. A `skipped` file was not converted. |
| 1 | Some files failed or were cancelled | Read `error` (and `needsEngines`, if any) on each file whose `state` is `failed` or `cancelled`. |
| 2 | Wrong arguments or a missing input | Fix the command. Read `error` and `errorKey` in the JSON on stdout. |
| 3 | Nothing to convert | Check the input paths. The JSON on stdout has `errorKey` `cli.no_files`. |

With exit code 2 or 3 the JSON is only `error` (the message, in English) and `errorKey`:

- `cli.usage`: the command itself is wrong (an unknown option, a missing value, a target that can't be written). Fix it from `error`.
- `cli.not_found`: an input doesn't exist. `paths` lists every missing one. Check them with the user.
- `cli.no_files`: the inputs hold no files to convert.
- `cli.unknown_format`, `cli.unknown_preset`, `cli.unknown_engine`: the name is wrong. Pick one from `halqa formats --json`, `halqa presets --json` or `halqa engines --json`.
- `cli.watch_failed`: `halqa watch` couldn't watch the folder. In `watch --json` every error is an `{"event":"error", …}` line with the same fields.

In the JSON:

- `converted`, `skipped`, `failed`: counts for the whole run. `failed` also counts cancelled files.
- `files[].state`: `done`, `skipped`, `failed` or `cancelled` for each source.
- `files[].outputs`: the paths that were written. Use these exactly. Don't guess output names.

A file is converted only when its `state` is `done` and `outputs` isn't empty.

## 5. When a file fails

- If the failed file has `needsEngines`, Halqa is missing an engine for this conversion. Tell the user which engine it names and ask them to open Halqa, go to Settings → Engines, and get it. Then run the same command again.
- If the file's `state` is `cancelled`, the run was stopped before it finished. Tell the user it wasn't converted.
- Otherwise pass the file's `error` text on to the user. Don't retry blindly.

## Examples

### Convert one file

```sh
halqa convert photo.png --to jpg -o converted --json --quiet
```

Output, trimmed to the fields that matter here:

```json
{ "converted": 1, "failed": 0,
  "files": [ { "source": ".../photo.png", "state": "done",
               "outputs": [ ".../converted/photo.jpg" ] } ] }
```

Exit code 0, `state` is `done`, and the new file is the path in `outputs`.

### A conversion that needs an engine

```sh
halqa convert notes.md --to pptx -o converted --json --quiet
```

Output, trimmed:

```json
{ "converted": 0, "failed": 1,
  "files": [ { "state": "failed", "outputs": [],
               "errorKey": "error.no_route", "needsEngines": [ "pandoc" ] } ] }
```

Exit code 1. Tell the user something like: "Halqa needs the pandoc engine for this. Open Halqa, go to Settings → Engines, get it, then I'll try again."
