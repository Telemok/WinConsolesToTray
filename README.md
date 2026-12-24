# WinConsolesToTray

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

Free for home and commercial use.

Run many console apps (`.bat`, `.cmd`, `.ps1`, `.exe`) **without** a taskbar button for each one.
Each app gets **its own tray icon** with live status:

| Icon part | Meaning |
|---|---|
| **Text** (pixel font) | Your label, e.g. `WEB` / `8080` (2 lines × 4 characters fit in 16×16 px) |
| **Background** | CPU load of the app and all its child processes: dark = idle, green → amber → red = busy |
| **Bottom bar** | 🟩 running · 🟨 paused · 🟦 cyan = **waiting for input** (frame blinks) · ⬜ grey = completed · 🟥 red = failed · 🟧 restart pending |

Apps that were never started have no icon. Apps you stopped have no icon unless you turn on **Show tray icons of stopped apps** in the manager. Completed and failed apps keep their icon so you can see what happened.

Left-click an icon to open its console window. Right-click it for the menu: Pause/Resume, Stop, Restart, Ctrl+C, custom buttons, links found in the output, shell (cmd/PowerShell/pwsh), settings, and more.

## Features

- One tray icon per console app; no console windows, no taskbar buttons
- **Label text on the icon**, set in the app settings or in the script itself
- **Pause / resume** the whole process tree (suspends the processes)
- **Status**: starting, running, paused, waiting for input, completed (exit 0), failed (exit ≠ 0)
- **Detects when the app asks for input** (prompt without a newline and no output for 0.7 s), with a notification
- **CPU load and RAM** of the app tree, shown as the icon background (CPU), in the tooltip, in the console window's status bar and in the manager; web pages too: each opened web tab shows its page process and the shared Edge engine, and the manager has **Web CPU** / **Web RAM** columns
- **Custom buttons and text boxes** (open a URL, copy text, run a command, send text to the app)
- **Links found in the output** (`http://`, `https://`, `ws://`, `wss://`; `0.0.0.0` is turned into `localhost`) get Open/Copy actions automatically (`ws://` links are copied, since Windows cannot open them)
- **Full console colors**: ANSI colors (16, 256 and true color, bold, inverse) in captured mode, and the real console colors in hidden-window mode
- **Start all / Stop all** in the manager run only after you **hold the button for 1.5 seconds**. A clock shadow fills the button; let go early and it winds back. When it completes, a filled circle quickly shrinks to the center
- The manager's **X** button: a short click hides the window to the tray; **holding it for 1.5 seconds exits WinConsolesToTray** (and stops all apps), with the same clock animation over the X
- A console window's **X** button: a short click hides the window (the app keeps running); **holding it for 1.5 seconds stops the app** and closes the window
- **cmd / Windows PowerShell / PowerShell 7 / direct exe**, switchable per app (Shell menu)
- **History**: input history per app (Up = older, Down = newer, like cmd; Esc clears the line), output log files, and the apps that were running are started again next time
- **Start with Windows** (registry, or a Task Scheduler task with admin rights when running as administrator, so there is no UAC prompt at logon)
- **Restart on crash** with back-off
- **Built-in scripts**: no `.bat` file needed. Leave *Command* empty and write the script in the **Script** tab of the app settings (cmd by default, or PowerShell when you choose it as the shell). Directives like `rem WinConsolesToTray label "WEB\n8080"` work there too
- Interactive shells: leave *Command* and *Script* empty to get a cmd or PowerShell you can type into
- **Fixed-folder consoles**: run tools from a folder that is not in PATH, e.g. `C:\Users\you\AppData\Local\Android\Sdk\platform-tools` for `adb`, `C:\Program Files\PuTTY\` or a Python folder. Check **Fixed-folder console** in the settings (or drop the folder on the manager list), name it e.g. `ADB`, and type `adb devices` in its console. The folder is also put first in PATH for that console only. **Up/Down** in the input box go through the last 255 unique commands, like in cmd. After `cd`, `pushd` or `D:` the console shows a yellow warning: commands typed in another folder are not remembered and history is off until you click **Back to folder**
- Job objects: when WinConsolesToTray exits (even if it crashes), all its apps and their children are stopped, so no orphans are left behind
- Manager window with tabs: **Apps**, **Settings**, **License**, **About**. Setting **Open this window when WinConsolesToTray starts** (on by default; off = start in the tray only)
- **Web tabs** in the console window: every link found in the output becomes a tab next to the always-present **Console** tab. A link tab uses no memory until you open it; then choose **Copy link**, **Open here**, **Open in a new tab** (when it is already open) or **Open in system browser** (buttons on the tab, or right-click its header). Pages use the Microsoft Edge WebView2 engine that comes with Windows, keep running while the window is hidden in the tray, and close with the tab's **×**: the page closes and frees its memory, the tab stays (grey tabs have no ×; right-click → Remove link removes one). Cookies and cache: `%LocalAppData%\WinConsolesToTray\WebView2`
- **Explorer right-click menu** (tab **Explorer menu**): "Add to WinConsolesToTray" for `.bat`, `.cmd`, `.ps1` files and "Open in WinConsolesToTray (folder console)" for folders and for the empty space inside an open folder, in the normal or only in the Shift+right-click menu. Changed directly in the registry for your user (HKEY_CURRENT_USER, no administrator rights), or as 3 `.reg` files written to `%TEMP%\Telemok\WinConsolesToTray` (deleted when the app exits)
- Only one copy runs at a time; starting it again (or using the Explorer menu) brings up the running copy
- Single instance; drag & drop `.bat`/`.ps1`/`.exe` files onto the manager list
- **Add from a copied prompt line**: copy `C:\projects\site>npx serve` (or `PS C:\projects\site> npm run dev`) from a console window, then press **Add…** (or Ctrl+V in the manager list). The folder and command are filled in automatically; the **From clipboard** button in the settings dialog does the same at any time
- **Clone** an app (Ctrl+D) to run a copy with small changes

## Build

Requirements: Windows 10/11, Visual Studio 2022 or 2026 with the **.NET desktop development** workload (.NET 8 SDK or newer).

1. Open `WinConsolesToTray.sln`.
2. Build and run (F5). The forms (`Forms\*.cs`) open in the WinForms designer.

Or from the command line:

```bat
dotnet build -c Release
```

### Release build (one small exe)

Visual Studio: right-click the project → **Publish…** → **FolderProfile** → **Publish**. Or:

```bat
dotnet publish src\WinConsolesToTray -p:PublishProfile=FolderProfile
```

The result is a single `src\WinConsolesToTray\bin\Release\net8.0-windows\publish\WinConsolesToTray.exe` of a few hundred KB. It needs the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows offers the download if it is missing).

The project targets `net8.0-windows`. If you have the .NET 10 SDK, you can change `<TargetFramework>` to `net10.0-windows` in `src\WinConsolesToTray\WinConsolesToTray.csproj`.

## Script directives

Put special comment lines into your script. They are read every time the app starts (and when you open its settings):

```bat
@echo off
rem WinConsolesToTray label "WEB:\n8080"
rem WinConsolesToTray button "Open site" open "http://localhost:8080"
rem WinConsolesToTray button "Copy URL" copy "http://localhost:8080"
rem WinConsolesToTray textbox "URL" "http://localhost:8080"
node server.js
```

In PowerShell scripts use `# WinConsolesToTray ...`; `::`, `//` and `;` comments also work.
The same lines (without the `rem WinConsolesToTray` prefix) can go into the **Extra directives** box of an app's settings, so you can configure an `.exe` or a command line too.

