# ActiveWindow Mute Toggle

A Windows system tray application that provides global hotkeys for audio control of the active window's application.

## Features

### 1. Mute Toggle (Ctrl+Alt+M)
- Instantly mute/unmute the currently active window's application
- No more fumbling through the Windows volume mixer
- Works with any application that has an audio session

### 2. Priority Mode (Ctrl+Alt+P)
- Designate the active window as the "priority application"
- When the priority app plays audio, all other applications are automatically ducked to 15% volume
- When the priority app stops playing audio, all other apps are restored to their original volume levels
- Perfect for:
  - Voice calls (Discord, Teams, Zoom) - automatically duck music/games
  - Watching videos while gaming - auto-duck game audio when video plays
  - Streaming - ensure your voice is always heard over other apps

## Project Structure

The project is organized into modular components:

- **ActiveWindowMuteToggle.cs** - Main entry point
- **Settings.cs** - Configuration constants (hotkeys, volume levels, etc.)
- **WindowHelper.cs** - Win32 API calls for window management
- **AudioSessionHelper.cs** - NAudio wrapper for audio session management
- **MuteFeature.cs** - Mute toggle functionality
- **PriorityModeFeature.cs** - Priority mode with automatic volume ducking
- **HotkeyForm.cs** - Global hotkey registration and handling
- **TrayApplicationContext.cs** - System tray icon and application lifecycle

## Configuration

You can modify settings in `Settings.cs`:
- **Hotkey combinations**: Change the modifier keys and virtual keys
- **Ducked volume level**: Default is 15% (0.15f)
- **Audio monitoring interval**: Default is 200ms
- **Notification duration**: Default is 800ms

## Building

```powershell
# Build the project
dotnet build --configuration Release

# Publish as single-file executable
dotnet publish --configuration Release --runtime win-x64 --self-contained false -p:PublishSingleFile=true
```

The executable will be in: `bin\Release\net8.0-windows\win-x64\publish\ActiveWindowMuteToggle.exe`

## Requirements

- .NET 8.0 Runtime (Windows)
- NAudio 2.2.1 (automatically installed via NuGet)

## Usage

1. Run `ActiveWindowMuteToggle.exe`
2. The app runs in the system tray
3. Use the hotkeys:
   - **Ctrl+Alt+M**: Toggle mute for the active window's app
   - **Ctrl+Alt+P**: Toggle priority mode for the active window's app

Right-click the tray icon to view hotkeys or exit the application.

## How Priority Mode Works

1. Press Ctrl+Alt+P while focused on your priority app (e.g., Discord)
2. The app monitors audio output every 200ms
3. When priority app plays audio (peak volume > 0.001):
   - All other apps are ducked to 15% volume
   - Original volumes are saved
4. When priority app stops playing audio:
   - All apps are restored to original volumes
5. Press Ctrl+Alt+P again to disable priority mode

## License

This project is provided as-is for personal use.
