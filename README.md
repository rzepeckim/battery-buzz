<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/assets/logo-horizontal-white.svg">
    <img src="docs/assets/logo-horizontal-black.svg" alt="Battery Buzz" width="420">
  </picture>
</p>

[![build](https://github.com/rzepeckim/battery-buzz/actions/workflows/build.yml/badge.svg)](https://github.com/rzepeckim/battery-buzz/actions/workflows/build.yml)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
![platform: macOS 15+](https://img.shields.io/badge/platform-macOS%2015%2B-lightgrey)
[![release](https://img.shields.io/github/v/release/rzepeckim/battery-buzz)](https://github.com/rzepeckim/battery-buzz/releases/latest)
[![downloads](https://img.shields.io/github/downloads/rzepeckim/battery-buzz/total)](https://github.com/rzepeckim/battery-buzz/releases)
![.NET 10](https://img.shields.io/badge/.NET-10-512bd4)

A free, open source plugin for Logi Options+ on macOS. It checks the battery of your
Bluetooth devices and of your MacBook every few minutes. When one drops below your threshold
(default 20%), your MX Master 4 buzzes and a macOS banner tells you which device needs charging.

> Battery Buzz is an independent project. It is not affiliated with or endorsed by Logitech.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/assets/screenshots/01-banner-dark.png">
  <img src="docs/assets/screenshots/01-banner.png" alt="Low battery banner">
</picture>
<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/assets/screenshots/02-actions-dark.png">
  <img src="docs/assets/screenshots/02-actions.png" alt="The four Battery Buzz actions">
</picture>
<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/assets/screenshots/04-overview-dark.png">
  <img src="docs/assets/screenshots/04-overview.png" alt="Battery overview banner">
</picture>
<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/assets/screenshots/05-settings-dark.png">
  <img src="docs/assets/screenshots/05-settings.png" alt="Alert settings">
</picture>

## Features

- Reads the same battery levels macOS shows in the Bluetooth menu, including Logitech devices such as
  the MX Master 4 and AirPods (`pmset -g accps`), plus Apple mice, keyboards and trackpads (`ioreg`)
  and other Bluetooth audio devices (`system_profiler`).
- Reads the built-in battery of a MacBook (shown as "This Mac"). It alerts only while the Mac is
  on battery power. A plugged-in Mac is listed but never alerts, and desktop Macs are skipped.
- One global threshold, 5-50% in steps of 5.
- 15 haptic patterns to choose from, with a test button.
- Optional macOS banner naming the device and its level.
- One button to mute alerts, one action to check batteries on demand.
- Everything runs locally. No network access, no telemetry.

## Requirements

- macOS 15 or newer
- Logi Options+ with a haptic-capable device (MX Master 4)

## Install

1. Download `BatteryBuzz.lplug4` from the [latest release](https://github.com/rzepeckim/battery-buzz/releases/latest).
2. Double-click the file. Logi Options+ installs the plugin.
3. Open the Actions Ring in Options+, go to All Actions, Installed Plugins, Battery Buzz,
   and drag the actions you want onto the ring. See [docs/settings.md](docs/settings.md).

If banners do not appear, enable notifications for Script Editor in System Settings.

## Changing settings

Battery Buzz has no settings window and no menu bar icon. All settings live in an action that you
place on the Actions Ring in Logi Options+:

1. Open Logi Options+ and the customization view of the **Actions Ring**.
2. Go to All Actions, Installed Plugins, **Battery Buzz** and drag **Battery Alert Settings** onto a free slot.
3. Select that slot. The editor on the right shows **Threshold** (5-50%, default 20%),
   **Vibration** (15 patterns), **Show banner** and **Test vibration**. Changes are saved at once.
4. Optional: drag **Battery Alerts On/Off** to mute alerts (the slot shows the current state) and
   **Check Batteries Now** for an instant overview, **Test Alert** to feel and see the alert at once.

Pressing the settings slot shows the active values in a banner. If the plugin is not listed,
choose Restart Logi Plugin Service in the Options+ settings. Full guide: [docs/settings.md](docs/settings.md).

## Actions

| Action | What it does |
| --- | --- |
| Battery Alert Settings | Threshold, vibration pattern, banner on/off, test button |
| Battery Alerts On/Off | Mutes or unmutes alerts |
| Check Batteries Now | Reads all batteries immediately and lists them in a banner |
| Test Alert | Plays the alert on demand, as if a device had dropped below your threshold |

Step by step setup in Options+: [docs/settings.md](docs/settings.md).

## Build from source

```sh
dotnet tool install --global LogiPluginTool
dotnet test
dotnet build src/BatteryBuzzPlugin -c Release
logiplugintool pack ./bin/Release/ ./BatteryBuzz.lplug4
logiplugintool verify ./BatteryBuzz.lplug4
```

The parsing, alert logic and notifier live in `src/BatteryBuzz.Core` and are covered by unit
tests with fixtures, so they run without Options+. CI runs them on every push and PR.

See the [FAQ](docs/faq.md) for known limitations and the [privacy policy](docs/privacy.md)
for what the plugin does with data (nothing leaves your Mac). To contribute, read [CONTRIBUTING.md](CONTRIBUTING.md) to
contribute, and [SECURITY.md](SECURITY.md) to report a vulnerability.

## License

MIT, see [LICENSE](LICENSE).
