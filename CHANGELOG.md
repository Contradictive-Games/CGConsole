# CG Console Changelog

## [Unreleased]

## [v0.9.1] - 2027-01-02

### Added
- `Tab` fills in the first suggestion while typing a command
- Up/Down arrows cycle through the suggestions, or through previous commands when the input field is empty
- The current suggestion is highlighted, with a `SelectedSuggestionColor` setting and `console_color suggestion`

## [v0.9.0] - 2026-12-29

### Added
- Include In Release Builds setting, off by default
- Toggle Key setting to open and close the console, for the new and old input systems
- Close button, dragging and resizing, with the size and position saved between sessions
- `console_color`, `console_text_size`, `console_opacity` and `console_reset` commands, saved between sessions
- Struct arguments such as `(1, 2, 3)`, colors, and quoted text with spaces
- `ConsoleWindow.Open`, `Close`, `Toggle`, `IsOpen`, `IsTyping` and `OpenChanged`

### Changed
- **Breaking:** the console is off in release builds unless Include In Release Builds is on
- Keyboard input doesn't reach the game while typing in the console
- Output lines are pooled, and logs sent while the console is closed show when it opens
- The input field colors and text size in `ConsoleWindowSettings` are now applied

### Fixed
- Player builds failing to compile
- Commands running when given too many arguments
- A command with the same name as a default command stopping commands from registering

## [v0.8.0] - 2026-10-12

### Added
- `CommandTarget` option on `[ConsoleCmd]` (`First` / `All`)
- Automatic command discovery: no more `ConsoleCommands.RegisterCommandsFrom()`

### Changed
- **Breaking:** namespace `ContradictiveGames.CGConsole` → `CG.Console`
- Default commands are now static

### Fixed
- Package settings not saving changes

[Unreleased]: https://github.com/Contradictive-Games/CGConsole/compare/v0.9.1...HEAD
[v0.9.1]: https://github.com/Contradictive-Games/CGConsole/compare/v0.9.0...v0.9.1
[v0.9.0]: https://github.com/Contradictive-Games/CGConsole/compare/v0.8.0...v0.9.0
[v0.8.0]: https://github.com/Contradictive-Games/CGConsole/compare/v0.7...v0.8.0


## [v0.7.260105] - 2026-01-05

This release focuses primarily on being able to customize CGConsole to your needs, as well as adding a few QoL improvements and features to help with custom command creation and debugging.

### Features

- Add project settings tab to custom CGConsole behaviors
- Add default commands that can be selectively enabled/disabled
- Command suggestion box when typing commands into console input field
- Adding `?` to end of command logs description and required arguments for a ConsoleCommand


### Fixes/Improvements

- Command naming validation through Regex
- Users can define custom Regex string for naming validation
- Commands can be hidden from being listed in default `help` command
- Commands can be hidden from suggestions list
- Users can toggle command regisration logs
- Users can toggle requirement for any class trying to register a `ConsoleCommand` needing to implement `ICommandProvider` interface
- Update `Samples` to better fit new release
- Better command registration handling

### Misc. Changes

- Add `ResponseType.Info` to `CommandResponse`
- Update `package.json`
- Update documentation to fit new release


## [v0.6.251230] - 2025-12-130

This marks the second release of CGConsole.

### Features

- The `[ConsoleCmd]` attribute can now be used within a class
- `ConsoleCommand` can now have null targets with static methods, allowing for default commands to be created as well


### Fixes/Improvements

- `CGConsoleCommands` now caches and stores `ConsoleCommand` data better
- Command registration logs can be turned on/off in the `CGConsoleCommands` class
- `CommandResponse` will now log an `Assert` or `Error` based on the response type
- Update `Samples` and demo scripts to better fit new structure



### Misc. Changes

- `ConsoleCommandRegistry` renamed to `CGConsoleCommands`
- Root namespace change to `CG.Console` from `CGConsole`
- The `Console` class is no longer an abstract, and is a concrete MonoBehavior that can be added to any GameObject within the game


## [v0.5] - 2025-12-29

This marks the first release of CGConsole.

### Features

- `CGConsole` was created, allowing users to:
    - Create custom console commands by using the attribute: <br>
    `ConsoleCmd("name", "optional-description")]`
    - Create a custom console by inheriting the `Console` class
    - Create a custom theme for the console by using the `ConsoleSettings` ScriptableObject
    - Type in custom commands by the cmd name into an InputField and pressing enter
    - Execute a custom command by calling: <br> `ConsoleCommandRegistry.TryExecute("cmd-name");`
