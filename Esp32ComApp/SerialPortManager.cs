using Esp32ComApp.Domain.DataTransferObjects;
using Esp32ComApp.Domain.Enums;
using System.IO.Ports;
using System.Management;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Log = Serilog.Log;

namespace Esp32ComApp;

public class SerialPortManager
{
    private readonly Guid UsbCdcGuid = new("86e0d1e0-8089-11d0-9ce4-08003e301f73");
    private IntPtr _devNotifyHandle = IntPtr.Zero;
    private SerialPort? _serialPort;
    private nint _windowHandle = IntPtr.Zero;
    private readonly Channel<Frame> _rxChannel = Channel.CreateBounded<Frame>(10);
    private readonly Channel<Frame> _txChannel = Channel.CreateBounded<Frame>(10);
    private CancellationTokenSource _cts = new();
    private volatile ConnectionState _state = ConnectionState.Unavailable;
    private volatile bool _active;
    private int _helloCount;
    private string _currentPort = string.Empty;
    private volatile bool _isAttached;
    private int _parseStatus;
    private readonly List<byte> _payload = [];
    private int _payloadLength;
    private byte _commId;
    private byte _controlCode;
    private const int HELO_FRAMES_TO_IGNORE = 1; // Wait for N+1 Hellos before responding

    public event EventHandler<ConnectionState>? StateChanged;
    public event EventHandler<string?>? PortNameChanged;

