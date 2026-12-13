---
title: Battery Buzz
numbered: true
---

<div class="titleblock">
  <h1>Battery Buzz</h1>
  <p class="subtitle">A Logi Options+ plugin for low-battery alerts on macOS</p>
  <p class="meta"><span>Version 1.2.0</span><span>MIT License</span><span>macOS 15 or newer</span></p>
  <p class="links">
    <a href="https://github.com/rzepeckim/battery-buzz/releases/latest">Download</a>
    <a href="settings">Setup guide</a>
    <a href="https://github.com/rzepeckim/battery-buzz">Source</a>
  </p>
</div>

<div class="carousel" role="region" aria-roledescription="carousel" aria-label="Screenshots" data-interval="5000">
  <div class="slides">
    <figure class="slide is-active" aria-label="1 of 4"><img src="assets/screenshots/01-banner.png" alt="Low battery banner"></figure>
    <figure class="slide" aria-label="2 of 4"><img src="assets/screenshots/02-actions.png" alt="The four Battery Buzz actions in Logi Options+" loading="lazy"></figure>
    <figure class="slide" aria-label="3 of 4"><img src="assets/screenshots/04-overview.png" alt="Battery overview banner" loading="lazy"></figure>
    <figure class="slide" aria-label="4 of 4"><img src="assets/screenshots/05-settings.png" alt="Alert settings in the Action Editor" loading="lazy"></figure>
  </div>
  <button class="nav prev" type="button" aria-label="Previous screenshot">&#8249;</button>
  <button class="nav next" type="button" aria-label="Next screenshot">&#8250;</button>
  <div class="bars">
    <button type="button" class="bar is-active" aria-label="Show screenshot 1"><span></span></button>
    <button type="button" class="bar" aria-label="Show screenshot 2"><span></span></button>
    <button type="button" class="bar" aria-label="Show screenshot 3"><span></span></button>
    <button type="button" class="bar" aria-label="Show screenshot 4"><span></span></button>
  </div>
</div>
<script>
(function () {
  var root = document.querySelector('.carousel');
  if (!root) return;
  var slides = root.querySelectorAll('.slide'), bars = root.querySelectorAll('.bar');
  var interval = +root.dataset.interval || 5000, current = 0, timer = null, paused = false;
  var still = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  root.style.setProperty('--interval', interval + 'ms');
  function show(n) {
    current = (n + slides.length) % slides.length;
    slides.forEach(function (s, i) { s.classList.toggle('is-active', i === current); });
    bars.forEach(function (b, i) {
      b.classList.toggle('is-done', i < current);
      b.classList.remove('is-active');
    });
    void root.offsetWidth; // restart the fill animation
    bars[current].classList.add('is-active');
    schedule();
  }
  function schedule() {
    clearTimeout(timer);
    if (still || paused) return;
    timer = setTimeout(function () { show(current + 1); }, interval);
  }
  function pause(p) {
    paused = p;
    root.classList.toggle('is-paused', p);
    if (p) { clearTimeout(timer); } else { show(current); }
  }
  root.querySelector('.prev').addEventListener('click', function () { show(current - 1); });
  root.querySelector('.next').addEventListener('click', function () { show(current + 1); });
  bars.forEach(function (b, i) { b.addEventListener('click', function () { show(i); }); });
  root.addEventListener('mouseenter', function () { pause(true); });
  root.addEventListener('mouseleave', function () { pause(false); });
  var x0 = null;
  root.addEventListener('touchstart', function (e) { x0 = e.touches[0].clientX; }, { passive: true });
  root.addEventListener('touchend', function (e) {
    if (x0 === null) return;
    var dx = e.changedTouches[0].clientX - x0; x0 = null;
    if (Math.abs(dx) > 40) show(current + (dx < 0 ? 1 : -1));
  });
  document.addEventListener('keydown', function (e) {
    if (e.key === 'ArrowLeft') show(current - 1);
    if (e.key === 'ArrowRight') show(current + 1);
  });
  if (still) { bars.forEach(function (b) { b.classList.add('static'); }); }
  show(0);
})();
</script>

<div class="abstract">
  <span class="label">Abstract</span>
  <p>Battery Buzz reads the battery level of Bluetooth devices and of the built-in battery of a
  MacBook. When a level stays below a threshold you set, the MX Master 4 vibrates and a macOS
  banner names the device. It runs locally, opens no network connection and sends no telemetry.</p>
</div>

## Overview

A low battery is easy to miss. The plugin sends a short vibration to the MX Master 4 and shows a
banner with the device name and its level. The threshold is 5 to 50 percent (default 20), the
vibration is one of 15 patterns, and alerts can be muted with one button.

## Method

Levels come from four system queries. `pmset -g accps` lists the accessories whose level macOS
shows in the Bluetooth menu, among them Logitech mice such as the MX Master 4 and AirPods; it is
the only one of the four that prints text instead of a property list, so each line is matched
against a fixed pattern. `ioreg` reports mice, keyboards and trackpads and is
polled every 2 minutes. Another `ioreg` query reads the built-in battery of a MacBook (shown as
"This Mac") on the same schedule. `system_profiler` reports headphones and other Bluetooth audio
devices and is polled every 10 minutes because it takes several seconds to run. All output is
parsed as property lists or JSON, never as text. A Mac on external power is listed but does not
alert, because its level recovers by itself.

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

Battery Buzz adds four actions to the Actions Ring in Logi Options+. Step by step setup is in the
[setup guide](settings).

<div class="table-wrap">
<table>
<thead><tr><th>Action</th><th>Purpose</th></tr></thead>
<tbody>
<tr><td>Battery Alert Settings</td><td>Threshold, vibration pattern, banner on or off, test button</td></tr>
<tr><td>Battery Alerts On/Off</td><td>Mutes or unmutes alerts</td></tr>
<tr><td>Check Batteries Now</td><td>Reads all batteries immediately and lists them in a banner</td></tr>
<tr><td>Test Alert</td><td>Plays the alert on demand, as if a device had dropped below the threshold</td></tr>
</tbody>
</table>
</div>
<p class="caption table">Actions provided by the plugin.</p>

## Changing settings

The plugin has no window of its own. Its settings are an action on the Actions Ring in Logi
Options+: drag **Battery Alert Settings** onto a free slot and select it. The editor shows the
threshold, the vibration pattern, the banner switch and a test button, and saves every change at
once. The [setup guide](settings) lists each step.

## Installation

1. Download `BatteryBuzz.lplug4` from the [latest release](https://github.com/rzepeckim/battery-buzz/releases/latest).
2. Open the file. Logi Options+ installs the plugin.
3. In Options+, open the Actions Ring, then All Actions, Installed Plugins, Battery Buzz, and drag
   the actions you want onto the ring.

## Limitations

- Only devices connected over Bluetooth are visible. Devices on a Logitech Bolt or Unifying
  receiver are not exposed to macOS as Bluetooth devices.
- Reported levels are the last value the device sent to the Mac. Some devices update it rarely.
- The built-in battery is read on MacBooks only. Desktop Macs have none and are skipped.
- The MX Master 4 battery saver turns haptics off at about 10 percent, so keep the threshold above that.
- Banners are shown through `osascript`, so macOS attributes them to Script Editor. Enable its
  notifications in System Settings if none appear.

More in the [FAQ](faq).

## Availability

The source code is on [GitHub](https://github.com/rzepeckim/battery-buzz) under the MIT License.
The parsing, alert logic and notification text live in a library without any Logitech dependency
and are covered by 88 unit tests that run on every push. The plugin never opens a network
connection, see the [privacy policy](privacy).
