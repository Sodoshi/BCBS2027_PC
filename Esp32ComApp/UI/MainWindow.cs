using Esp32ComApp.Domain.Enums;
using System.Runtime.InteropServices;
using Esp32ComApp.Domain.DataTransferObjects;
using Timer = System.Windows.Forms.Timer;
namespace Esp32ComApp.UI;

public partial class MainWindow : Form
{
    private readonly Color _activeColor = Color.LightGreen;
    private readonly Color _openColor = Color.DarkGreen;
    private readonly Color _closedColor = Color.DarkOrange;
    private readonly Color _inactiveColor = Color.DarkRed;
    [DllImport("USER32")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wp, int lp);
    private const int WM_CHANGEUISTATE = 0x0127;
    private const int UIS_CLEAR = 2;
    private const int UISF_HIDEFOCUS = 0x1;
    private const int UISF_HIDEACCEL = 0x2;
    private readonly Timer _shutdownTimer;
    private readonly SerialPortManager _manager;
    public MainWindow(SerialPortManager manager)
    {
        InitializeComponent();
        _manager = manager;
        UpdateStatus(ConnectionState.Unavailable);
        _shutdownTimer = new Timer
        {
            Interval = 2000,
            Enabled = false
        };
        _shutdownTimer.Tick += (_, _) =>
        {
            Application.Exit(); 
        };
        SetupEvents();
        _manager.Start(Handle);
    }
    private void SetupEvents()
    {
        _manager.StateChanged += (_, state) => InvokeIfRequired(() => UpdateStatus(state));
        _manager.PortNameChanged += (_, name) => InvokeIfRequired(() => lSerialPort.Text = $@"{name ?? string.Empty}");
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == DeviceNotifications.WM_DEVICECHANGE && _manager.HandleDeviceChange(m.WParam.ToInt32(), m.LParam))
        {
            return;
        }
        base.WndProc(ref m);
    }
    private void UpdateStatus(ConnectionState state)
    {
        lSerialPortStatus.BackColor = state switch
        {
            ConnectionState.Active => _activeColor,
            ConnectionState.Open => _openColor,
            ConnectionState.Closed => _closedColor,
            _ => _inactiveColor
        };
        bTest.Enabled = state == ConnectionState.Active;
    }
    private void InvokeIfRequired(Action action)
    {
        if (InvokeRequired)
        {
            Invoke(action);
        }
        else
        {
            action();
        }
    }
    private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
    {
    }
    private void MainWindow_Load(object sender, EventArgs e)
    {
    }
    private void MainWindow_Shown(object sender, EventArgs e)
    {
        bClose.Focus();
        SendMessage(Handle, WM_CHANGEUISTATE, UIS_CLEAR | ((UISF_HIDEACCEL | UISF_HIDEFOCUS) << 16), 0);
    }
    private void Close_Click(object sender, EventArgs e)
    {
        bTest.Enabled = false;
        bClose.Enabled = false;
        _manager.Stop();
        _shutdownTimer.Enabled = true;
    }
    private void bTest_Click(object sender, EventArgs e)
    {
        _manager.EnqueueTx(new Frame { CommId = 0x01, ControlCode = 0x81, Payload = [0x01]});
    }
}