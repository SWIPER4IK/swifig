<img width="512" height="512" alt="SWIFIG_Logo" src="https://github.com/user-attachments/assets/1cd334a8-06bb-48a6-8868-f6485b4a410a" />

# SWIFIG

**Your music. Your rules. Your colors.**

SWIFIG is a free, local audio player for Windows. It doesn't stream, doesn't upload your music and doesn't ask for an account. Point it at folders full of music, and it reads the tags inside your files and builds your library. Everything stays on your computer; the only thing SWIFIG asks the internet is whether a new version is out on GitHub.

SWIFIG is a beginner project, and it keeps growing one feature at a time.

## At a glance

| Feature | Available |
|---|:---:|
| Ten languages | ✅ |
| Dark, light and pure black themes | ✅ |
| Playlists and folders | ✅ |
| 5-band equalizer | ✅ |
| Lyrics from file tags | ✅ |
| Customizable keyboard shortcuts | ✅ |
| "Now playing" page with its own editor | ✅ |
| Mini player that stays on top | ✅ |
| Queue and "Play next" | ✅ |
| Settings ID and saved builds | ✅ |
| Update check | ✅ |

## Features

### Library
- Add whole folders or single files, with the buttons or by dragging them into the window.
- Albums and artists come from the tags inside your files.
- Click any cover to open it in a 3D view and pick your own picture.
- Search, and sort by artist, title, date added, number of tracks or your own order.
- Grid or list view, with 1 to 10 releases per row.
- Drag releases, folders and playlists to arrange them. The order is saved.

### Playlists
- Create a playlist from the **+** button.
- Add tracks with **Move to…** in a track's actions menu. By default the track leaves its old release; untick the box to keep it in both.
- The cover is a mosaic of up to nine covers, or your own picture.
- Rename a playlist by clicking its name.

### Folders
- Group albums by mood, artist, year or just because.
- The cover is a mosaic of the albums inside, or your own picture.
- Deleting a folder sends its albums back to the library. Your files never move.

### Album page
- Play the whole album or jump to any track.
- Rename albums, artists and tracks without changing your files.
- Each album takes its colour from the cover, and you can change it.
- Choose the release type: album, mixtape, single, EP, compilation, OST or playlist.
- In the Manage tab, reorder tracks, move them elsewhere or remove them from the library.

### Player
- Play, pause, next, previous, jump back and repeat.
- Three progress bar styles (bars, wave, straight line) and several playhead markers.
- A 5-band equalizer with presets.
- Lyrics, if they are saved in the file's tags.
- A queue with **Add to queue** and **Play next**.
- Rearrange the bottom bar the way you like.

### "Now playing" and mini player
- A full-screen page with album colours or a blurred cover in the background.
- Move, show or hide the cover, title, progress bar, controls and volume.
- Optional smooth transition between tracks, with three speeds.
- A small resizable mini player that stays on top of other programs.

### Settings
- Keyboard shortcuts: up to four keys for each action.
- Settings ID: a short code that stores your setup. Paste it later or on another computer.
- Builds: save up to nine setups and switch between them from the sidebar.
- One button restores the default settings.

### Look and feel
- Accent colour from the palette or your own hex code.
- Square or rounded corners.
- Fonts: system, Days One, Russo One, Fira Sans, Play, PT Sans and Philosopher.

### Languages
English, Russian, Spanish, German, French, Italian, Belarusian, Ukrainian, Arabic and Vietnamese, or **System** to follow Windows. The last four are only partly translated.

## Download

Go to the **Releases** page and download the latest version:

- **SWIFIG-x.x.x.x.exe**: the full version with .NET built in. Nothing else to install.
- **SWIFIG-x.x.x.x-lite.exe**: a small version that needs the **.NET 10 Desktop Runtime**.

If you're not sure, use the full version.

## Good to know

- Windows 10 and 11, 64-bit. The interface uses Microsoft WebView2, which most computers already have.
- Formats: MP3, FLAC, WAV, OGG, OPUS, M4A and AAC. Some depend on what Windows can decode.
- Your library and settings are stored in `%APPDATA%\SWIFIG`. Delete that folder to start fresh.
- The app is not digitally signed, so SmartScreen may warn you. Click **More info**, then **Run anyway**.

## Source code

The source is available under the MIT license. `build.ps1` builds both versions.

## About

Made by **SWIPR (SWIPER4IK)**. Main site: [swipr.framer.media](https://swipr.framer.media/)

## Feedback and bugs

Found something strange? Open an issue and describe what happened. Screenshots help a lot.

## License

MIT. See the `LICENSE` file.

## Code signing policy

Releases are not code-signed yet. An application to SignPath Foundation is planned.

- Author, reviewer and approver: [SWIPER4IK](https://github.com/SWIPER4IK)
- Builds are made from this repository with GitHub Actions.
- Privacy: SWIFIG does not collect or send personal data. It only contacts GitHub to check for updates.