| Directive | Example | Meaning |
|---|---|---|
| `label` | `label "WEB\n8080"` | Tray icon text. `\n` = new line (in the settings box, `\|` works too) |
| `name` | `name "Web server"` | Display name (if the app has no name in settings) |
| `button` | `button "Open" open "http://localhost:8080"` | Button in the console window and in the tray menu. Actions: `open` (URL, file or folder), `copy` (to the clipboard), `run` (runs a cmd command), `send` (types a line into the app) |
| `open` | `open "http://localhost:8080" "Site"` | Short form of `button … open` |
| `copy` | `copy "http://localhost:8080" "Copy URL"` | Short form of `button … copy` |
| `textbox` | `textbox "Token" "abc123"` | Read-only text box with a Copy button |
| `shell` | `shell ps` | `cmd`, `ps`/`powershell`, `pwsh`, `direct` |
| `mode` | `mode hidden` | `captured` or `hidden` (see below) |
| `encoding` | `encoding 866` | Output encoding in captured mode: `utf-8` (default), `oem`, `ansi`, or a code page number |
| `prompt` | `prompt "Password:\s*$"` | Your own regex for "waiting for input" |
| `restart` | `restart on-crash` | Restart automatically when the exit code is not 0 |

## Colors

- **Captured mode** shows ANSI escape colors (16 and 256 colors; true color too). Many tools turn colors off when their output is redirected. If you want their colors, turn on **Ask apps for colored output** in the manager: WinConsolesToTray then sets `FORCE_COLOR=1`, `CLICOLOR_FORCE=1`, `PY_COLORS=1` and `DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION=1` for apps started afterwards. It is **off by default**, because a few apps behave differently with these variables. Old-style programs that color text with the console API (not ANSI) show colors only in hidden-window mode.
- **Hidden-window mode** reads the colors straight from the console screen.

