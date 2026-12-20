namespace Sally7.Tests.Protocol;

public class BuildWriteRequestTests
{
    // Header (17) + function code and item count (2) + request item (12) + data item header (4) + value (1)
    private const int SingleByteWriteRequestLength = 36;

    private static DataBlockDataItem<byte> CreateByteItem(int startByte, byte value)
    {
        return new DataBlockDataItem<byte>(1, startByte) { Value = value };
    }

    [Fact]
    public void BuildWriteRequest_OddLengthLastItem_IsNotPadded()
    {
        var buffer = new byte[256];
        buffer.AsSpan().Fill(0xA5);

        var length = S7ConnectionHelpers.BuildWriteRequest(buffer, new IDataItem[] { CreateByteItem(0, 0xAB) });

        length.ShouldBe(SingleByteWriteRequestLength);
        buffer.AsSpan(length - 5, 5).ToArray().ShouldBe(new byte[] { 0x00, 0x04, 0x00, 0x08, 0xAB });
        buffer[length].ShouldBe((byte) 0xA5); // Nothing written past the end of the request
    }

    [Fact]
    public void BuildWriteRequest_OddLengthLastItem_FitsExactlySizedBuffer()
    {
        var buffer = new byte[SingleByteWriteRequestLength];

        var length = S7ConnectionHelpers.BuildWriteRequest(buffer, new IDataItem[] { CreateByteItem(0, 0xAB) });

        length.ShouldBe(SingleByteWriteRequestLength);
    }

    [Fact]
    public void BuildWriteRequest_OddLengthItems_ZeroesPaddingBetweenItems()
    {
        var buffer = new byte[256];
        buffer.AsSpan().Fill(0xA5);

        var length = S7ConnectionHelpers.BuildWriteRequest(buffer,
            new IDataItem[] { CreateByteItem(0, 0xAB), CreateByteItem(1, 0xCD) });

        // Header (17) + function code and item count (2) + 2 request items (24) + padded first item (6) + last item (5)
        length.ShouldBe(54);
        buffer.AsSpan(length - 11, 11).ToArray().ShouldBe(
            new byte[] { 0x00, 0x04, 0x00, 0x08, 0xAB, 0x00, 0x00, 0x04, 0x00, 0x08, 0xCD });
        buffer[length].ShouldBe((byte) 0xA5);
    }
}
