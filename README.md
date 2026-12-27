# Game Presence

Choose a game from a searchable Windows library and start a local session without installing the game. Game Presence uses Discord’s native detection. It runs a timer and does not launch a playable game.

[Download GamePresence.exe](https://github.com/Jaferraza/GamePresence/releases/latest/download/GamePresence.exe) · [Release notes](https://github.com/Jaferraza/GamePresence/releases)

![Game Presence library](preview.png)

## Getting started

1. Open Discord desktop and GamePresence.exe on Windows 10 or 11 with .NET Framework 4.8. No installer or admin rights are required. The executable is unsigned.
2. Search with **Ctrl+F**. Click a star to add a favorite. **Recent** keeps the last 20 distinct titles on this PC.
3. Select **Unlimited** or **Custom**. A custom session can last from 1 minute to 99 hours and 59 minutes.
4. The moon fills as a timed session progresses. Click **Start** and leave the small timer window visible while checking **Discord → User Settings → Registered Games → Current Game**.
5. Open the **•••** menu beside Start to save **Recognized** or **No match**. Choose **Clear result** to remove a saved label. These are your local observations. The app cannot read Discord's activity state.
6. Stop from either window or the tray menu. Minimizing hides the windows and keeps the session running. Double-click the tray icon to restore. Closing the main window exits and stops the session.

## Compatibility

The library includes 320 titles. You can start sessions for 303 of them. The other 17 are marked **Unavailable** because they lack a suitable Windows executable path.

Detection varies by title and Discord version. Keep the timer window visible if Discord stops recognizing a minimized session.

Discord decides whether to recognize and share a game. Check [Discord's activity sharing guide](https://support.discord.com/hc/en-us/articles/7931156448919) for visibility and history. A session may appear to friends or in recent activity. The local timer controls the helper's lifetime. It cannot set or backdate Discord's clock.

## How it works

The app extracts its own small timer executable into a unique folder under `%LOCALAPPDATA%\GamePresence\Sessions` using the selected catalog path. It never replaces installed files. The timer exits on expiry or parent exit. Normal shutdown removes the session file and empty directories. A forced shutdown may leave a folder behind.

The library and settings work offline. Visible game icons load from Discord's public CDN when available, so the CDN may receive requests for the games you browse. Colored initials serve as a fallback. Preferences and manual detection results stay in `%LOCALAPPDATA%\GamePresence\preferences.xml`.

No account tokens, client modifications, Rich Presence fallback, Quest logic or reward automation are included. Use the app in accordance with [Discord's rules](https://discord.com/safety/platform-manipulation-policy-explainer). Do not use it to simulate participation for rewards.

## Build from source

On 64-bit Windows with .NET Framework 4.8, open PowerShell 7 (pwsh) in the source directory.

```powershell
.\build.ps1
```

The build uses the Framework C# compiler, WPF and Windows Forms. It creates a single `outputs\GamePresence.exe` with the catalog, interface and helper embedded. No NuGet packages are needed.

## Interface

<p>
  <img src="screenshots/favorites.png" width="48%" alt="Favorites with a custom session length of one hour and 30 minutes">
  <img src="screenshots/session.png" width="48%" alt="Hollow Knight session with the elapsed timer and Stop button">
</p>

Saved results appear below game names. Narrow the window to move search below the tabs. Press **Ctrl+F** to search. The original pixel landscape is rendered locally and the moon tracks timed sessions without continuous animation.

## License

Game Presence is source-available under the [MIT + NO CLAUDE License (MITNC-1.0)](LICENSE). Section 2 excludes Anthropic and related parties. Keep the full license with redistributions.

[Jersey 10](https://fonts.google.com/specimen/Jersey+10) and [DM Sans](https://github.com/googlefonts/dm-fonts) are embedded under the SIL Open Font License. See the [Jersey 10 license](src/fonts/Jersey10-OFL.txt) and [DM Sans license](src/fonts/DMSans-OFL.txt).

## Sources

The catalog is a snapshot selected using [Steam Spy](https://steamspy.com/api.php), [Steam charts](https://store.steampowered.com/charts/mostplayed), additional popular titles and [Discord's public detectable applications list](https://discord.com/api/v9/applications/detectable). The TSV stores a title, optional path and optional icon reference. Game names and artwork belong to their respective owners.

[typedecker's DiscordQuestCompleter](https://github.com/typedecker/DiscordQuestCompleter) informed the session window and timer design. This is an independent C# implementation. No upstream code or game binaries are bundled.
