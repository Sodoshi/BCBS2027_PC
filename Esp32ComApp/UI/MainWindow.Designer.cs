namespace Esp32ComApp.UI;

partial class MainWindow
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
        pForm = new TableLayoutPanel();
        hubLayout = new TableLayoutPanel();
        lSerialPort = new Label();
        lSerialPortStatus = new Label();
        lHubStatus = new Label();
        lHubDeviceSerialNumber = new Label();
        buttonLayout = new TableLayoutPanel();
        bTest = new Button();
        bClose = new Button();
        TabPanel = new Panel();
        SensorPanel = new Panel();
        pForm.SuspendLayout();
        hubLayout.SuspendLayout();
        buttonLayout.SuspendLayout();
        TabPanel.SuspendLayout();
        SuspendLayout();
        // 
        // pForm
        // 
        pForm.ColumnCount = 1;
        pForm.ColumnStyles.Add(new ColumnStyle());
        pForm.Controls.Add(hubLayout, 0, 0);
        pForm.Controls.Add(buttonLayout, 0, 2);
        pForm.Controls.Add(TabPanel, 0, 1);
        pForm.Dock = DockStyle.Fill;
        pForm.Location = new Point(0, 0);
        pForm.Name = "pForm";
        pForm.RowCount = 1;
        pForm.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
        pForm.RowStyles.Add(new RowStyle(SizeType.Percent, 72.5F));
        pForm.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        pForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        pForm.Size = new Size(800, 480);
        pForm.TabIndex = 13;
        // 
        // hubLayout
        // 
        hubLayout.ColumnCount = 4;
        hubLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
        hubLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        hubLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8F));
        hubLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        hubLayout.Controls.Add(lSerialPort, 3, 0);
        hubLayout.Controls.Add(lSerialPortStatus, 2, 0);
        hubLayout.Controls.Add(lHubStatus, 0, 0);
        hubLayout.Controls.Add(lHubDeviceSerialNumber, 1, 0);
        hubLayout.Dock = DockStyle.Fill;
        hubLayout.Location = new Point(3, 3);
        hubLayout.Name = "hubLayout";
        hubLayout.RowCount = 1;
        hubLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        hubLayout.Size = new Size(794, 54);
        hubLayout.TabIndex = 2;
        // 
        // lSerialPort
        // 
        lSerialPort.BorderStyle = BorderStyle.FixedSingle;
        lSerialPort.Dock = DockStyle.Fill;
        lSerialPort.Font = new Font("Segoe UI", 28F);
        lSerialPort.ForeColor = Color.Black;
        lSerialPort.Location = new Point(462, 0);
        lSerialPort.Name = "lSerialPort";
        lSerialPort.Size = new Size(329, 54);
        lSerialPort.TabIndex = 19;
        lSerialPort.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lSerialPortStatus
        // 
        lSerialPortStatus.BackColor = Color.DarkRed;
        lSerialPortStatus.Dock = DockStyle.Fill;
        lSerialPortStatus.Location = new Point(399, 0);
        lSerialPortStatus.Name = "lSerialPortStatus";
        lSerialPortStatus.Size = new Size(57, 54);
        lSerialPortStatus.TabIndex = 18;
        // 
        // lHubStatus
        // 
        lHubStatus.BackColor = Color.DarkRed;
        lHubStatus.Dock = DockStyle.Fill;
        lHubStatus.Location = new Point(3, 0);
        lHubStatus.Name = "lHubStatus";
        lHubStatus.Size = new Size(57, 54);
        lHubStatus.TabIndex = 17;
        // 
        // lHubDeviceSerialNumber
        // 
        lHubDeviceSerialNumber.BorderStyle = BorderStyle.FixedSingle;
        lHubDeviceSerialNumber.Dock = DockStyle.Fill;
        lHubDeviceSerialNumber.Font = new Font("Segoe UI", 28F);
        lHubDeviceSerialNumber.ForeColor = Color.Black;
        lHubDeviceSerialNumber.Location = new Point(66, 0);
        lHubDeviceSerialNumber.Name = "lHubDeviceSerialNumber";
        lHubDeviceSerialNumber.Size = new Size(327, 54);
        lHubDeviceSerialNumber.TabIndex = 16;
        lHubDeviceSerialNumber.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // buttonLayout
        // 
        buttonLayout.ColumnCount = 4;
        buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonLayout.Controls.Add(bTest, 0, 0);
        buttonLayout.Controls.Add(bClose, 3, 0);
        buttonLayout.Dock = DockStyle.Fill;
        buttonLayout.Location = new Point(3, 411);
        buttonLayout.Name = "buttonLayout";
        buttonLayout.RowCount = 1;
        buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        buttonLayout.Size = new Size(794, 66);
        buttonLayout.TabIndex = 5;
        // 
        // bTest
        // 
        bTest.AutoSize = true;
        bTest.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        bTest.BackColor = Color.White;
        bTest.Dock = DockStyle.Fill;
        bTest.Font = new Font("Segoe UI", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        bTest.Location = new Point(3, 3);
        bTest.Name = "bTest";
        bTest.Size = new Size(192, 60);
        bTest.TabIndex = 5;
        bTest.Text = "Test";
        bTest.UseVisualStyleBackColor = false;
        bTest.Click += bTest_Click;
        // 
        // bClose
        // 
        bClose.AutoSize = true;
        bClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        bClose.BackColor = Color.White;
        bClose.Dock = DockStyle.Fill;
        bClose.Font = new Font("Segoe UI", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
        bClose.Location = new Point(597, 3);
        bClose.Name = "bClose";
        bClose.Size = new Size(194, 60);
        bClose.TabIndex = 4;
        bClose.Text = "Close";
        bClose.UseVisualStyleBackColor = false;
        bClose.Click += Close_Click;
        // 
        // TabPanel
        // 
        TabPanel.Controls.Add(SensorPanel);
        TabPanel.Dock = DockStyle.Fill;
        TabPanel.Location = new Point(3, 63);
        TabPanel.Name = "TabPanel";
        TabPanel.Size = new Size(794, 342);
        TabPanel.TabIndex = 7;
        // 
        // SensorPanel
        // 
        SensorPanel.BackColor = Color.White;
        SensorPanel.Dock = DockStyle.Fill;
        SensorPanel.Location = new Point(0, 0);
        SensorPanel.Name = "SensorPanel";
        SensorPanel.Size = new Size(794, 342);
        SensorPanel.TabIndex = 6;
        // 
        // MainWindow
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        BackColor = Color.White;
        ClientSize = new Size(800, 480);
        Controls.Add(pForm);
        FormBorderStyle = FormBorderStyle.None;
        Icon = (Icon)resources.GetObject("$this.Icon");
        Margin = new Padding(3, 2, 3, 2);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MainWindow";
        StartPosition = FormStartPosition.Manual;
        Text = "Esp32ComApp";
        FormClosing += MainWindow_FormClosing;
        Load += MainWindow_Load;
        Shown += MainWindow_Shown;
        pForm.ResumeLayout(false);
        hubLayout.ResumeLayout(false);
        buttonLayout.ResumeLayout(false);
        buttonLayout.PerformLayout();
        TabPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
    private TableLayoutPanel pForm;
    private TableLayoutPanel hubLayout;
    private Label lHubStatus;
    private Label lHubDeviceSerialNumber;
    private TableLayoutPanel buttonLayout;
    private Button bClose;
    private Label lSerialPort;
    private Label lSerialPortStatus;
    private Panel TabPanel;
    private Panel SensorPanel;
    private Button bTest;
}
