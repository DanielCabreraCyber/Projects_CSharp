public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading){
    var buffer = new byte[9];
    byte prefix;
    byte[] bytes;

    if (reading >= 0 && reading <= ushort.MaxValue)
    {
        prefix = 0x02;
        bytes = BitConverter.GetBytes((ushort)reading);
    }
    else if (reading >= short.MinValue && reading < 0)
    {
        prefix = 0xfe;
        bytes = BitConverter.GetBytes((short)reading);
    }
    else if (reading >= int.MinValue && reading <= int.MaxValue)
    {
        prefix = 0xfc;
        bytes = BitConverter.GetBytes((int)reading);
    }
    else if (reading >= 0 && reading <= uint.MaxValue)
    {
        prefix = 0x04;
        bytes = BitConverter.GetBytes((uint)reading);
    }
    else
    {
        prefix = 0xf8;
        bytes = BitConverter.GetBytes(reading);
    }

    buffer[0] = prefix;
    Array.Copy(bytes, 0, buffer, 1, bytes.Length);
    return buffer;
}

    public static long FromBuffer(byte[] buffer) => buffer[0] switch
    {
        0x02 => BitConverter.ToUInt16(buffer, 1),
        0xfe => BitConverter.ToInt16(buffer, 1),
        0x04 => BitConverter.ToUInt32(buffer, 1),
        0xfc => BitConverter.ToInt32(buffer, 1),
        0x08 => (long)BitConverter.ToUInt64(buffer, 1),
        0xf8 => BitConverter.ToInt64(buffer, 1),
        _ => 0
    };
}
