using LanMonitor.Core.Models;
using PacketDotNet;
using SharpPcap;
using SharpPcap.LibPcap;
using System.Net;
using System.Net.NetworkInformation;

namespace LanMonitor.Core.Services
{
    /// <summary>
    /// Scans the local network by broadcasting ARP requests to every IP on the subnet
    /// and collecting replies to build a list of active devices.
    /// </summary>
    public class ArpScannerService : IArpScanner
    {
        private static readonly TimeSpan ScanTimeout = TimeSpan.FromSeconds(3);

        private static readonly TimeSpan PacketDelay = TimeSpan.FromMilliseconds(5);

        public IReadOnlyList<ICaptureDevice> GetAvailableInterfaces()
        {
            return CaptureDeviceList.Instance

                .ToList();
        }

        public async Task<IReadOnlyList<NetworkDevice>> ScanAsync(
            ICaptureDevice captureDevice,
            CancellationToken cancellationToken = default)
        {
            if (captureDevice is not LibPcapLiveDevice device)
                throw new ArgumentException("Device must be a LibPcapLiveDevice.", nameof(captureDevice));

            var (localIp, localMac, subnetMask) = GetInterfaceInfo(device);

            if (localIp == null || localMac == null || subnetMask == null)
                throw new InvalidOperationException("Could not determine IP, MAC, or subnet from the selected interface.");

            var discoveredDevices = new Dictionary<string, NetworkDevice>();
            var lockObj = new object();

            device.Open(DeviceModes.Promiscuous, 1000);
            device.Filter = "arp";

            device.OnPacketArrival += (_, e) =>
            {
                var packet = Packet.ParsePacket(e.GetPacket().LinkLayerType, e.GetPacket().Data);
                var arpPacket = packet.Extract<ArpPacket>();

                if (arpPacket == null) return;

                if (arpPacket.Operation != ArpOperation.Response) return;

                var senderIp = arpPacket.SenderProtocolAddress.ToString();
                var senderMac = arpPacket.SenderHardwareAddress.ToString().ToUpperInvariant();

                if (senderMac == localMac.ToString().ToUpperInvariant()) return;

                lock (lockObj)
                {
                    if (!discoveredDevices.ContainsKey(senderMac))
                    {
                        discoveredDevices[senderMac] = new NetworkDevice
                        {
                            IpAddress = senderIp,
                            MacAddress = FormatMac(senderMac),
                            Hostname = TryResolveHostname(senderIp),
                            Vendor = null,
                            FirstSeen = DateTime.UtcNow,
                            LastSeen = DateTime.UtcNow,
                            IsOnline = true,
                            IsKnown = false
                        };
                    }
                    else
                    {
                        discoveredDevices[senderMac].LastSeen = DateTime.UtcNow;
                    }
                }
            };

            device.StartCapture();

            await SendArpRequestsAsync(device, localIp, localMac, subnetMask, cancellationToken);

            await Task.Delay(ScanTimeout, cancellationToken);

            device.StopCapture();
            device.Close();

            return discoveredDevices.Values.ToList();
        }

        private async Task SendArpRequestsAsync(
            LibPcapLiveDevice device,
            IPAddress localIp,
            PhysicalAddress localMac,
            IPAddress subnetMask,
            CancellationToken cancellationToken)
        {
            var allIps = GetAllHostIps(localIp, subnetMask);

            foreach (var targetIp in allIps)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var arpPacket = BuildArpRequest(localIp, localMac, targetIp);
                device.SendPacket(arpPacket);

                await Task.Delay(PacketDelay, cancellationToken);
            }
        }

        private static byte[] BuildArpRequest(
            IPAddress localIp,
            PhysicalAddress localMac,
            IPAddress targetIp)
        {
            var broadcastMac = PhysicalAddress.Parse("FF-FF-FF-FF-FF-FF");

            var arpPacket = new ArpPacket(
                operation: ArpOperation.Request,
                targetHardwareAddress: broadcastMac,
                targetProtocolAddress: targetIp,
                senderHardwareAddress: localMac,
                senderProtocolAddress: localIp
            );

            var ethernetPacket = new EthernetPacket(
                sourceHardwareAddress: localMac,
                destinationHardwareAddress: broadcastMac,
                ethernetType: EthernetType.Arp
            );

            ethernetPacket.PayloadPacket = arpPacket;
            return ethernetPacket.Bytes;
        }

        private static IEnumerable<IPAddress> GetAllHostIps(IPAddress localIp, IPAddress subnetMask)
        {
            var ipBytes = localIp.GetAddressBytes();
            var maskBytes = subnetMask.GetAddressBytes();

            var networkBytes = ipBytes.Zip(maskBytes, (i, m) => (byte)(i & m)).ToArray();

            var broadcastBytes = maskBytes.Select((m, i) => (byte)(networkBytes[i] | ~m)).ToArray();

            uint network = BitConverter.ToUInt32(networkBytes.Reverse().ToArray(), 0);
            uint broadcast = BitConverter.ToUInt32(broadcastBytes.Reverse().ToArray(), 0);

            for (uint ip = network + 1; ip < broadcast; ip++)
            {
                var bytes = BitConverter.GetBytes(ip).Reverse().ToArray();
                yield return new IPAddress(bytes);
            }
        }

        private static (IPAddress? ip, PhysicalAddress? mac, IPAddress? mask) GetInterfaceInfo(
            LibPcapLiveDevice device)
        {
            var networkInterface = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(ni => ni.Name == device.Interface.FriendlyName
                                   || ni.Description == device.Interface.FriendlyName);

            if (networkInterface == null)
                return (null, null, null);

            var ipProps = networkInterface.GetIPProperties();

            var unicastAddress = ipProps.UnicastAddresses
                .FirstOrDefault(a => a.Address.AddressFamily
                    == System.Net.Sockets.AddressFamily.InterNetwork);

            if (unicastAddress == null)
                return (null, null, null);

            return (
                unicastAddress.Address,
                networkInterface.GetPhysicalAddress(),
                unicastAddress.IPv4Mask
            );
        }

        private static string? TryResolveHostname(string ipAddress)
        {
            try
            {
                return Dns.GetHostEntry(ipAddress).HostName;
            }
            catch
            {
                return null;
            }
        }

        private static string FormatMac(string raw)
        {
            raw = raw.Replace(":", "").Replace("-", "");
            return string.Join(":", Enumerable.Range(0, 6)
                .Select(i => raw.Substring(i * 2, 2)));
        }
    }
}