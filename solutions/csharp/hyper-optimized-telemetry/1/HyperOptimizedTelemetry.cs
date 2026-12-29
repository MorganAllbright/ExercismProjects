public static class TelemetryBuffer
{
    private enum PrefixByte : byte
    {
        UShort = 2,
        Short = 256-2,
        UInt = 4,
        Int = 256-4,
        ULong = 8,
        Long = 256-8
    }
    
    public static byte[] ToBuffer(long reading)
    {
        (PrefixByte prefix, byte[] payload) outValue;
        switch (reading)
        {
            case >= ushort.MinValue and <= ushort.MaxValue:
                outValue = (PrefixByte.UShort, BitConverter.GetBytes((ushort)reading));
                break;
            case >= short.MinValue and <= short.MaxValue:
                outValue = (PrefixByte.Short, BitConverter.GetBytes((short)reading));
                break;
            case >= int.MinValue and <= int.MaxValue:
                outValue = (PrefixByte.Int, BitConverter.GetBytes((int)reading));
                break;
            case >= uint.MinValue and <= uint.MaxValue:
                outValue = (PrefixByte.UInt, BitConverter.GetBytes((uint)reading));
                break;
            default:
                outValue = (PrefixByte.Long, BitConverter.GetBytes(reading));
                break;
        }
        
        var buffer = new byte [9];
        buffer[0] = (byte)outValue.prefix;
        outValue.payload.CopyTo(buffer, 1);
        return buffer;
    }

    public static long FromBuffer(byte[] buffer)
    {
        switch (buffer[0])
        {
            case 2:
                return BitConverter.ToUInt16(buffer, 1);
            case 256-2:
                return BitConverter.ToInt16(buffer, 1);
            case 4:
                return BitConverter.ToUInt32(buffer, 1);
            case 256-4:
                return BitConverter.ToInt32(buffer, 1);

            case 256-8:
                return BitConverter.ToInt64(buffer, 1);
            default:
                return 0;
                
        }
    }
}