    public void EnqueueRx(Frame frame)
    {
        _rxChannel.Writer.TryWrite(frame);
    }
    public void EnqueueTx(Frame frame)
    {
        _txChannel.Writer.TryWrite(frame);
    }
    public bool HandleDeviceChange(int eventType, IntPtr lParam)
    {
        if (eventType != DeviceNotifications.DBT_DEVICEARRIVAL &&
            eventType != DeviceNotifications.DBT_DEVICEREMOVECOMPLETE)
        {
            return false;
        }
        var hdr = Marshal.PtrToStructure<DeviceNotifications.DEV_BROADCAST_HDR>(lParam);
        if (hdr.dbch_devicetype != DeviceNotifications.DBT_DEVTYP_DEVICEINTERFACE)
        {
            return false;
        }
        Task.Delay(300).ContinueWith(_ =>
        {
            if (eventType == DeviceNotifications.DBT_DEVICEREMOVECOMPLETE)
            {
                _isAttached = false;
                ClosePort();
            }
            else
            {
                _isAttached = true;
                AttemptConnect();
            }
        }, TaskScheduler.Default);
        return true;
    }
    public void Start(nint windowHandle)
    {
        _windowHandle = windowHandle;
        _cts = new CancellationTokenSource();
        RegisterUsbNotifications();
        Task.Run(ProcessRxQueue, _cts.Token);
        Task.Run(ProcessTxQueue, _cts.Token);
        SetState(ConnectionState.Unavailable);
        AttemptConnect();
    }
    public void Stop()
    {
        _cts.Cancel();
        ClosePort();
        UnregisterUsbNotifications();
    }
    private void SetState(ConnectionState state)
    {
        if (_state == state)
        {
            return;
        }
        _state = state;
        StateChanged?.Invoke(this, state);
    }
    private void SetPortName(string name)
    {
        if (_currentPort == name)
        {
            return;
        }
        _currentPort = name;
        PortNameChanged?.Invoke(this, name);
    }
    private void AttemptConnect()
    {
        if (_cts.IsCancellationRequested || (_state == ConnectionState.Open && _helloCount > 0))
        {
            return;
        }

        using var searcher = new ManagementObjectSearcher(
            "SELECT Name, PNPDeviceID FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'");
            
        foreach (var obj in searcher.Get())
        {
            var name = obj["Name"]?.ToString() ?? string.Empty;
            var pnpId = obj["PNPDeviceID"]?.ToString() ?? string.Empty;

            // Validate ESP32-S3 USB CDC (Espressif VID: 303A) or common dev boards
            var isEsp32 = pnpId.Contains("VID_303A", StringComparison.OrdinalIgnoreCase) ||
                          name.Contains("ESP32", StringComparison.OrdinalIgnoreCase) ||
                          name.Contains("USB JTAG/serial debug unit", StringComparison.OrdinalIgnoreCase);

            if (!isEsp32)
            {
                continue;
            }
            var match = Regex.Match(name, @"\((COM\d+)\)");
            if (!match.Success)
            {
                continue;
            }
            var comPort = match.Groups[1].Value;
            if (comPort == _currentPort)
            {
                continue;
            }
            SetState(ConnectionState.Closed);
            OpenPort(comPort);
            return;
        }
        if (_state != ConnectionState.Unavailable && _serialPort?.IsOpen == false)
        {
            SetState(ConnectionState.Unavailable);
        }
    }
    private void OpenPort(string portName)
    {
        ClosePort();
        try
        {
            _serialPort = new SerialPort(portName, 115200, Parity.None, 8, StopBits.One)
            {
                ReadTimeout = 1000,
                WriteTimeout = 1000,
                DtrEnable = true,
                RtsEnable = true
            };
            _serialPort.Open();
            _active = false;
            _helloCount = 0;
            SetPortName(portName);
            SetState(ConnectionState.Open);
            Task.Run(ReadSerialLoop, _cts.Token);
        }
        catch
        {
            SetState(ConnectionState.Unavailable);
            SetPortName(string.Empty);
        }
    }
    private void ClosePort()
    {
        try
        {
            _serialPort?.Close();
            _serialPort?.Dispose();
        }
        catch { /* Ignore */ }
        _serialPort = null;
        _active = false;
        _helloCount = 0;
        SetState(_isAttached ? ConnectionState.Closed : ConnectionState.Unavailable);
        SetPortName(string.Empty);
    }
    private void Feed(ReadOnlySpan<byte> data)
    {
        foreach (var b in data)
        {
            switch (_parseStatus)
            {
                case 0:
                {
                    if (b == 0xAA)
                    {
                        _commId = 0x00;
                        _payload.Clear();
                        _parseStatus = 1;
                    }
                    continue;
                }
                case 1:
                    _commId = b;
                    _parseStatus = 2;
                    continue;
                case 2:
                    _controlCode = b;
                    _payloadLength = _controlCode switch
                    {
                        0x00 => 6,
                        0x02 => 1,
                        _ => 0
                    };
                    _parseStatus = 3;
                    continue;
                default:
                    if (_payloadLength > 0)
                    {
                        _payload.Add(b);
                        _payloadLength--;
                        continue;
                    }
                    if (b == 0xBB)
                    {
                        var frame = new Frame { CommId = _commId , ControlCode = _controlCode, Payload = _payload.ToArray() };
                        EnqueueRx(frame);
                    }
                    _parseStatus = 0;
                    _payload.Clear();
                    break;
            }
        }
    }
    private async Task ReadSerialLoop()
    {
        var buffer = new byte[4096];
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                var read = await _serialPort!.BaseStream.ReadAsync(buffer, _cts.Token);
                if (read <= 0)
                {
                    continue;
                }
                Feed(buffer.AsSpan(0, read));
            }
            catch (OperationCanceledException) { break; }
            catch (Exception) { await Task.Delay(50, _cts.Token); }
        }
    }
    private async Task ProcessRxQueue()
    {
        await foreach (var frame in _rxChannel.Reader.ReadAllAsync(_cts.Token))
        {
            if(!_active)
            {
                switch (frame)
                {
                    case {ControlCode: 0x00, Payload.Length: 6}:
                    {
                        Log.Information("Received HELO");
                        if (Volatile.Read(ref _helloCount) < HELO_FRAMES_TO_IGNORE + 1)
                        {
                            Interlocked.Increment(ref _helloCount);
                        }
                        if (Volatile.Read(ref _helloCount) > HELO_FRAMES_TO_IGNORE)
                        {
                            Log.Information("Sending ID");
                            EnqueueTx(new Frame
                            {
                                CommId = 0x01,
                                ControlCode = 0x80
                            });
                        }
                        break;
                    }
                    case { ControlCode: 0x01, Payload.Length: 0 }:
                        Log.Information("Received alive");
                        _active = true;
                        SetState(ConnectionState.Active);
                        break;
                }
                continue;
            }
            switch (frame)
            {
                case { ControlCode: 0x01, Payload.Length: 0 }:
                {
                    Log.Information("Received alive");
                    break;
                }
                case { ControlCode: 0x02, Payload.Length: 1 }:
                {
                    Log.Information("Received test response: [" + Convert.ToHexString([frame.Payload[0]]) + "]");
                    break;
                }
                default:
                    Log.Information("Unknown response: [" + Convert.ToHexString([frame.ControlCode]) + "]");
                    break;
            }
        }
    }
    private async Task ProcessTxQueue()
    {
        await foreach (var frame in _txChannel.Reader.ReadAllAsync(_cts.Token))
        {
            if (_cts.IsCancellationRequested)
            {
                break;
            }
            if (_serialPort?.IsOpen != true)
            {
                continue;
            }
            try
            {
                var data = new List<byte>(frame.Payload.Length + 4) { 0xAA, frame.CommId, frame.ControlCode };
                data.AddRange(frame.Payload);
                data.Add(0xBB);
                await Task.Run(() =>
                {
                    try
                    {
                        // Synchronous write is more reliable for USB-CDC on Windows
                        _serialPort?.Write(data.ToArray(), 0, data.Count);
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        Log.Debug(ex, "Write failed");
                        // Optionally mark connection as unhealthy
                    }
                }, _cts.Token);
            }
            catch { /* Log or ignore write failures */ }
        }
    }
    private void RegisterUsbNotifications()
    {
        if (_windowHandle == IntPtr.Zero)
        {
            return;
        }
        var dbi = new DeviceNotifications.DEV_BROADCAST_DEVICEINTERFACE
        {
            dbcc_size = Marshal.SizeOf<DeviceNotifications.DEV_BROADCAST_DEVICEINTERFACE>(),
            dbcc_devicetype = DeviceNotifications.DBT_DEVTYP_DEVICEINTERFACE,
            dbcc_classguid = UsbCdcGuid.ToByteArray()
        };
        var buffer = Marshal.AllocHGlobal(dbi.dbcc_size);
        try
        {
            Marshal.StructureToPtr(dbi, buffer, false);
            _devNotifyHandle = DeviceNotifications.RegisterDeviceNotification(
                _windowHandle, buffer, DeviceNotifications.DEVICE_NOTIFY_WINDOW_HANDLE);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }
    private void UnregisterUsbNotifications()
    {
        if (_devNotifyHandle == IntPtr.Zero)
        {
            return;
        }
        DeviceNotifications.UnregisterDeviceNotification(_devNotifyHandle);
        _devNotifyHandle = IntPtr.Zero;
    }
}