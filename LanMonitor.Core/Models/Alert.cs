using System;
using System.Collections.Generic;
using System.Text;

namespace LanMonitor.Core.Models
{
    /// <summary>
    /// The category of anomaly or intrusion event that was detected.
    /// </summary>
    public enum AlertType
    {
        NewDeviceDetected,
        ArpSpoofingDetected,
        PortScanDetected,
        SuspiciousPortActivity,
        DeviceReconnected,
        DeviceDisconnected
    }

    /// <summary>
    /// The severity level of an alert, used for filtering and visual styling in the UI.
    /// </summary>
    public enum AlertSeverity
    {
        Info,
        Warning,
        Critical
    }

    public class Alert
    {
        public int Id { get; set; }
        public AlertType Type { get; set; }
        public AlertSeverity Severity { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public string? MacAddress { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public bool IsAcknowledged { get; set; } = false;

        public static Alert NewDevice(NetworkDevice device) => new Alert
        {
            Type = AlertType.NewDeviceDetected,
            Severity = AlertSeverity.Warning,
            IpAddress = device.IpAddress,
            MacAddress = device.MacAddress,
            Message = $"New unknown device joined the network: {device.IpAddress} | MAC: {device.MacAddress}"
                      + (device.Vendor != null ? $" | Vendor: {device.Vendor}" : "")
        };

        public static Alert ArpSpoof(string ipAddress, string originalMac, string spoofedMac) => new Alert
        {
            Type = AlertType.ArpSpoofingDetected,
            Severity = AlertSeverity.Critical,
            IpAddress = ipAddress,
            MacAddress = spoofedMac,
            Message = $"ARP spoofing detected: IP {ipAddress} claimed by {spoofedMac} (previously {originalMac})"
        };

        public static Alert PortScan(string sourceIp, int portCount) => new Alert
        {
            Type = AlertType.PortScanDetected,
            Severity = AlertSeverity.Warning,
            IpAddress = sourceIp,
            Message = $"Possible port scan from {sourceIp}: {portCount} ports probed in a short window"
        };

        public static Alert SuspiciousPort(string ipAddress, int port) => new Alert
        {
            Type = AlertType.SuspiciousPortActivity,
            Severity = AlertSeverity.Warning,
            IpAddress = ipAddress,
            Message = $"Suspicious port activity from {ipAddress}: traffic on port {port}"
        };

        public override string ToString()
        {
            var ts = Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            return $"[{ts}] [{Severity.ToString().ToUpper()}] {Type}: {Message}";
        }
    }
}
