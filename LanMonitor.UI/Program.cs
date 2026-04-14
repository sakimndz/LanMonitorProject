using LanMonitor.Core.Detection;
using LanMonitor.Core.Models;
using LanMonitor.Core.Services;
using LanMonitor.UI.Forms;

namespace LanMonitor.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Manually instantiate the required services from your Core project
            // Note: You may need to provide specific parameters for these constructors
            var alertService = new AlertService();
            var scanner = new ArpScannerService();
            var spoofDetector = new ArpSpoofDetector(alertService);
            var portDetector = new PortScanDetector(alertService);

            // 2. Pass them into the MainForm constructor
            Application.Run(new MainForm(scanner, alertService, spoofDetector, portDetector));
        }
    }
}