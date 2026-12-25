<p align="center">
  <img src="src/Halqa.App/Assets/Icons/halqa.png" width="96" alt="">
</p>
<h1 align="center">Halqa</h1>
<p align="center">
  <b>Convert any file by dragging it.</b><br>
  No website, no upload, no account. Everything happens on your computer.
</p>
<p align="center">
  <a href="https://github.com/Mohamedemad27/Halqa/releases/latest/download/Halqa-win-x64.zip"><img src="docs/media/download-en.svg" alt="Download for Windows" height="56"></a><br>
  <sub>Free · 132 MB · Windows 10 and 11 (64-bit) · <a href="#install-it">how to install</a></sub>
</p>
<p align="center"><b>English</b> · <a href="README.ar.md">العربية</a></p>

<p align="center"><img src="docs/media/demo-en.gif" width="600" alt="Sunset.jpg is dragged with Ctrl held. A glass wheel of formats opens at the cursor, the file is dropped on PDF, and Sunset.pdf appears next to it."></p>

## How to use it

1. Open any folder. **Hold <kbd>Ctrl</kbd>** and start dragging a file.
2. A glass wheel opens at your cursor with the formats that suit that file. **Drop the file** on the one you want.
3. **The new file appears next to the original.** Your original stays as it was.

You can also drag several files at once, for example to put them all in one ZIP.

## What you can do with it

| You have | You can |
|---|---|
| **Pictures**: JPG, PNG, WEBP, HEIC, GIF, PSD, camera RAW | Change the format, make a PDF, crop, rotate, resize, compress, or make a plain background transparent |
| **PDF** | Turn it into Word, pictures or text; merge, split, compress or sign it |
| **Word, Excel, PowerPoint** | Turn them into PDF without having Office |
| **ZIP, RAR, 7Z** | Open them, or change one into another |
| **Video and music**: MP4, MOV, MKV, MP3, WAV | Change the format, make a GIF, or take the sound out of a video. Needs [one extra download](#video-and-music) |
| **And more** | E-books, fonts, subtitles, CAD drawings, 3D models: about 270 formats |

## The wheel has two sides

Press <kbd>Tab</kbd> while the wheel is open, or turn the mouse wheel, to flip it.

| Formats | Tools |
|:---:|:---:|
| <img src="docs/media/formats-en.png" width="380" alt="The front of the wheel: PNG, JPG, WEBP, GIF, PDF, Merge PDF and Trace"> | <img src="docs/media/tools-en.png" width="380" alt="The back of the wheel: Crop, Rotate, Cut out, Merge images, Compress image, Half size, Edit pictures and One ZIP"> |

**Crop** opens the picture so you can choose the part to keep:

<p align="center"><img src="docs/media/crop-en.png" width="640" alt="The crop window with a frame around a picture, and a Crop and Save button"></p>

Halqa's own window lists what you converted, so you can open the result or undo it. It is also where the settings are:

<p align="center"><img src="docs/media/home-en.png" width="720" alt="Halqa's window with a place to drop files and the list of recent conversions"></p>

## Install it

There is nothing to install. It is a folder you keep wherever you like.

1. **[Download Halqa](https://github.com/Mohamedemad27/Halqa/releases/latest/download/Halqa-win-x64.zip)**.
2. Right-click the downloaded file, choose **Extract All**, then open the **Halqa** folder inside.
3. Open **Halqa** (`Halqa.exe`, the one with the ring icon).
4. Windows may say *"Windows protected your PC"*. It says this about new programs without a paid certificate, and Halqa
   has none yet. Choose **More info**, then **Run anyway**.
5. The first window offers extra downloads. Choose **Later**, unless you want video and music.

Halqa then waits next to the clock. Try it: hold <kbd>Ctrl</kbd> and drag a picture.

### Video and music

These need FFmpeg, a free download of about 104 MB. In Halqa's window, open **Engines**, find **FFmpeg** and choose
**Install**. You do this once.

## Questions

<details><summary><b>Are my files uploaded anywhere?</b></summary><br>

No. They are converted on your computer, and it works without internet. Halqa goes online only for things you ask for: an
extra download, the preset gallery, a link you drag from the browser, or checking for a new version, which is off until
you turn it on.
</details>

<details><summary><b>The wheel doesn't open</b></summary><br>

- Look for the Halqa icon next to the clock. If it isn't there, open Halqa again.
- Press <kbd>Ctrl</kbd> **before** you start dragging, and keep it down until you drop.
- Drag from a folder or the desktop. In other programs, open Halqa's window and drop the file there.
</details>

<details><summary><b>A format in the wheel is faded</b></summary><br>

It needs an extra download. Point at it and it says which one, then get it in **Engines**.
</details>

<details><summary><b>How do I start it with Windows, or change the language?</b></summary><br>

Both are in Halqa's window, under **General**. It speaks 24 languages.
</details>

<details><summary><b>How do I remove it?</b></summary><br>

If you turned on starting with Windows or the right-click menu, turn them off first. Then right-click the icon next to the
clock, choose **Quit**, and delete the folder. Your settings are in `%APPDATA%\Halqa` and the extra downloads in
`%LOCALAPPDATA%\Halqa`: delete those too if you want nothing left.
</details>

<details><summary><b>Korean HWP documents don't convert</b></summary><br>

They need Microsoft's [Visual C++ Redistributable](https://aka.ms/vs/17/release/vc_redist.x64.exe), which many computers
already have.
</details>

Something else? [Tell us about it](https://github.com/Mohamedemad27/Halqa/issues/new).

## For developers

Halqa is C# with [Avalonia](https://avaloniaui.net). See [how to build it](docs/BUILDING.md), its
[architecture](docs/ARCHITECTURE.md) and what [changed](CHANGELOG.md).

## Credits

Halqa is built on **[Filee](https://github.com/KnifeLemon/Filee)** by Myeonggu Kim (KnifeLemon) and its contributors: the
wheel, the converters and most of the code are theirs. Halqa adds the Liquid Glass interface and its own changes. It is a
separate project, so please report its problems here and not to Filee.

Both are free under the [MIT license](LICENSE). The components inside keep their own licenses, listed in
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). *Halqa* (حلقة) is Arabic for "ring".
