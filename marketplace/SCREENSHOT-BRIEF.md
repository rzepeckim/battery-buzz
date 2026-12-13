# Screenshot brief for Claude Desktop (computer use)

Paste everything below the line into Claude Desktop with computer use enabled.

---

You control my Mac. Goal: produce 5 polished, startup-style marketing screenshots of my Logi Options+
plugin "Battery Buzz" for the Logitech Marketplace gallery. Work step by step, show me each raw capture
before styling, and never close or change anything outside the steps below. Do not type passwords.

## Part 1: raw captures (real UI only, no mock-ups)

Save raw PNGs to ~/Desktop/battery-buzz-shots/raw/ (create the folder). Use Cmd+Shift+4 (drag) or
Cmd+Shift+4 then Space (window). Use Retina resolution. Before each capture hide personal data:
close other windows, turn on Do Not Disturb only if it does not block the banner, and do not show
my email, other device names, or anything private. If a personal name is visible, crop it out.

1. 01-banner.png: Open Logi Options+, open the Battery Buzz actions, drag "Test Alert" onto any
   button of the MX Master 4 (or use the existing assignment), press it, and capture the macOS banner
   that appears at the top right. The banner must show "Test device" and a percent below my threshold.
2. 02-actions.png: In Logi Options+, open the action picker (the list on the right) filtered to the
   "Battery Buzz" group, showing the four actions with their icons: Alert Settings, Battery Alerts
   On/Off, Check Batteries Now, Test Alert. Capture the whole Options+ window.
3. 03-assigned.png: The MX Master 4 device page with Battery Buzz actions assigned to buttons.
4. 04-overview.png: Press "Check Batteries Now" and capture the overview banner listing devices and
   levels. If it shows private device names, retake after renaming nothing: just crop the names out.
5. 05-settings.png: Open "Alert Settings" in the Action Editor and capture the threshold and
   vibration pattern controls.

Tell me if any step needs me to do something (for example allow notifications for Script Editor in
System Settings > Notifications).

## Part 2: styling

Build the framed images in the browser: write one local HTML page per shot (in
~/Desktop/battery-buzz-shots/src/), open it in Safari or Chrome at 1920x1080 and export a
screenshot with Cmd+Shift+4 into ~/Desktop/battery-buzz-shots/final/ as 01-banner.png and so on.

Style, startup look, clean:
- Canvas 1920x1080, soft gradient background (deep navy #0B1220 to indigo #1E2A5A, one warm
  accent #F5A524 matching a battery pulse). Subtle grain is fine. No stock photos.
- The raw capture sits centered at about 70% width, 24px rounded corners, 1px white 15% border,
  large soft shadow (0 40px 80px rgba(0,0,0,.45)). For banners, scale the capture up 2x and crop
  tight so it is readable.
- A short headline above, Inter or system sans, 64px bold white, and one line of subtext at 28px
  white 70%. English only. Headlines:
  1. "Your mouse buzzes before your battery dies" / "Haptic alert plus a macOS banner."
  2. "Four actions, one group" / "Settings, mute, check now, test."
  3. "Put it on any button" / "Works with MX Master 4 on Options+."
  4. "Every Bluetooth battery at a glance" / "MX Master 4, AirPods, keyboards, your MacBook."
  5. "Pick your threshold and pattern" / "15 vibration patterns, default 20%."
- Small footer left: "Battery Buzz" in white with the logo from
  ~/Documents/01_Projects/battery-buzz/docs/assets/logo-horizontal-white.svg; footer right:
  "Independent project, not affiliated with Logitech." at 16px white 50%.
- Do not use Logitech logos or brand colors, no fake data, no invented features.

## Part 3: deliver

Show me all five final PNGs, check that text is readable at 50% zoom, then list the file paths.
If the Marketplace form mentions a required size, tell me and re-export. Do not upload anything.
