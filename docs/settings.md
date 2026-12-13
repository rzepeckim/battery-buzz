---
title: Changing settings in Logi Options+
---

# Changing settings in Logi Options+

Battery Buzz has no window of its own. Its settings live in an action you place on the
Actions Ring (or on a button of a supported device) in Logi Options+.

## 1. Find the actions

1. Open Logi Options+ and open the customization view of the **Actions Ring**
   (or of an MX Creative Keypad / Dialpad).
2. Go to **All Actions** and find **Battery Buzz** under **Installed Plugins**.
3. If the plugin is not listed, open the Options+ settings and choose **Restart Logi Plugin Service**.

You will see four actions:

| Action | What it does |
| --- | --- |
| Battery Alert Settings | Holds all settings (see below) |
| Battery Alerts On/Off | Turns alerts on or off |
| Check Batteries Now | Shows a banner with every device level |
| Test Alert | Plays a low battery alert on demand (see section 5) |

## 2. Add the settings action

1. Drag **Battery Alert Settings** onto a free slot of the Actions Ring.
2. Select the new slot. The editor on the right shows the controls:
   - **Threshold**: 5-50% in steps of 5 (default 20%). An alert fires when a battery drops below it.
   - **Vibration**: the haptic pattern sent to the MX Master 4. Picking one plays it once.
   - **Show banner**: macOS banner next to the vibration.
   - **Test vibration**: plays the selected pattern.
3. Change a control. The value is saved right away, no extra confirmation is needed.

Pressing the slot later shows the current settings in a banner. Use it to check what is active.

## 3. Turn alerts on or off quickly

Drag **Battery Alerts On/Off** to the ring. Each press toggles alerts, and the slot shows the state.
Changing the threshold re-arms every device, so a device that is already low can alert again.

## 4. Check all batteries

Drag **Check Batteries Now** to the ring. A press shows a banner with the level of each device
and vibrates if one is below the threshold.

## 5. Test the alert

Drag **Test Alert** to the ring. A press plays the alert as if a device had just dropped below
your threshold: the selected vibration and, if enabled, a banner for a made-up "Test device" one
point under the threshold (for example 19% at a 20% threshold). It works even when alerts are
muted, so you can check your settings at any time.

## Notes

- There is one global threshold for all devices.
- The MX Master 4 battery saver turns haptics off at about 10%. Keep the threshold above that.
- Banners come from `osascript`. If none appear, enable notifications for **Script Editor** in
  System Settings, Notifications.
- Settings are shared by all slots. Changing them from any assigned **Battery Alert Settings**
  slot updates the plugin.
