<img width="512" height="512" alt="SWIFIG_Logo" src="https://github.com/user-attachments/assets/1cd334a8-06bb-48a6-8868-f6485b4a410a" />

# SWIFIG

**Your music. Your rules. Your colors.**

SWIFIG is a free, local audio player for Windows. It doesn't stream, doesn't upload, and doesn't ask for an account. You point it at folders full of music, it reads the tags inside your files, and then it builds your library. Everything stays on your computer.

SWIFIG is a beginner project. It's a little rough around the edges, and it's growing one feature at a time.

---

## Features

### Library
- Add whole folders or single files, either with the buttons or by dragging them into the window.
- Albums and artists come from the tags inside your files, so the library matches how your music is actually organized.
- Covers come from the files themselves. Click any cover to open it in a 3D view and pick your own picture.
- Search, and sort by artist, title, date added, number of tracks, or your own custom order.
- Switch between grid and list, and choose how many albums fit in a row (from 1 to 10).
- Drag albums and folders to arrange them however you like. The order is saved.

### Folders
- Group albums into folders the way you like: by mood, by artist, by year, or just because.
- A folder's cover is a mosaic of the first nine albums inside it. Or set your own picture.
- Rename a folder by clicking its name. Deleting a folder sends its albums back to the library. Your files never move.

### Album page
- Play the whole album or jump straight to any track.
- Rename albums, artists and individual tracks. Your names stay even if the file tags say something else.
- Each album takes its colour from the cover automatically, and you can change it.
- The side panel with cover, colour and track count is hidden by default. Show it with the button in the top bar.

### Player
- Play, pause, next, previous, jump 10 seconds back, and repeat the album.
- Space plays or pauses, and the arrow keys skip 5 seconds.
- Pick the progress bar style: bars, a wave that moves with the song, or a straight line.
- Pick the playhead marker: a line, a dot, a square, a triangle, a diamond, or none.
- Click or drag anywhere on the progress bar to seek.
- Volume with a mute button. The slider can always be visible, or appear only when you hover over the icon, horizontal or vertical.
- Rearrange the bottom bar to suit you: **Settings → Bottom bar → Change layout**. Drag the blocks where you want them, press **Apply**, or **Reset to default** to start over.

### "Now playing" page
- Click the cover or the title in the bottom bar to open a full-screen page.
- The background can be the album's colours or a blurred version of the cover.
- A darkening at the bottom is optional. It's off by default.
- Text adjusts to light and dark backgrounds, so it stays readable.

### Look and feel
- Three themes: dark, light and pure black.
- Pick an accent colour from the palette or type your own hex code.
- Choose what shows at the top-left: the logo and name, just the logo, just the name, or nothing.
- Square or rounded corners, for everything at once.
- Full-screen mode with F11 or the button in the top bar.
- Fonts: the system font, Days One, Russo One and Fira Sans. The last three support Cyrillic.

### Languages
- English, Russian, Spanish and French. Switch in Settings, and the choice is remembered.

---

## Good to know

- SWIFIG runs on Windows 10 and 11 (64-bit). It uses Microsoft WebView2 for the interface, which is already installed on most computers.
- Supported formats: MP3, FLAC, WAV, OGG, OPUS, M4A and AAC. Some formats depend on what Windows can decode.
- Your library, folders and settings are stored in `%APPDATA%\SWIFIG`. Delete that folder to start fresh.
- The app is not digitally signed, so Windows SmartScreen may warn you the first time. Click **More info**, then **Run anyway**.

---

## Download

Go to the **Releases** page and download the latest version:

- **SWIFIG-x.x.x.x.exe** — the full version with .NET built in. It works on any Windows 10 or 11 (64-bit) computer and needs nothing else installed.
- **SWIFIG-x.x.x.x-lite.exe** — a small version without .NET. It needs the **.NET 10 Desktop Runtime** installed.

If you're not sure which one to pick, use the full version.

---

## Coming up (maybe)

Things on the list, in no particular order:
- More fonts and a proper font picker
- Playlists
- Better handling of very large libraries
- Lyrics
- Anything else that sounds fun to build

---

## About

SWIFIG is a beginner project made by **SWIPR (SWIPER4IK)**.

Main site: [swipr.framer.media](https://swipr.framer.media/)

---

## Feedback and bugs

Found something strange? Open an issue on GitHub and describe what happened. Screenshots help a lot.

## License

Free to use. See the `LICENSE` file for details.
