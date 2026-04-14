using SharpPcap;

namespace LanMonitor.Core.Models
{
    /// <summary>
    /// Defines the contract for a service that scans the LAN using ARP requests.
    /// </summary>
    public interface IArpScanner
    {
        IReadOnlyList<ICaptureDevice> GetAvailableInterfaces();

        /// <param name="device">The network interface to scan from.</param>
        /// <param name="cancellationToken">Token to cancel a long-running scan.</param>
        Task<IReadOnlyList<NetworkDevice>> ScanAsync(
            ICaptureDevice device,
            CancellationToken cancellationToken = default);
    }
}