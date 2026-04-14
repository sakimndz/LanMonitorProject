using LanMonitor.Core.Interfaces;
using LanMonitor.Core.Models;

namespace LanMonitor.Core.Detection
{
    public class ArpSpoofDetector
    {
        private readonly IAlertService _alertService;
        private readonly Dictionary<string, string> _ipMacTable = new();
        private readonly object _lock = new();

        public ArpSpoofDetector(IAlertService alertService)
        {
            _alertService = alertService;
        }

        public void Inspect(NetworkDevice device)
        {
            lock (_lock)
            {
                var ip = device.IpAddress;
                var mac = device.MacAddress;

                if (_ipMacTable.TryGetValue(ip, out var knownMac))
                {
                    if (!string.Equals(knownMac, mac, StringComparison.OrdinalIgnoreCase))
                    {
                        _alertService.Raise(Alert.ArpSpoof(ip, knownMac, mac));
                        _ipMacTable[ip] = mac;
                    }
                }
                else
                {
                    _ipMacTable[ip] = mac;
                }
            }
        }

        public void Reset()
        {
            lock (_lock)
            {
                _ipMacTable.Clear();
            }
        }
    }
}