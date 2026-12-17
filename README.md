<p align="center"><img src="art/nebula.svg" alt="" width="90"></p>

<h1 align="center">ClaudeNebula</h1>
<p align="center"><strong>Windows tools for clipping a game, editing a file and seeing which app just touched it.</strong></p>
<p align="center">
  <a href="https://github.com/BagischandraK/ClaudeNebula/releases/latest/download/ClaudeNebula-Setup.exe"><strong>Download for Windows x64</strong></a>
  &nbsp; · &nbsp;
  <a href="https://github.com/BagischandraK/ClaudeNebula/releases/latest/download/ClaudeNebula-Offline.exe">Offline installer</a>
  &nbsp; · &nbsp;
  <a href="https://github.com/BagischandraK/ClaudeNebula/releases">Release notes</a>
</p>

![A crowned goose fires lasers across space and turns a planet into toast](art/goose.png)

## Pick a download

| Windows x64 | Size | What you get |
|---|---:|---|
| [ClaudeNebula Setup](https://github.com/BagischandraK/ClaudeNebula/releases/latest/download/ClaudeNebula-Setup.exe) | 741 KiB | A small installer that downloads and verifies about 205 MiB from GitHub |
| [ClaudeNebula Offline](https://github.com/BagischandraK/ClaudeNebula/releases/latest/download/ClaudeNebula-Offline.exe) | 206 MiB | A single EXE containing the app and its runtime |

Run either installer as your usual Windows user. It creates a desktop shortcut and installs under `%LOCALAPPDATA%\Programs\ClaudeNebula`. No separate Python or Git setup is required. You need Microsoft Edge WebView2 and .NET Framework 4.8. Optional background removal, vocal isolation and translation models download on first use, including with the offline installer.

**Before installing** · The installers do not have a Windows publisher certificate. Windows may show an unknown-publisher warning. Compare your download with the [SHA-256 checksums](https://github.com/BagischandraK/ClaudeNebula/releases/latest/download/SHA256SUMS.txt). The ZIP and signature files in Releases are used by Setup and the updater.

## Make the sidebar yours

Press **Ctrl + K** to find a tool. Drag the handle on a sidebar item or focus it and press **Alt + Up/Down** to reorder it. Right-click to move, favourite or hide a module. Favourites stay at the top. **Settings → Modules** lets you restore hidden tools or reset the order.

Hiding a module leaves its jobs and protection settings alone. To stop saving new clipboard items, turn off **Clipboard capture** in Settings or Clipboard. This also stops wallet address checks. The setting persists across restarts, and existing items follow your retention rules.

![ClaudeNebula with Screen OCR in Favourites and the file converter open](art/desktop.png)

## What’s inside

| Task | Tools |
|---|---|
| Capture a moment | Instant replay, screenshots, screen OCR, colour picker |
| Finish a clip | Video editor, file compression, conversion, audio extraction, export queue |
| Work with pictures | Background removal, image optimisation and upscaling |
| Manage the desktop | File preview, bulk rename, window manager, clipboard history, screen translation |
| Play and listen | Rocket League lookup, controller tester, volume mixer, Now playing |
| Keep track | Usage limits, study timer, file activity and network rules |

Online integrations depend on their respective services and sign-ins. ClaudeNebula is an independent utility project.

## File protector and network controls

Add a file, folder or decoy in **File protector → Locations**. The Relevant view groups activity and keeps routine observations in All activity. Attribution can be incomplete. A process holding a file open does not prove it changed the file.

### Try the protection controls in 1.1.0

Start with **Settings → Test protection → Run local self-test** inside File protector. The test uses disposable files and readers.

1. Choose **Create read decoy** in an unsynced local folder. Wait for **Ready** and leave the dedicated subfolder alone. On supported Windows systems the app uses Cloud Files locally to refuse requests for the placeholder’s contents. A scanner can trigger it and a reader may skip it entirely.
2. To pause eligible readers such as Python or PowerShell, enable **Pause apps on armed files and decoys** in Settings and **Let ClaudeNebula act on this file** on the individual location. In **Activity**, check the evidence and use **Resume app** to release a hold. Filtering routine activity grants no extra privileges.
3. For an idle local document, choose **Watch file → Temporarily lock this file → Lock file for 2 minutes**. Wait for **File locked**. This blocks new ordinary reads, writes and deletion by all apps, including your own. Save work first and avoid active browser data and synced folders. **Unlock file** ends the lock early.

Read decoys and temporary locks can work with standard access. Pausing on a real file requires usable administrator tracing or existing Windows audit records with sufficient permissions. A completed read may already have returned data. Folder observations alone cannot trigger a reader pause.

### Network controls

Network monitoring starts in **Monitor** mode. **Block list** and **Approved only** require administrator access. Approvals match executable paths and can be restricted to a remote IP, port and protocol. A replacement program at the same path can inherit that decision. Rules for new connections may leave existing traffic active. Emergency isolation can interrupt calls and remote sessions across the PC.

- **Ctrl + Alt + F10** toggles File protector while the app runs, provided the shortcut is available.
- **Off** stops observation and releases temporary restrictions. The rules remain saved.
- **Quit ClaudeNebula and stop protection** in the tray fully exits. Closing the window can leave the app running if background operation is enabled.

Network endpoints stay in memory for up to five minutes. Saved network rules and retained file activity use local Windows account encryption. Clipboard history can contain sensitive text. Review retention and background settings before using a shared PC. This is a supplementary tool. Keep your regular security software enabled.

## Updates and removal

Automatic updates are on by default. ClaudeNebula checks GitHub at launch and every six hours, verifies an Ed25519 signature, and provides a 60-second countdown before restarting. Save your work. Switch to notifications or manual checks in Settings. Updating requires a standard-user session. Major runtime changes may require a new installer.

Quit ClaudeNebula from the tray and run Setup again to maintain an installation. **Repair** keeps your settings and replaces missing or changed app files. **Reinstall** resets preferences and app data after confirmation, backing up the shared profile first. **Uninstall** removes the selected app but keeps your data. All versions share the profile in `%LOCALAPPDATA%\local.omni.desktop`.

[Component credits and notices](CREDITS.md) · [Report a problem](https://github.com/BagischandraK/ClaudeNebula/issues/new)

![An orange cat in a disco helmet cuts a birthday cake moon with eye lasers while shrimp orbit the wreckage](art/cat.png)

<p align="center"><em>The cat has no network permissions.</em></p>
