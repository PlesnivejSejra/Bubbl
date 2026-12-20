# Bubbl

**English** · [Čeština](README.cs.md)

<p align="center"><img src="Bubbl.png" width="96" alt="Bubbl application icon"></p>

**Contextual notes for Windows. Open an app, finish a task, let the bubble disappear.**

Bubbl is a lightweight note manager for individual Windows applications and games. Instead of conventional sticky notes, it displays an interactive tree of circular bubbles over the active application. Everything is stored locally, with no account or cloud service required.

## Download and run

Visit [GitHub Releases](https://github.com/PlesnivejSejra/Bubbl/releases) for ready-to-run Windows packages. When a release ZIP containing the application is available, extract the entire archive and run `Bubbl.exe`. Keep `Ukazka.json` next to the executable to use the demo.

**Requirements:** Windows 10 or 11 and .NET Framework 4.7.2 or 4.8.

**Language:** Version 0.8 supports Czech and English. By default, Bubbl uses Czech on Czech Windows and English elsewhere. Choose **Jazyk / Language** in the dashboard to override the language, then quit Bubbl from the system tray and launch it again. Existing notes and application names are not translated. Version 0.7.1 remains Czech-only.

**Startup (0.8.1):** Enable **Start minimized to system tray** in the dashboard to keep the main window hidden on the next launch, including Windows sign-in if automatic startup is enabled. The two options are independent. Double-click the tray icon to open the dashboard. Notes and the global shortcut remain active.

## Project status

**0.8.1** adds optional startup minimized to the system tray. Its Windows build, localization and startup preference tests passed. Interactive startup behavior remains to be verified. The last version explicitly confirmed working by the project owner is **0.8**, which adds Czech and English localization. The project owner has confirmed it works on Windows, and the automated Windows build and localization checks passed. The Git history was reconstructed from preserved development snapshots rather than original commits. See the [changelog](CHANGELOG.md) and [import history](docs/HISTORIE.md) (in Czech).

## Features

- Notes associated with individual executables, automatic detection of open applications and their icons.
- A small bubble beside the active window's title-bar controls; expand the entire tree or isolate individual branches.
- Create child bubbles by dragging their parent's edge and type directly into the new bubble.
- Move and reparent branches, resize individual bubbles, save notes locally in JSON, and work across multiple monitors.
- Colour-coded task states, animations, branch progress indicators, and a global keyboard shortcut.
- A dark, frameless dashboard with search and note management without launching the associated app.
- Overlay hidden when switching to an unrelated application or entering a detected fullscreen mode.

## Controls

| Gesture | Action |
|---|---|
| Click the title-bar icon or root | Expand or collapse the note tree |
| Click a note | Isolate its branch or return to the full tree |
| Drag the centre of a bubble | Move the branch |
| Drag the edge of a bubble | Create a child note |
| Enter / Escape | Save / cancel a new note |
| Ctrl + mouse wheel | Resize an individual bubble |
| Shift + drag onto another bubble | Change the parent |
| Middle mouse button | Toggle completed / open |
| Right mouse button | Context menu |
| Ctrl + Alt + B | Create a note for the active application |
| Double-click the title-bar icon | Quickly create a note |

## Build from source

Bubbl uses C#, WPF and Win32 APIs. No external libraries are required. Building requires an available .NET Framework C# compiler.

1. Quit any running instance of Bubbl using its system tray menu.
2. Run `Sestavit.cmd` from the repository root, followed by `Spustit.cmd`. The latter can build the executable on first launch if it is missing.
3. In the dashboard, double-click an open application to add its profile, or select its executable manually.
4. Activate the application window and click the small title-bar bubble.

If compilation fails, check `sestaveni.log`. If you change the installation folder, disable and re-enable automatic startup. The original detailed Czech instructions are in [README.txt](README.txt).

## Data and privacy

Notes are stored in `%LOCALAPPDATA%\Bubbl\profiles.json`. Back up this directory before upgrading. Version 0.7 creates a `profiles.json.pre-v07` backup. Do not use an older version with newer data without restoring the appropriate backup. Keep personal notes and local logs out of the repository. The language and minimized-start preferences are stored separately in `%LOCALAPPDATA%\Bubbl\language.txt` and `%LOCALAPPDATA%\Bubbl\start-minimized.txt`.

## Repository structure

- `Bubbl.cs` — WPF overlay, application manager, Win32 integration, storage and dashboard.
- `Theme.xaml` — visual theme.
- `Localization.cs`, `lang/cs.json`, `lang/en.json` — localization and embedded translation dictionaries.
- `Bubbl.ico`, `Bubbl.png` — application icon.
- `Sestavit.cmd`, `Spustit.cmd` — build and launch scripts.
- `Ukazka.json` — example note tree.
- `prototypes/Bubbl.html` — last HTML prototype; earlier versions are available under the `prototype-v*` tags.
- `docs/` — project history and manual test scenarios.
- `AGENTS.md` — development guidelines.

## Design philosophy

Click, type, get back to work. No permanent controls on bubbles, mandatory cloud services, image or link bubbles, snoozing, or complicated task management. New features should never slow down everyday note-taking.

## Known limitations

Fullscreen detection is heuristic. Mixed-DPI monitors, unusual window title bars and click-through behaviour around connecting lines require practical testing. Automated Windows builds do not replace interactive testing of the overlay.

## License

Bubbl is released under the [MIT License](LICENSE).
