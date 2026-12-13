# Changelog

All notable changes to this project are documented here. Format follows Keep a Changelog.

## [Unreleased]

## [1.2.0] - 2026-12-13

### Added
- Test Alert action: plays the vibration and banner for a made-up device one point below the
  user's threshold, even while alerts are muted.
- Screenshots and Marketplace listing text.

## [1.1.1] - 2026-12-13

### Fixed
- Bluetooth devices that expose no battery in `ioreg` or `system_profiler`, such as the MX Master 4
  and AirPods, were not read. They now come from `pmset -g accps`, the source of the percentage in
  the macOS Bluetooth menu. Duplicate entries for one device are merged.
- The verbose log lists each device and level.

## [1.1.0] - 2026-12-13

### Added
- MacBook battery as a source ("This Mac"), read from the `AppleSmartBattery` registry entry
  through `ioreg` and parsed as a property list. No alert while the Mac is on external power.

- Settings instructions on the README and the home page.

### Changed
- Action symbols redrawn to match the logo.
- The Battery Alerts On/Off slot shows the current state ("Alerts ON" or "Alerts OFF").
- Documentation site restyled as a plain article on a white page.
- Dependency updates: GitHub Actions and the test SDK and runner.

## [1.0.0] - 2026-12-13

### Added
- Battery reading through `ioreg` and `system_profiler`.
- Alert state machine with two-reading confirmation, hysteresis and persistence.
- Haptic alerts with 15 selectable patterns and a macOS banner showing the current level.
- Actions: Battery Alert Settings, Battery Alerts On/Off, Check Batteries Now, with action symbols.
- Setup guide for Options+ in `docs/settings.md`.
