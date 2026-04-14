using LanMonitor.Core.Interfaces;
using LanMonitor.Core.Models;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;

namespace LanMonitor.Core.Detection
{
    public class PortScanDetector : IDisposable
    {
        private readonly IAlertService _alertService;

        // Time window
        private static readonly TimeSpan ScanWindow = TimeSpan.FromSeconds(5);
        private const int PortThreshold = 5;

        private readonly Dictionary<string, List<(int Port, DateTime Time)>> _probeLog = new();

        private readonly HashSet<string> _alreadyAlerted = new();

        private readonly object _lock = new();

        private LibPcapLiveDevice? _captureDevice;
        private bool _isRunning = false;

        public PortScanDetector(IAlertService alertService)
        {
            _alertService = alertService;
        }

        public void StartListening(ICaptureDevice captureDevice)
        {
            if (_isRunning) return;

            if (captureDevice is not LibPcapLiveDevice device)
                throw new ArgumentException("Device must be a LibPcapLiveDevice.", nameof(captureDevice));

            _captureDevice = device;

            _captureDevice.Open(DeviceModes.Promiscuous, 1000);
            _captureDevice.Filter = "tcp[tcpflags] & (tcp-syn) != 0 and tcp[tcpflags] & (tcp-ack) == 0";
            _captureDevice.OnPacketArrival += OnPacketArrival;
            _captureDevice.StartCapture();

            _isRunning = true;
        }

        public void StopListening()
        {
            if (!_isRunning || _captureDevice == null) return;

            _captureDevice.StopCapture();
            _captureDevice.OnPacketArrival -= OnPacketArrival;
            _captureDevice.Close();

            _isRunning = false;
        }

        private void OnPacketArrival(object sender, PacketCapture e)
        {
            var raw = e.GetPacket();
            var packet = Packet.ParsePacket(raw.LinkLayerType, raw.Data);
            var ip = packet.Extract<IPPacket>();
            var tcp = packet.Extract<TcpPacket>();

            if (ip == null || tcp == null) return;

            var sourceIp = ip.SourceAddress.ToString();
            var targetPort = tcp.DestinationPort;
            var now = DateTime.UtcNow;

            lock (_lock)
            {
                if (_alreadyAlerted.Contains(sourceIp)) return;

                if (!_probeLog.TryGetValue(sourceIp, out var probes))
                {
                    probes = new List<(int, DateTime)>();
                    _probeLog[sourceIp] = probes;
                }

                probes.Add((targetPort, now));
                probes.RemoveAll(p => now - p.Time > ScanWindow);

                var distinctPorts = probes.Select(p => p.Port).Distinct().Count();

                if (distinctPorts >= PortThreshold)
                {
                    _alreadyAlerted.Add(sourceIp);
                    _alertService.Raise(Alert.PortScan(sourceIp, distinctPorts));
                }
            }
        }

        public void Reset()
        {
            lock (_lock)
            {
                _probeLog.Clear();
                _alreadyAlerted.Clear();
            }
        }

        public void Dispose()
        {
            StopListening();
        }
    }
}