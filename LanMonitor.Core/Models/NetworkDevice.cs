namespace LanMonitor.Core.Models
{
    public class NetworkDevice
    {
        public int Id { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string? Hostname { get; set; }
        public string? Vendor { get; set; }
        public bool IsKnown { get; set; } = false;
        public DateTime FirstSeen { get; set; } = DateTime.UtcNow;
        public DateTime LastSeen { get; set; } = DateTime.UtcNow;
        public bool IsOnline { get; set; } = true;
        public string? Label { get; set; }
        public override string ToString()
        {
            var display = string.IsNullOrWhiteSpace(Label) ? IpAddress : $"{IpAddress} ({Label})";
            return $"{display} | MAC: {MacAddress}";
        }
    }
}
