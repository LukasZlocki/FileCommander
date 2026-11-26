# Dual-panel file commander: implementation plan

Status key: ✅ done · 🟡 partial · ⬜ not started

## Goal

A Norton Commander–style, keyboard-driven console file manager for Linux:

- The screen is split into a left and a right panel.
- Each panel shows a folder's contents in multi-column, column-major order.
- Arrow keys move between items and folders.
- Colours are dark grey, not blue.

## Decisions (agreed)

| Topic | Decision |
|---|---|
| Listing layout | Multi-column, column-major (as in the screenshot) |
| Hidden files | Shown |
| Start directory | Current working directory (both panels) |
| Quit key | Escape (Ctrl+C also quits) |
| Target | .NET 10 console app, Linux only, Onion Architecture |

## Phases

### Phase 1: Application navigation model ✅

`PanelState` owns the panel's location, items, cursor and viewport.

- ✅ `LoadAsync(path, selectName?)`: sorts directories first, then by name (ordinal). Pins `..` first when a parent exists.
- ✅ Load failures (`UnauthorizedAccessException`, `IOException`) set `StatusMessage` and keep the previous state.
- ✅ `MoveUp/Down/Left/Right`, `PageUp/PageDown`, `MoveToFirst/Last`, all clamped.
- ✅ Column-major indexing: `row = index % rows`, `column = index / rows`.
- ✅ `EnterSelectedAsync`: `..` goes up, directories open, files are a no-op.
- ✅ `GoUpAsync`: reloads the parent and selects the folder we came from.
- ✅ `EnsureCursorVisible` keeps the cursor column inside the viewport.

Files: [PanelState.cs](../src/FileCommander.Application/Panels/PanelState.cs), [PanelItem.cs](../src/FileCommander.Application/Panels/PanelItem.cs)

### Phase 2: Infrastructure ✅

- ✅ Reuses the existing `IFileSystemService` / `LocalFileSystemService`. No new port was needed.
- ⬜ Verify that a symlink to a directory is reported as a directory. Add a test. Fix only if it isn't.

### Phase 3: Terminal shell ✅ (with one deviation)

- ✅ `TerminalSession`: alternate screen, hidden cursor, `TreatControlCAsInput`.
- ✅ Terminal restored on `Dispose` and on `AppDomain.UnhandledException`.
- ↪ **Deviation:** resize is detected by polling `Console.WindowWidth/Height` every 40 ms, not by SIGWINCH. Simpler, and works on .NET without signal plumbing.

File: [TerminalSession.cs](../src/FileCommander.UI/Terminal/TerminalSession.cs)

### Phase 4: Layout and colours ✅

- ✅ `ScreenLayout`: left and right panels split the width (left = `width / 2`), with a 1-row footer.
- ✅ Minimum usable size 40×6. Smaller terminals show "Terminal too small".
- ✅ `PanelRenderer`: box border, path in the top border (tail kept with `…`), items in columns, status in the bottom border.
- ✅ `Palette`: DarkGray background, Gray text, White folders, Black-on-Gray active cursor, `>` marker for the inactive cursor.
- ✅ `ScreenBuffer`: cell buffer with ANSI flush, one write per frame.
- 🟡 The DarkGray shade depends on the user's terminal theme.
- 🟡 Wide characters (CJK, emoji) count as one cell. Not handled.

Files: [ScreenLayout.cs](../src/FileCommander.UI/Rendering/ScreenLayout.cs), [PanelRenderer.cs](../src/FileCommander.UI/Rendering/PanelRenderer.cs), [ScreenBuffer.cs](../src/FileCommander.UI/Rendering/ScreenBuffer.cs), [Palette.cs](../src/FileCommander.UI/Rendering/Palette.cs)

### Phase 5: Input and loop ✅

- ✅ `KeyMapper`: arrows, PgUp/PgDn, Home/End, Enter→Open, Backspace→GoUp, Tab→SwitchPanel, Escape→Quit, Ctrl+C→Quit.
- ✅ `FileCommanderApp` loop: polls `Console.KeyAvailable`, re-renders on size change, dispatches to the active panel.
- 🟡 Footer hint is truncated at 80 columns (ends with `Esc…`). Shorten it.

Files: [KeyMapper.cs](../src/FileCommander.UI/Input/KeyMapper.cs), [KeyCommand.cs](../src/FileCommander.UI/Input/KeyCommand.cs), [FileCommanderApp.cs](../src/FileCommander.UI/App/FileCommanderApp.cs)

### Phase 6: Composition ✅

- ✅ `Program.cs` builds the DI container, creates two `PanelState`s, loads the CWD into both, and runs the app inside `TerminalSession`.

File: [Program.cs](../src/FileCommander.UI/Program.cs)

### Phase 7: Tests 🟡

- ✅ `PanelStateTests`: navigation, column-major order, clamping, paging, sorting, `..`, Enter/GoUp, permission and IO failures.
- ✅ `UiTests`: `ScreenLayout`, `KeyMapper`, `PanelRenderer.GetViewport`, and rendered border and cursor cells.
- ✅ Suite result: 40/40 passing.
- ⬜ Symlink-to-directory test (Phase 2).
- ⬜ Automated test for terminal restore.

Files: [PanelStateTests.cs](../tests/FileCommander.Tests/Application/PanelStateTests.cs), [UiTests.cs](../tests/FileCommander.Tests/UI/UiTests.cs), [FakeFileSystemService.cs](../tests/FileCommander.Tests/Application/FakeFileSystemService.cs)

## Verification

- ✅ `dotnet build FileCommander.slnx` succeeds.
- ✅ `dotnet test FileCommander.slnx`: 40 passed.
- ✅ Pseudo-terminal run: Tab and Enter switch panels and open `..`. Escape exits, restores the alternate screen and cursor, and returns exit code 0.
- ⬜ Resize behaviour checked in a real terminal.
- ⬜ Ctrl+C exit checked in a pseudo-terminal.
- ⬜ Unhandled-error restore checked.

## Open items

1. Shorten the footer hint so it fits 80 columns.
2. Verify symlink-to-directory handling, and add a test.
3. Check resize and Ctrl+C in a pseudo-terminal.
4. Decide whether wide-character support is needed (currently out of scope).

## Out of scope (for now)

- File operations: copy, move, rename, delete, mkdir, view, attributes.
- Launching executables or `xdg-open`.
- Configuration persistence.
