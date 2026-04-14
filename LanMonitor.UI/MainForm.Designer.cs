namespace LanMonitor.UI.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel            toolbarPanel;
        private Label            interfaceLabel;
        private ComboBox         interfaceCombo;
        private Button           scanButton;
        private Label            statusLabel;
        private TabControl       tabControl;
        private TabPage          devicesTab;
        private TabPage          alertsTab;
        private DataGridView     deviceGrid;
        private DataGridView     alertGrid;
        private Panel            alertButtonPanel;
        private Button           ackAllButton;
        private Button           clearButton;
        private NotifyIcon       trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem trayOpenMenuItem;
        private ToolStripMenuItem trayExitMenuItem;

        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colIp;
        private DataGridViewTextBoxColumn colMac;
        private DataGridViewTextBoxColumn colHostname;
        private DataGridViewTextBoxColumn colFirstSeen;
        private DataGridViewTextBoxColumn colLastSeen;

        private DataGridViewTextBoxColumn colAlertTime;
        private DataGridViewTextBoxColumn colAlertSeverity;
        private DataGridViewTextBoxColumn colAlertType;
        private DataGridViewTextBoxColumn colAlertMessage;
        private DataGridViewTextBoxColumn colAlertIp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            trayMenu          = new ContextMenuStrip(components);
            trayOpenMenuItem  = new ToolStripMenuItem();
            trayExitMenuItem  = new ToolStripMenuItem();
            trayIcon          = new NotifyIcon(components);

            trayOpenMenuItem.Text   = "Open";
            trayOpenMenuItem.Click += trayOpenMenuItem_Click;

            trayExitMenuItem.Text   = "Exit";
            trayExitMenuItem.Click += trayExitMenuItem_Click;

            trayMenu.Items.AddRange(new ToolStripItem[] { trayOpenMenuItem, trayExitMenuItem });

            trayIcon.Text               = "LAN Monitor";
            trayIcon.Icon               = SystemIcons.Shield;
            trayIcon.ContextMenuStrip   = trayMenu;
            trayIcon.Visible            = true;
            trayIcon.DoubleClick       += trayIcon_DoubleClick;

            toolbarPanel   = new Panel();
            interfaceLabel = new Label();
            interfaceCombo = new ComboBox();
            scanButton     = new Button();
            statusLabel    = new Label();

            toolbarPanel.SuspendLayout();

            toolbarPanel.Dock    = DockStyle.Top;
            toolbarPanel.Height  = 48;
            toolbarPanel.Padding = new Padding(8, 0, 8, 0);

            interfaceLabel.AutoSize  = true;
            interfaceLabel.Text      = "Interface:";
            interfaceLabel.Location  = new Point(8, 15);

            interfaceCombo.Location      = new Point(76, 11);
            interfaceCombo.Size          = new Size(340, 23);
            interfaceCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            interfaceCombo.Anchor        = AnchorStyles.Top | AnchorStyles.Left;

            scanButton.Text     = "Scan";
            scanButton.Location = new Point(426, 10);
            scanButton.Size     = new Size(90, 26);
            scanButton.Anchor   = AnchorStyles.Top | AnchorStyles.Left;
            scanButton.Click   += scanButton_Click;

            statusLabel.AutoSize  = true;
            statusLabel.Location  = new Point(528, 15);
            statusLabel.Text      = "Ready";
            statusLabel.ForeColor = SystemColors.GrayText;

            toolbarPanel.Controls.AddRange(new Control[]
            {
                interfaceLabel, interfaceCombo, scanButton, statusLabel
            });
            toolbarPanel.ResumeLayout(false);
            colStatus    = MakeColumn("",          60,  center: true);
            colIp        = MakeColumn("IP Address",130);
            colMac       = MakeColumn("MAC",       160);
            colHostname  = MakeColumn("Hostname",  200);
            colFirstSeen = MakeColumn("First Seen",150);
            colLastSeen  = MakeColumn("Last Seen", 150);
            deviceGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)deviceGrid).BeginInit();

            deviceGrid.Dock                  = DockStyle.Fill;
            deviceGrid.AutoGenerateColumns   = false;
            deviceGrid.ReadOnly              = true;
            deviceGrid.AllowUserToAddRows    = false;
            deviceGrid.AllowUserToDeleteRows = false;
            deviceGrid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            deviceGrid.RowHeadersVisible     = false;
            deviceGrid.BackgroundColor       = SystemColors.Window;
            deviceGrid.BorderStyle           = BorderStyle.None;
            deviceGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            deviceGrid.Columns.AddRange(colStatus, colIp, colMac, colHostname, colFirstSeen, colLastSeen);

            ((System.ComponentModel.ISupportInitialize)deviceGrid).EndInit();

            colAlertTime     = MakeColumn("Time",     160);
            colAlertSeverity = MakeColumn("Severity",  90, center: true);
            colAlertType     = MakeColumn("Type",      180);
            colAlertMessage  = MakeColumn("Message",   400);
            colAlertIp       = MakeColumn("IP",        130);

            alertGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)alertGrid).BeginInit();

            alertGrid.Dock                  = DockStyle.Fill;
            alertGrid.AutoGenerateColumns   = false;
            alertGrid.ReadOnly              = true;
            alertGrid.AllowUserToAddRows    = false;
            alertGrid.AllowUserToDeleteRows = false;
            alertGrid.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            alertGrid.RowHeadersVisible     = false;
            alertGrid.BackgroundColor       = SystemColors.Window;
            alertGrid.BorderStyle           = BorderStyle.None;
            alertGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            alertGrid.Columns.AddRange(colAlertTime, colAlertSeverity, colAlertType, colAlertMessage, colAlertIp);

            ((System.ComponentModel.ISupportInitialize)alertGrid).EndInit();

            alertButtonPanel = new Panel();
            ackAllButton     = new Button();
            clearButton      = new Button();

            alertButtonPanel.Dock   = DockStyle.Bottom;
            alertButtonPanel.Height = 42;

            ackAllButton.Text     = "Acknowledge All";
            ackAllButton.Location = new Point(0, 8);
            ackAllButton.Size     = new Size(140, 26);
            ackAllButton.Click   += ackAllButton_Click;

            clearButton.Text     = "Clear All";
            clearButton.Location = new Point(148, 8);
            clearButton.Size     = new Size(90, 26);
            clearButton.Click   += clearButton_Click;

            alertButtonPanel.Controls.AddRange(new Control[] { ackAllButton, clearButton });

            devicesTab = new TabPage();
            alertsTab  = new TabPage();
            tabControl = new TabControl();

            devicesTab.SuspendLayout();
            alertsTab.SuspendLayout();
            tabControl.SuspendLayout();

            devicesTab.Text    = "Devices";
            devicesTab.Padding = new Padding(4);
            devicesTab.Controls.Add(deviceGrid);

            alertsTab.Text    = "Alerts";
            alertsTab.Padding = new Padding(4);
            alertsTab.Controls.Add(alertGrid);
            alertsTab.Controls.Add(alertButtonPanel);

            tabControl.Dock = DockStyle.Fill;
            tabControl.TabPages.AddRange(new TabPage[] { devicesTab, alertsTab });

            devicesTab.ResumeLayout(false);
            alertsTab.ResumeLayout(false);
            tabControl.ResumeLayout(false);

            SuspendLayout();

            Text          = "LAN Monitor";
            MinimumSize   = new Size(900, 600);
            Size          = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(tabControl);
            Controls.Add(toolbarPanel);

            ResumeLayout(false);
        }

        private static DataGridViewTextBoxColumn MakeColumn(string header, int width, bool center = false)
        {
            return new DataGridViewTextBoxColumn
            {
                HeaderText       = header,
                Width            = width,
                DefaultCellStyle = { Alignment = center
                    ? DataGridViewContentAlignment.MiddleCenter
                    : DataGridViewContentAlignment.MiddleLeft }
            };
        }
    }
}
