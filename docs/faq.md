---
title: FAQ
---

# FAQ

## Why is my Logitech Bolt receiver device not listed?
Devices connected through a Bolt or Unifying receiver are not exposed as Bluetooth devices to macOS,
so Battery Buzz cannot see them. Only devices connected over Bluetooth are read.

## Is the MX Master 4 battery read?
Yes. Its level is taken from `pmset -g accps`, the same source as the percentage in the macOS
Bluetooth menu. It is shown only while the mouse is connected over Bluetooth.

## Why does a battery value look stale?
`ioreg` reports the last value the device sent to macOS. Some devices update it rarely, so a
reading can lag behind the real level. Battery Buzz polls every 2 minutes and needs two
consecutive low readings before it alerts.

## A device shows no battery at all.
Some Bluetooth devices do not report a battery level. They are skipped.

## The vibration stops working at 10%.
The MX Master 4 battery saver turns haptics off at about 10%. Set the threshold above that
(for example 20%) so the alert arrives while haptics still work.

## The banner is signed "Script Editor".
Banners are shown with the macOS `osascript` tool, so macOS attributes them to Script Editor.
If you see none, enable them in System Settings, Notifications, Script Editor.

## Does the mouse vibrate when my MacBook battery is low?
Yes. The built-in battery is listed as "This Mac" and follows the same threshold as every other
device. While the Mac is plugged in it never alerts.

## How do I mute alerts?
Assign the "Battery Alerts On/Off" action to a button. Changing the threshold re-arms all devices.

## What do I need to run it?
macOS 15 or later, Logi Options+ with the Logi Plugin Service, and a Bluetooth device to watch.
A Logitech device with haptics (MX Master 4) is needed only for the vibration; the banner works
without it. Windows is not supported.

## I renamed a device and got an alert again.
Alert state is kept per device name. After a rename the device is treated as a new one.

## Alerts stopped after a macOS update.
Battery Buzz reads `pmset -g accps` for the MX Master 4 and AirPods. If a macOS release changes that
output, those devices disappear from the list until the plugin is updated. Please open an issue.
