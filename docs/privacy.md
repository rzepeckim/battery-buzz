---
title: Privacy policy
---

# Privacy policy

Battery Buzz does not collect, store or transmit personal data.

- **No network access.** The plugin never opens a network connection and contains no telemetry or analytics.
- **Local reads only.** Battery levels are read on your Mac with the system tools `ioreg` and `system_profiler`, including the built-in battery of a MacBook. Device names and levels stay in memory and are used only to decide whether to alert.
- **Local storage.** Your settings (threshold, vibration pattern, banner and mute flags) and a small alert state (device identifier, alerted or armed, last seen time) are saved in the Logi Options+ plugin settings on your Mac. Entries for devices not seen for 30 days are removed.
- **Notifications.** Banners are shown through the macOS `osascript` tool on your Mac only.

Questions: open an issue at https://github.com/rzepeckim/battery-buzz/issues
