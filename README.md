# Tray Password

A small, portable Windows system tray application for generating random passwords.

## Features

- Starts in the system tray. Click the icon to open the compact password window.
- Password lengths from 4 to 128 characters.
- Select letters (A–Z, a–z), numbers (0–9), and your own list of symbols.
- Every password includes at least one character from each selected category.
- Optional capital first character (A–Z), included in the chosen total length.
- Copy to the clipboard or generate another password.
- Preferences persist between launches; optional password history is off by default.
- No application network calls, telemetry, update checker, scripting, or external packages.

## Build

Requires Windows with the .NET Framework 4.x and its C# compiler. No NuGet restore or additional SDK is needed.

From PowerShell in the repository directory:

```powershell
.\build.ps1
```

This creates `TrayPassword.exe` beside the source. The included `TrayPassword.ico` is embedded in the executable and used for the window and tray. To customize it, replace that file and rebuild. Exit a running copy before replacing its executable.

## Use

Run `TrayPassword.exe`. Find its icon in the system tray or the overflow menu. Left-click to open the window and generate a fresh password; right-click for **Open** and **Exit**. Closing, minimizing, or pressing Escape hides the window. Launching again opens the existing instance.

Changing any generation option clears the current password until you click **Generate new**. Opening the window still generates a fresh password.

## Optional password history

This feature is available on the `feature/password-history` branch; the original version remains on [main](https://github.com/lenehey/tray-password/tree/main).

Enable **Keep history** to retain the latest six generated passwords (the current password and five predecessors). Select a previous password from the drop-down to copy it without replacing the current display. Unchecking **Keep history** clears the retained list and deletes its registry value. History is encrypted using Windows DPAPI (current-user scope) and stored as a binary value under HKCU\Software\TrayPassword\Profiles, in a subkey derived from the settings path. It survives application restarts, but is not protected from malicious software running under your Windows account. Registry deletion is not guaranteed forensic erasure.

## Generation options and preferences

Symbols must be visible ASCII punctuation, such as `!@#$%`, without spaces, letters, or digits. Duplicate symbols count once. The Letters category guarantees a letter, rather than both uppercase and lowercase letters.

**First character A–Z** works even when Letters is unchecked: the first character is uppercase, and the remaining positions use the selected categories. All selected categories are still guaranteed.

Preferences are saved immediately when changed to:

```text
%LOCALAPPDATA%\TrayPassword\settings.xml
```

The app does not automatically start with Windows. To opt in, put a shortcut in your Windows Startup folder.

For a visible launch or isolated settings:

```powershell
.\TrayPassword.exe --show
.\TrayPassword.exe --show --settings "C:\path\settings.xml"
```

## Clipboard and randomness

Copied passwords are cleared after 30 seconds if the entire clipboard text still exactly matches the last password copied by the app. New copies restart the countdown. If another application temporarily holds the clipboard open, cleanup retries. Different text is preserved. The app requests exclusion from Windows clipboard history and cloud synchronization. Those requests cannot prevent other software from reading or retaining clipboard contents.

Randomness comes from .NET's Windows cryptographic provider. Provider failures stop generation. Rejection sampling avoids character-selection bias and produces a uniform distribution over passwords satisfying the selected rules.

The current display and drop-down are cleared or refreshed when the window is hidden; retained passwords remain available when history is enabled. Managed strings cannot be guaranteed to be wiped immediately from process memory. This project has not undergone an independent security audit.

## Tests

```powershell
.\build.ps1
.\run-tests.ps1
```

The test suite generates 16,800 passwords across every nonempty category combination, both capital-prefix settings, and lengths 4, 8, 20, and 128. It checks length, permitted characters, required categories, prefix behavior, validation errors, settings persistence, compatibility with older settings, and rejection of XML external entities.

This updated build passed 726,015 generator, settings, and history regression checks on Windows. Run `run-clipboard-tests.ps1` for a separate, approximately 31-second integration test of clipboard cleanup on an isolated Windows window station; it does not touch your normal clipboard. These tests do not automate the live app window or tray.

## Files

| File | Purpose |
|---|---|
| `TrayPassword.cs` | Complete application source |
| `TrayPassword.ico` | Application and system tray icon |
| `build.ps1` | Compile the Windows application |
| `Tests.cs` | Generator and preferences tests |
| `run-tests.ps1` | Compile and run the tests |
| `ClipboardTests.cs` | Isolated clipboard integration checks |
| `run-clipboard-tests.ps1` | Compile and run the clipboard checks |

Compiled executables and local settings are excluded from this source repository.
