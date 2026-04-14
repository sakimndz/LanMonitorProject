using LanMonitor.Core.Detection;
using LanMonitor.Core.Interfaces;
using LanMonitor.Core.Models;
using LanMonitor.Core.Services;
using SharpPcap;

namespace LanMonitor.UI.Forms
{
    public partial class MainForm : Form
    {
        private readonly IArpScanner _scanner;
        private readonly IAlertService _alertService;
        private readonly ArpSpoofDetector _spoofDetector;
        private readonly PortScanDetector _portScanDetector;

        private CancellationTokenSource? _scanCts;

        public MainForm(
            IArpScanner scanner,
            IAlertService alertService,
            ArpSpoofDetector spoofDetector,
            PortScanDetector portScanDetector)
        {
            _scanner          = scanner;
            _alertService     = alertService;
            _spoofDetector    = spoofDetector;
            _portScanDetector = portScanDetector;

            InitializeComponent();
            WireEvents();
            LoadInterfaces();
        }

        // ── Startup ───────────────────────────────────────────────────────────

        private void LoadInterfaces()
        {
            var interfaces = _scanner.GetAvailableInterfaces();

            if (interfaces.Count == 0)
            {
                interfaceCombo.Items.Add("No interfaces found");
                interfaceCombo.SelectedIndex = 0;
                scanButton.Enabled = false;
                SetStatus("No capture interfaces found. Is Npcap installed?", error: true);
                return;
            }

            foreach (var iface in interfaces)
                interfaceCombo.Items.Add(iface);

            interfaceCombo.SelectedIndex = 0;
            interfaceCombo.DisplayMember = "Description";
        }

        private void WireEvents()
        {
            _alertService.AlertRaised += OnAlertRaised;

            Resize += (_, _) =>
            {
                if (WindowState == FormWindowState.Minimized)
                {
                    Hide();
                    trayIcon.ShowBalloonTip(2000, "LAN Monitor", "Still running in the background.", ToolTipIcon.Info);
                }
            };

            FormClosing += (_, _) =>
            {
                _scanCts?.Cancel();
                _portScanDetector.StopListening();
                trayIcon.Visible = false;
            };
        }

        // ── Scan ──────────────────────────────────────────────────────────────

        private async void scanButton_Click(object sender, EventArgs e)
        {
            if (interfaceCombo.SelectedItem is not ICaptureDevice selectedDevice)
                return;

            if (_scanCts != null)
            {
                _scanCts.Cancel();
                scanButton.Text = "Scan";
                SetStatus("Scan cancelled.");
                return;
            }

            _scanCts        = new CancellationTokenSource();
            scanButton.Text = "Cancel";
            deviceGrid.Rows.Clear();
            SetStatus("Scanning...");

            _portScanDetector.StartListening(selectedDevice);

            try
            {
                var devices = await _scanner.ScanAsync(selectedDevice, _scanCts.Token);

                foreach (var device in devices)
                {
                    _spoofDetector.Inspect(device);
                    RaiseNewDeviceAlertIfNeeded(device);
                    AddDeviceRow(device);
                }

                SetStatus($"Scan complete — {devices.Count} device(s) found.");
            }
            catch (OperationCanceledException)
            {
                SetStatus("Scan cancelled.");
            }
            catch (Exception ex)
            {
                SetStatus($"Scan error: {ex.Message}", error: true);
            }
            finally
            {
                _scanCts.Dispose();
                _scanCts        = null;
                scanButton.Text = "Scan";
            }
        }

        // ── Device Rows ───────────────────────────────────────────────────────

        private void AddDeviceRow(NetworkDevice device)
        {
            var row = new DataGridViewRow();
            row.CreateCells(deviceGrid,
                device.IsOnline ? "🟢" : "🔴",
                device.IpAddress,
                device.MacAddress,
                device.Hostname ?? "—",
                device.FirstSeen.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                device.LastSeen.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
            );
            row.Tag = device;
            deviceGrid.Rows.Add(row);
        }

        // ── Alert Handling ────────────────────────────────────────────────────

        private void OnAlertRaised(object? sender, Alert alert)
        {
            if (InvokeRequired)
            {
                Invoke(() => OnAlertRaised(sender, alert));
                return;
            }

            AddAlertRow(alert);
            UpdateAlertsTabLabel();

            if (alert.Severity == AlertSeverity.Critical)
            {
                trayIcon.ShowBalloonTip(
                    4000,
                    "⚠ Critical Alert",
                    alert.Message,
                    ToolTipIcon.Warning
                );
            }
        }

        private void AddAlertRow(Alert alert)
        {
            var row = new DataGridViewRow();
            row.CreateCells(alertGrid,
                alert.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                alert.Severity.ToString(),
                alert.Type.ToString(),
                alert.Message,
                alert.IpAddress ?? "—"
            );

            row.DefaultCellStyle.BackColor = alert.Severity switch
            {
                AlertSeverity.Critical => Color.FromArgb(255, 220, 220),
                AlertSeverity.Warning  => Color.FromArgb(255, 245, 210),
                _                      => SystemColors.Window
            };

            row.Tag = alert;
            alertGrid.Rows.Insert(0, row);
        }

        private void RaiseNewDeviceAlertIfNeeded(NetworkDevice device)
        {
            if (!device.IsKnown)
                _alertService.Raise(Alert.NewDevice(device));
        }

        private void ackAllButton_Click(object sender, EventArgs e)
        {
            _alertService.AcknowledgeAll();

            foreach (DataGridViewRow row in alertGrid.Rows)
                row.DefaultCellStyle.ForeColor = SystemColors.GrayText;

            UpdateAlertsTabLabel();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            _alertService.Clear();
            alertGrid.Rows.Clear();
            UpdateAlertsTabLabel();
        }

        private void trayIcon_DoubleClick(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }

        private void trayOpenMenuItem_Click(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
        }

        private void trayExitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private void SetStatus(string message, bool error = false)
        {
            statusLabel.Text      = message;
            statusLabel.ForeColor = error ? Color.Red : SystemColors.GrayText;
        }

        private void UpdateAlertsTabLabel()
        {
            var unacked = _alertService.GetUnacknowledged().Count;
            alertsTab.Text = unacked > 0 ? $"Alerts ({unacked})" : "Alerts";
        }
    }
}
