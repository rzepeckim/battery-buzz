using BatteryBuzz.Core.Readers;

namespace BatteryBuzz.Core;

/// <summary>
/// Combines the fast source (ioreg) and the slow source (system_profiler) into one device list.
/// A failed read keeps the previous result of that source instead of dropping its devices.
/// </summary>
public sealed class BatteryMonitor(IBatteryReader ioreg, IBatteryReader profiler)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IReadOnlyList<BatteryDevice> _ioregDevices = [];
    private IReadOnlyList<BatteryDevice> _profilerDevices = [];

    /// <param name="includeProfiler">Also refresh the slow system_profiler source.</param>
    public async Task<IReadOnlyList<BatteryDevice>> ReadAsync(
        bool includeProfiler, CancellationToken cancellationToken = default)
    {
        // Timer ticks and the "check now" action must not run the commands concurrently.
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var fast = await ioreg.ReadAsync(cancellationToken).ConfigureAwait(false);
            if (fast is not null)
            {
                _ioregDevices = fast;
            }

            if (includeProfiler)
            {
                var slow = await profiler.ReadAsync(cancellationToken).ConfigureAwait(false);
                if (slow is not null)
                {
                    _profilerDevices = slow;
                }
            }

            return Merge(_ioregDevices, _profilerDevices);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// ioreg is polled more often, so its level wins. system_profiler carries the name the user gave.
    /// </summary>
    public static IReadOnlyList<BatteryDevice> Merge(
        IReadOnlyList<BatteryDevice> fromIoreg, IReadOnlyList<BatteryDevice> fromProfiler)
    {
        var merged = new Dictionary<string, BatteryDevice>(StringComparer.Ordinal);

        // The same device can arrive under a different key from each source (address versus
        // name), so a profiler entry is dropped when a fast source already lists that name.
        var fastNames = fromIoreg.Select(d => DeviceNames.Normalize(d.Name)).ToHashSet(StringComparer.Ordinal);

        foreach (var device in fromProfiler)
        {
            if (!fastNames.Contains(DeviceNames.Normalize(device.Name)))
            {
                merged[device.Key] = device;
            }
        }

        foreach (var device in fromIoreg)
        {
            merged[device.Key] = merged.TryGetValue(device.Key, out var named)
                ? device with { Name = named.Name }
                : device;
        }

        return merged.Values.OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