## Run modes

- **Captured** (default): stdin/stdout/stderr go through WinConsolesToTray. You get the full colored log (errors in red), log files, link detection and reliable prompt detection. cmd scripts are run with `chcp 65001` so Unicode works.
- **Hidden console window**: a real console window that is hidden. Use it for programs that read keys directly instead of lines: `timeout`, `choice`, `Console.ReadKey`, `getch`, full-screen menus. The console view shows a snapshot of the hidden screen. What you type is sent as key presses, and **Show real window** brings the window back.
- **Auto**: captured, but a `.bat` that uses `timeout` or `choice` gets the hidden window.

On Windows 11, if hidden windows still show up in Windows Terminal, set *Settings → System → For developers → Terminal* to **Windows Console Host**.

## Tips

- Windows 11 hides new tray icons in the overflow (^) area. Drag them to the taskbar, or turn them on in *Settings → Personalization → Taskbar → Other system tray icons*.
- If your apps need admin rights, use **Restart as administrator** in the manager icon menu. If you then turn on **Start with Windows**, it is registered as an elevated scheduled task, so there is no UAC prompt at logon.
- Settings are in `%AppData%\WinConsolesToTray\settings.json` (input history in `history\`, output logs in `logs\`). For portable mode, put a `settings.json` (it can contain just `{}`) next to the exe.
- Exiting WinConsolesToTray stops all its apps. Closing a console window only hides it.
- Every start begins with an empty console, so an old error is not mistaken for a new one. The log file keeps all runs. Turn on **Keep output of earlier runs** in the manager to keep them in the console too.
- Some tools write to a pipe in big blocks (buffering). Python is started with `PYTHONUNBUFFERED=1`. For other tools, use their own "unbuffered" option or the hidden-window mode.

## Privacy

No spying, no hidden logging (only the console output logs in the settings folder, on your PC), no internet access by the app itself (web tabs load only the pages you open, with the Edge WebView2 engine), no telemetry, no update checks, no ads. Nothing keeps running after you exit: exiting stops the app and every app it started.

## License and support

WinConsolesToTray is released under the [MIT License](LICENSE). You can use it for free at home and at work, including commercially.

If it saves you time, you can support development; see the **Sponsor** button on the GitHub page.

## Examples

The `examples` folder has scripts to try (they are copied next to the exe on build):
`web-8080.bat` (label, buttons, links), `ask-input.bat` (waiting-for-input), `cpu-busy.ps1` (CPU color), `menu-timeout.bat` (hidden-window mode), `fails.bat` (failed state), `colors.bat` (ANSI colors, ws:// link).

## Project layout

```
src/WinConsolesToTray/
  Program.cs                  entry point, single instance
  TrayApplicationContext.cs   tray icons, menus, timer
  Core/ConsoleRunner.cs       starts one app, output/input, state, CPU, pause
  Core/CommandBuilder.cs      cmd / PowerShell / pwsh / direct command lines
  Core/Directives.cs          "rem WinConsolesToTray ..." parser
  Core/ProcessControl.cs      job objects, process tree, hidden console access
  Core/StartupManager.cs      start with Windows, restart as admin, single instance
  Core/Storage.cs             settings.json, input history
  Core/AnsiParser.cs          ANSI colors, console palette
  Rendering/                  tray icon drawing, 3x5 pixel font (Latin + Cyrillic)
  Forms/                      MainForm (manager), ConsoleForm, AppEditForm (designer files),
                              HoldToolStripButton (hold-to-activate toolbar button)
```
