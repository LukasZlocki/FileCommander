# FileCommander

A Norton Commander-style, keyboard-driven, dual-panel file manager for the Linux terminal. Built with .NET 10 and Onion Architecture.

The screen is split into a left and a right panel. Each panel shows a folder's contents in multi-column, column-major order. Use the arrow keys to move between items and open folders. Both panels start in the current working directory.

![FileCommander dual-panel layout](docs/images/screenshot.png)

## Features

- Dual-panel layout with an active-panel cursor and a status line in each panel.
- Keyboard navigation: arrows, PageUp/PageDown, Home/End.
- Folders are listed first, then files, sorted by name. Hidden files are shown.
- `..` entry to move to the parent folder.
- Graceful handling of unreadable folders (permission and I/O errors are shown in the panel status).
- Terminal is restored on exit, including after unhandled errors.
- Native Linux x64 build (Native AOT).

## Requirements

- Linux (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A terminal with at least 40×6 characters. Smaller terminals show "Terminal too small".

## Keyboard shortcuts

| Key | Action |
|---|---|
| Arrow keys | Move the cursor |
| PageUp / PageDown | Move one page |
| Home / End | Jump to the first / last item |
| Enter | Open the selected folder (or `..` to go up) |
| Backspace | Go up to the parent folder |
| Tab | Switch the active panel |
| Escape | Quit |
| Ctrl+C | Quit |

## Getting started

Clone the repository and build the solution:

```bash
git clone https://github.com/<owner>/FileCommander.git
cd FileCommander
dotnet build FileCommander.slnx
```

Run the application from source:

```bash
dotnet run --project src/FileCommander.UI
```

## Running the tests

```bash
dotnet test FileCommander.slnx
```

## Installing

Publish a self-contained, Native AOT binary:

```bash
dotnet publish src/FileCommander.UI -r linux-x64 -c Release -p:PublishAot=true
```

Then install it for the current user:

```bash
packaging/install.sh
```

This copies the binary to `~/.local/share/file-commander`, installs a `file-commander` launcher in `~/.local/bin`, and adds a desktop entry to the application menu. Start it from the menu or by running `file-commander`.

To uninstall:

```bash
packaging/install.sh --uninstall
```

## Project structure

The solution follows Onion Architecture. Dependencies point inward toward the domain.

| Project | Responsibility |
|---|---|
| `src/FileCommander.Domain` | Core entities such as `FileSystemEntry`. No dependencies. |
| `src/FileCommander.Application` | Panel navigation model (`PanelState`, `PanelItem`) and the `IFileSystemService` abstraction. |
| `src/FileCommander.Infrastructure` | `LocalFileSystemService` implementation and dependency injection registration. |
| `src/FileCommander.UI` | Console app: terminal session, input mapping, rendering, and the main loop. Composition root in `Program.cs`. |
| `tests/FileCommander.Tests` | Unit tests for the application, infrastructure, and UI layers. |
| `packaging/` | Launcher script, desktop entry, and install script. |
| `docs/` | Design and implementation plan (`dual-panel-plan.md`). |

## Status and limitations

This is an early-stage project. The following are not implemented yet:

- File operations (copy, move, rename, delete, create folder, view, attributes).
- Launching executables or opening files with `xdg-open`.
- Configuration persistence.
- Correct width handling for wide characters (CJK, emoji).

See [docs/dual-panel-plan.md](docs/dual-panel-plan.md) for the detailed plan and open items.

## License

Specify a license for this project.
