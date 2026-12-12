<img width="512" height="512" alt="SWIFIG_Logo" src="https://github.com/user-attachments/assets/1cd334a8-06bb-48a6-8868-f6485b4a410a" />

# SWIFIG

**Your music. Your rules. Your colors.**

SWIFIG is a free, local audio player for Windows. It doesn't stream, doesn't upload, and doesn't ask for an account. You point it at folders full of music, it reads the tags inside your files, and then it builds your library. Everything stays on your computer.

SWIFIG is a beginner project, and it keeps growing one feature at a time.

## At a glance

| Feature | Available |
|---|:---:|
| Five languages (English, Russian, Spanish, German, French, Italian) | ✅ |
| Several themes (dark, light, pure black) | ✅ |
| "Now playing" page with its own editor | ✅ |
| Mini player in a separate window, always on top | ✅ |
| Queue and "Play next" | ✅ |
| Settings ID and saved builds | ✅ |
| Album, mixtape, single, EP, compilation, OST and playlist labels | ✅ |
| Folders, 3D covers and a custom layout for the bottom bar | ✅ |
| Full-screen mode, on by default | ✅ |

---

## Features

### Library
- Add whole folders or single files, either with the buttons or by dragging them into the window.
- Albums and artists come from the tags inside your files, so the library matches how your music is actually organized.
- Covers come from the files themselves. Click any cover to open it in a 3D view and pick your own picture.
- Search, and sort by artist, title, date added, number of tracks, or your own custom order.
- Switch between grid and list, and choose how many albums fit in a row (from 1 to 10).
- Drag albums and folders to arrange them however you like. The order is saved.
- Right-click an album to open it, add it to a folder, add it to the queue, or remove it from the library.

### Folders
- Group albums into folders the way you like: by mood, by artist, by year, or just because.
- A folder's cover is a mosaic of the first nine albums inside it. Or set your own picture.
- Rename a folder by clicking its name. Deleting a folder sends its albums back to the library. Your files never move.

### Album page
- Play the whole album or jump straight to any track.
- Rename albums, artists and individual tracks. Your names stay even if the file tags say something else.
- Each album takes its colour from the cover automatically, and you can change it.
- Choose the release type (album, mixtape, single, EP, compilation, OST or playlist). The library counter changes to "releases" when it contains anything other than plain albums.
- In the Manage tab, drag track rows to change the order, and use the actions menu on each track to move it to another album or remove it from the library. Your files on disk are never touched.

### Player
- Play, pause, next, previous, jump 10 seconds back, and repeat the album.
- Space plays or pauses, and the arrow keys skip 5 seconds.
- Pick the progress bar style: bars, a wave that moves with the song, or a straight line. The straight line gets thicker when you hover over it.
- Pick the playhead marker: a line, a dot, a square, a triangle, a diamond, or none.
- Click or drag anywhere on the progress bar to seek.
- Volume with a mute button. The slider can always be visible, or appear only when you hover over the icon, horizontal or vertical.
- Rearrange the bottom bar to suit you: **Settings → Bottom bar → Change layout**. Drag the blocks where you want them, press **Apply**, or **Reset to default** to start over.
- Queue: a button in the bottom bar opens the list of upcoming tracks. Add a track or an album with **Add to queue** or **Play next**. The queue starts by itself when nothing is playing.

### "Now playing" page
- Click the cover or the title in the bottom bar to open a full-screen page.
- Edit the page: drag the title, cover, progress bar, controls and volume into the top, middle or bottom area, show or hide any of them, and save the layout.
- The background can be the album's colours or a blurred version of the cover.
- A darkening at the bottom is optional. It's off by default.
- Text adjusts to light and dark backgrounds, so it stays readable.

### Mini player
- Press the button in the top-right corner of the "Now playing" page to open a small window that stays on top of other programs.
- Drag it by any empty area, and resize it from the edges or corners. Its position and size are remembered.
- Without the mouse over it, you see the cover, the title and the two buttons in the corner. Hover over it to show the progress bar and the controls.

### Settings, ID and builds
- Settings ID: a short code at the top of the settings page (up to 50 characters). It changes with every change you make. Copy it to keep a look, and paste it later or on another computer to get the same settings back.
- Builds: save up to nine settings as named builds. They appear in the sidebar. Click to apply, right-click to delete.
- Choose how many columns the settings page uses: one, two or three.
- Open the program in full screen on start, or in a window. Full screen is on by default.

### Look and feel
- Three themes: dark, light and pure black. The title bar follows the theme on Windows 11.
- Pick an accent colour from the palette or type your own hex code.
- Choose what shows at the top-left: the logo and name, just the logo, just the name, or nothing.
- Square or rounded corners, for everything at once.
- Fonts: the system font, Days One, Russo One, Fira Sans and Play. The last three support Cyrillic.

### Languages
- English, Russian, Spanish, German, French and Italian. Choose "System" to follow your Windows language. Switch in Settings, and the choice is remembered.

---

## Good to know

- SWIFIG runs on Windows 10 and 11 (64-bit). It uses Microsoft WebView2 for the interface, which is already installed on most computers.
- Supported formats: MP3, FLAC, WAV, OGG, OPUS, M4A and AAC. Some formats depend on what Windows can decode.
- Your library, folders and settings are stored in `%APPDATA%\SWIFIG`. Delete that folder to start fresh.
- The app is not digitally signed, so Windows SmartScreen may warn you the first time. Click **More info**, then **Run anyway**.

---

## Download

Go to the **Releases** page and download the latest version:

- **SWIFIG-x.x.x.x.exe**: the full version with .NET built in. It works on any Windows 10 or 11 (64-bit) computer and needs nothing else installed.
- **SWIFIG-x.x.x.x-lite.exe**: a small version without .NET. It needs the **.NET 10 Desktop Runtime** installed.

If you're not sure which one to pick, use the full version.

---

## Source code

The source code is available under the MIT license. The repository includes a `build.ps1` script that builds both versions.

---

## About

SWIFIG is a beginner project made by **SWIPR (SWIPER4IK)**.

Main site: [swipr.framer.media](https://swipr.framer.media/)

---

## Feedback and bugs

Found something strange? Open an issue on GitHub and describe what happened. Screenshots help a lot.

## License

Free to use. See the `LICENSE` file for details.
