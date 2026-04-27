using Esp32ComApp.Domain;
using Esp32ComApp.Domain.DataTransferObjects;
using Esp32ComApp.UI;
using Moq;
using Xunit;

namespace Esp32ComApp.Tests;

public class Esp32ComAppTests
{
    [Fact]
    public void TestHelo()
    {
        var esp32SerialManager = new SerialPortManager();
        esp32SerialManager.EnqueueRx(new Frame
        {
            CommId = 0x00,
            ControlCode = 0x00,
            Payload = [0x00, 0x00, 0x00, 0x00, 0x00, 0x00]
        });
    }
}