---
title: Battery Buzz
numbered: true
---

<div class="titleblock">
  <h1>Battery Buzz</h1>
  <p class="subtitle">Haptic low-battery alerts for Logi Options+ on macOS</p>
  <p class="meta"><span>Version 1.0.0</span><span>MIT License</span><span>macOS 15 or newer</span></p>
  <p class="actions">
    <a class="btn primary" href="https://github.com/rzepeckim/battery-buzz/releases/latest">Download</a>
    <a class="btn" href="settings">Setup guide</a>
    <a class="btn" href="https://github.com/rzepeckim/battery-buzz">Source</a>
  </p>
</div>

<div class="abstract">
  <span class="label">Abstract</span>
  <p>Battery Buzz is a free, open source plugin for Logi Options+. It reads the battery level of
  your Bluetooth devices every few minutes. When a device stays below a threshold you choose, the
  MX Master 4 delivers a haptic pulse and a macOS banner names the device that needs charging.
  Everything runs locally: the plugin has no network access and sends no telemetry.</p>
</div>

## Overview

Mice, keyboards, trackpads and headphones run out of power without warning. Battery Buzz turns
that silent event into a physical one: a short vibration in your hand, followed by a banner with
the device name and its current level. You choose the threshold (5 to 50 percent, default 20)
and one of 15 haptic patterns, and can mute alerts with a single button.

## Method

Levels are collected from two system tools. `ioreg` reports mice, keyboards and trackpads and is
polled every 2 minutes. `system_profiler` reports headphones and other Bluetooth audio devices
and is polled every 10 minutes because it takes several seconds to run.

An alert is raised by a small state machine per device (Figure 1). A device is alerted only after
two consecutive readings below the threshold, because `ioreg` can briefly report a wrong value.
After an alert the device stays quiet until its level rises to at least the threshold plus five
points, which prevents repeated alerts when the level hovers around the limit. The state is
persisted, so a restart of Logi Options+ does not repeat an alert.

<figure>
<svg viewBox="0 0 640 210" role="img" aria-labelledby="fig1t">
<title id="fig1t">Alert state machine with states Armed and Alerted</title>
<defs>
<marker id="arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
<path d="M0 0L10 5L0 10z" fill="currentColor"/>
</marker>
</defs>
<g fill="none" stroke="currentColor" stroke-width="2">
<rect x="20" y="70" width="170" height="70" rx="16"/>
<rect x="450" y="70" width="170" height="70" rx="16" stroke="#dc2626"/>
<path d="M190 92H448" marker-end="url(#arr)"/>
<path d="M450 120H192" marker-end="url(#arr)"/>
</g>
<g fill="currentColor" font-family="-apple-system, Helvetica, Arial, sans-serif" font-size="15" text-anchor="middle">
<text x="105" y="111" font-weight="700" letter-spacing="2">ARMED</text>
<text x="535" y="111" font-weight="700" letter-spacing="2" fill="#dc2626">ALERTED</text>
<text x="320" y="70" font-size="13">2 consecutive readings</text>
<text x="320" y="86" font-size="13">below threshold: vibrate, banner</text>
<text x="320" y="148" font-size="13">reading at or above</text>
<text x="320" y="164" font-size="13">threshold + 5: re-arm</text>
</g>
</svg>
<figcaption>Alert logic for one device. Entering the Alerted state triggers the vibration and the banner once.</figcaption>
</figure>

## Actions

Battery Buzz adds three actions to the Actions Ring in Logi Options+. Step by step setup is in the
[setup guide](settings).

<div class="table-wrap">
<table>
<thead><tr><th>Action</th><th>Purpose</th></tr></thead>
<tbody>
<tr><td>Battery Alert Settings</td><td>Threshold, vibration pattern, banner on or off, test button</td></tr>
<tr><td>Battery Alerts On/Off</td><td>Mutes or unmutes alerts</td></tr>
<tr><td>Check Batteries Now</td><td>Reads all batteries immediately and lists them in a banner</td></tr>
</tbody>
</table>
</div>
<p class="caption table">Actions provided by the plugin.</p>

## Installation

1. Download `BatteryBuzz.lplug4` from the [latest release](https://github.com/rzepeckim/battery-buzz/releases/latest).
2. Open the file. Logi Options+ installs the plugin.
3. In Options+, open the Actions Ring, then All Actions, Installed Plugins, Battery Buzz, and drag
   the actions you want onto the ring.

## Limitations

- Only devices connected over Bluetooth are visible. Devices on a Logitech Bolt or Unifying
  receiver are not exposed to macOS as Bluetooth devices.
- Reported levels are the last value the device sent to the Mac. Some devices update it rarely.
- The battery of the Mac itself is not monitored.
- The MX Master 4 battery saver turns haptics off at about 10 percent, so keep the threshold above that.
- Banners are shown through `osascript`, so macOS attributes them to Script Editor. Enable its
  notifications in System Settings if none appear.

More in the [FAQ](faq).

## Availability

The source code is on [GitHub](https://github.com/rzepeckim/battery-buzz) under the MIT License.
The parsing, alert logic and notification text live in a library without any Logitech dependency
and are covered by 71 unit tests that run on every push. The plugin never opens a network
connection, see the [privacy policy](privacy).
