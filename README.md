<img width="512" height="512" alt="SWIFIG_Logo" src="https://github.com/user-attachments/assets/1cd334a8-06bb-48a6-8868-f6485b4a410a" />


# SWIFIG

**Your music. Your rules. Your colors.**

SWIFIG is a small, free, local audio player for Windows. It doesn't stream, doesn't upload, and doesn't ask for an account. You point it at a folder full of music, it finds everything, and then gets out of your way. It's a beginner project, so it's a bit rough around the edges, but it already does quite a lot.

> Version 0.0.0.2. Yes, that's the real version number. Every feature here is a step toward something bigger.

---

## What it does

### Library
- Add whole folders or single files. Drag them into the window or use the buttons.
- Albums and artists are built from the tags inside your files, so the library looks the way your music is actually organized.
- Covers come from the files themselves. Don't like one? Click the cover and pick your own.
- Search, sort by artist or title, switch between grid and list, and choose how many albums fit in a row (from 1 to 10).
- Your library is saved between launches. Nothing to re-import every time you open the app.

### Album page
- Play the whole album or jump straight to any track.
- Rename albums, artists and individual tracks. Your names stay even if the file tags say something else.
- The colour of each album is picked from the cover automatically, and you can change it.
- The right-hand panel with cover, colour and track count is hidden by default. Open it with the button in the top bar whenever you need it.

### Player
- Play, pause, next, previous, jump 10 seconds back, and repeat the album.
- Space to play or pause, arrow keys to skip 5 seconds.
- The progress bar can look the way you like: bars, a wavy line that moves with the song, or a plain straight line.
- The playhead marker can be a line, a dot, a square, a triangle, a diamond, or hidden.
- Click or drag anywhere on the progress bar to seek.
- Volume control with a mute button. The slider can always be visible, or appear only when you hover over the icon, either horizontal or vertical.

### Look and feel
- Three themes: dark, light and pure black.
- Pick an accent colour from the palette or type your own hex code.
- Choose what shows at the top-left: the logo and the name, just the logo, just the name, or nothing.
- Two fonts to choose from: the system font, or Days One.
- Full screen mode with F11 or the button in the top bar.

### Languages
- English and Russian. Switch in Settings, and the choice is remembered.

---

## Good to know

- SWIFIG runs on Windows 10 and 11 (64-bit). It uses Microsoft WebView2 for the interface, which is already installed on most computers.
- Supported formats: MP3, FLAC, WAV, OGG, OPUS, M4A and AAC. Some formats might not play on every system, depending on what Windows can decode.
- Your library and settings are stored in `%APPDATA%\SWIFIG`. Delete that folder to start fresh.
- The app is not digitally signed, so Windows SmartScreen may show a warning the first time. Click **More info**, then **Run anyway**.

---

## Coming soon (maybe)

Things that are on the list, in no particular order:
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

Found something weird? Open an issue here on GitHub and describe what happened. Screenshots help a lot.

## License

Free to use. See the `LICENSE` file for details.
