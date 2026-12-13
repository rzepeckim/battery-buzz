# Battery Buzz

A free, open source plugin for Logi Options+ on macOS. It checks the battery of your
Bluetooth devices every few minutes. When one drops below your threshold (default 20%),
your MX Master 4 buzzes and a macOS banner tells you which device needs charging.

> Battery Buzz is an independent project. It is not affiliated with or endorsed by Logitech.

## Features

- Reads batteries of mice, keyboards and trackpads (`ioreg`) and of headphones and other
  Bluetooth audio devices (`system_profiler`).
- One global threshold, 5-50% in steps of 5.
- 15 haptic patterns to choose from, with a test button.
- Optional macOS banner naming the device and its level.
- One button to mute alerts, one action to check batteries on demand.
- Everything runs locally. No network access, no telemetry.

## Requirements

- macOS 15 or newer
- Logi Options+ with a haptic-capable device (MX Master 4)

## Actions

| Action | What it does |
| --- | --- |
| Battery Alert Settings | Threshold, vibration pattern, banner on/off, test button |
| Battery Alerts On/Off | Mutes or unmutes alerts |
| Check Batteries Now | Reads all batteries immediately and lists them in a banner |

## Build from source

```sh
dotnet tool install --global LogiPluginTool
dotnet test
dotnet build src/BatteryBuzzPlugin -c Release
logiplugintool pack ./bin/Release/ ./BatteryBuzz.lplug4
logiplugintool verify ./BatteryBuzz.lplug4
```

See [docs/faq.md](docs/faq.md) for known limitations, [CONTRIBUTING via the
project skill](.claude/skills/contributing/SKILL.md) for the PR and release workflow.

## License

MIT, see [LICENSE](LICENSE).
