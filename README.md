# Game Presence

A compact Windows library for trying Discord desktop's native game detection without installing the selected game. The app runs one visible local timer at a time. It doesn't launch a playable copy of a game.

[Download GamePresence.exe](https://github.com/Jaferraza/GamePresence/releases/latest/download/GamePresence.exe) · [Release notes](https://github.com/Jaferraza/GamePresence/releases)

![Game Presence library](preview.png)

## Getting started

1. Open Discord desktop and GamePresence.exe on Windows 10 or 11 with .NET Framework 4.8. No installer or admin rights are required. The executable is unsigned.
2. Search with **Ctrl+F**. Click a star to add a favorite. **Recent** keeps the last 20 distinct titles on this PC.
3. Select **Unlimited** or **Custom**. A custom session can last from 1 minute to 99 hours and 59 minutes.
4. The moon fills as a timed session progresses. Click **Start** and leave the small timer window visible while checking **Discord → User Settings → Registered Games → Current Game**.
5. Click the detection label to save **Recognized**, **No match**, or **Untested**. These are your local observations. The app cannot read Discord's activity state.
6. Stop from either window or the tray menu. Minimizing hides the windows and keeps the session running. Double-click the tray icon to restore. Closing the main window exits and stops the session.

## Compatibility

The catalog contains 320 games. 303 have a candidate Windows path. The other 17 are unavailable because no suitable standalone path was selected. Paths can change with game or Discord updates.

During a Windows desktop test, the user saw Terraria in Discord with the visible helper. A prior windowless attempt did not appear. The test also changed the folder layout, so it does not isolate the cause. Other games and visibility from another account remain unverified. Minimized sessions may behave differently.

Discord decides whether to recognize and share a game. Check [Discord's activity sharing guide](https://support.discord.com/hc/en-us/articles/7931156448919) for visibility and history. A session may appear to friends or in recent activity. The local timer controls the helper's lifetime. It cannot set or backdate Discord's clock.

## How it works

The app extracts its own small timer executable into a unique folder under `%LOCALAPPDATA%\GamePresence\Sessions` using the selected catalog path. It never replaces installed files. The timer exits on expiry or parent exit. Normal shutdown removes the session file and empty directories. A forced shutdown may leave a folder behind.

The library and settings work offline. Visible game icons load from Discord's public CDN when available, so the CDN may receive requests for the games you browse. Colored initials serve as a fallback. Preferences and manual detection results stay in `%LOCALAPPDATA%\GamePresence\preferences.xml`.

No account tokens, client modifications, Rich Presence fallback, Quest logic or reward automation are included. Use the app in accordance with [Discord's rules](https://discord.com/safety/platform-manipulation-policy-explainer). Do not use it to simulate participation for rewards.

## Build and test

On 64-bit Windows with .NET Framework 4.8, open PowerShell 7 (pwsh) in the source directory.

```powershell
.\build.ps1 -Test
$check = Start-Process .\outputs\GamePresence.exe -ArgumentList '--self-test' -Wait -PassThru
$check.ExitCode
```

The build uses the Framework C# compiler, WPF and Windows Forms. It creates a single `outputs\GamePresence.exe` with the catalog, interface and helper embedded. No NuGet packages are needed.

The first command checks catalog counts, search, favorites, history, saved preferences, unsupported entries, manual stop and automatic expiry. The second runs the interface with an isolated settings file and a neutral test filename, checks timer controls and tray restore, and saves a preview under `work\screen.png`. Exit code 0 means success. These tests do not validate Discord recognition. To verify a title, follow the steps above and record the result while the timer runs.

## Interface

Narrow the window to move search below the tabs and the detection controls below game names. Press **Ctrl+F** to search. The original pixel landscape is rendered locally and the moon tracks timed sessions without continuous animation.

[Jersey 10](https://fonts.google.com/specimen/Jersey+10) and [DM Sans](https://github.com/googlefonts/dm-fonts) are embedded under the SIL Open Font License. See the [Jersey 10 license](src/fonts/Jersey10-OFL.txt) and [DM Sans license](src/fonts/DMSans-OFL.txt).

## Sources

The catalog is a snapshot selected using [Steam Spy](https://steamspy.com/api.php), [Steam charts](https://store.steampowered.com/charts/mostplayed), additional popular titles and [Discord's public detectable applications list](https://discord.com/api/v9/applications/detectable). The TSV stores a title, optional path and optional icon reference. Game names and artwork belong to their respective owners.

[typedecker's DiscordQuestCompleter](https://github.com/typedecker/DiscordQuestCompleter) informed the session window and timer design. This is an independent C# implementation. No upstream code or game binaries are bundled.
