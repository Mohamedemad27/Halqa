# For IT admins

Halqa is free for everyone, companies included. This page is for the people who roll it out on many Windows PCs.

## Turn off the AI features (Group Policy)

Halqa has three optional AI features. None is installed by default, and all of them run on the PC itself:

- **Whisper**: subtitles from speech.
- **The upscaler (Upscayl)**: enlarging pictures.
- **Translate**: translates through an AI server (Ollama, or an OpenAI-compatible server).

One policy turns all three off, and users can't turn them back on (#1592). It applies on **Windows only**; on macOS
and Linux nothing changes.

### What the policy does

With the policy on:

- **No downloads:** Whisper and the upscaler can't be downloaded: not in Halqa, not in Setup, not with
  `halqa engines install`.
- **No running:** a copy that is already installed doesn't run. Translate doesn't contact any AI server.
- **No presets:** the presets that need these features don't appear: not in the library, the palette, the donuts,
  the watch folder list or `halqa presets`. A shared preset that needs them can't be installed from the preset gallery.
- **No Settings → Engines:** the page is hidden, so users can't download, update or remove engines there. Deploy the
  other engines (LibreOffice, Pandoc, …) yourself if your users need them. Halqa's first-run window can still offer
  them.
- **Already installed engines stay on disk:** Whisper or the upscaler from before the policy doesn't run, but Halqa
  can't remove it any more either. Delete its folder under `%LocalAppData%\Halqa\engines` if you want it gone.

**Text recognition (Tesseract OCR) stays on.** It isn't one of the AI features, and scanned documents are a main reason
offices use Halqa.

Halqa reads the policy when it starts, so restart Halqa after a change.

### The registry value

| Key | Value | Type | Data |
| --- | --- | --- | --- |
| `HKLM\SOFTWARE\Policies\Halqa` | `DisableAiFeatures` | DWORD | `1` = AI off, `0` = AI allowed |
| `HKCU\SOFTWARE\Policies\Halqa` | `DisableAiFeatures` | DWORD | the same, for one user |

- **Machine wins:** when both are set, the machine value (HKLM) wins, even if it is `0`.
- **Not set:** nothing changes.
- **Who can change it:** only administrators can write under `SOFTWARE\Policies`, so users can't change it.

To set it on one PC without Group Policy, run this in PowerShell as administrator:

```powershell
New-Item -Path "HKLM:\SOFTWARE\Policies\Halqa" -Force | Out-Null
Set-ItemProperty -Path "HKLM:\SOFTWARE\Policies\Halqa" -Name DisableAiFeatures -Type DWord -Value 1
```

### With Group Policy

The template is in the repository: [`installer/windows/policy`](../installer/windows/policy).

1. **Copy the template.** Put `Halqa.admx` in `C:\Windows\PolicyDefinitions`, and `en-US\Halqa.adml` in
   `C:\Windows\PolicyDefinitions\en-US`. For a domain, use the Central Store instead:
   `\\<domain>\SYSVOL\<domain>\Policies\PolicyDefinitions`.
2. **Open the editor.** Open the Group Policy Management Editor (or `gpedit.msc` on one PC).
3. **Find the setting.** Go to **Computer Configuration → Administrative Templates → Halqa → Turn off Halqa's AI
   features**. The same setting is under **User Configuration**, for one group of users.
4. **Turn it on.** Choose **Enabled**, then OK.

The PCs get it at the next Group Policy refresh (or run `gpupdate /force`). Users then restart Halqa.

## Install the engines without internet

LibreOffice, Pandoc, FFmpeg and the other optional engines aren't in the installer; Halqa downloads them when a user
wants them. For PCs without internet, save them once and install them from a folder or a network share (#2371).

**1. On a PC with internet** and the same Halqa version, save every engine:

```powershell
$cli = "$env:ProgramFiles\Halqa\halqa-cli.exe"
(& $cli engines --json | ConvertFrom-Json).engines | Where-Object downloadable |
  ForEach-Object { & $cli engines download $_.id -o "D:\halqa-engines\$($_.id)" }
```

**2. On each PC without internet**, install what is in the folder:

```powershell
$cli = "$env:ProgramFiles\Halqa\halqa-cli.exe"
Get-ChildItem "D:\halqa-engines" -Directory |
  ForEach-Object { & $cli engines install $_.Name --from $_.FullName }
```

- **Run step 2 as the user**, for example in a logon script: engines go to that user's `%LocalAppData%\Halqa\engines`.
- **Only some engines:** delete the folders of the others before step 2.
- **Space:** all engines together are over 1 GB to download. LibreOffice alone takes about 1.3 GB once installed.
- **After a Halqa update**, save the engines again: a new version can use newer engines. Each file is checked against
  the SHA-256 that this version of Halqa expects, and nothing is installed when one doesn't match.
- **With the AI policy on**, Whisper and the upscaler are refused; the others install as usual.

## Support Halqa

If your organisation relies on Halqa, please consider
[sponsoring it on GitHub](https://github.com/sponsors/KnifeLemon). Sponsoring helps keep Halqa free for everyone.
