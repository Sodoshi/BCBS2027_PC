namespace Esp32ComApp.Domain.DataTransferObjects;

public class Frame
{
    public byte CommId { get; init; }
    public byte ControlCode { get; init; }
    public byte[] Payload { get; init; } = Array.Empty<byte>();
}