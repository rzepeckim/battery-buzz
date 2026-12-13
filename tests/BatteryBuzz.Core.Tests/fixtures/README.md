# Fixtures

Sample command output used by the reader tests.

- `ioreg-sample.xml`: synthetic, written to match the `ioreg -r -a -k BatteryPercent` plist format.
- `system_profiler-sample.json`: structure copied from real `system_profiler -json SPBluetoothDataType`
  output on macOS 27, with names and addresses replaced.

TODO: add captures from real hardware on macOS 15, 26 and 27 (strip addresses and personal device names
before committing) and cover them in the reader tests.
