// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.


namespace SynDev.Endstack.Lexer;

public class EndstackStream(List<byte> data) : IDisposable
{
    private List<byte> data { get; } = data;

    private bool disposed;

    public int ReaderIndex { get; private set; }

    public int WriterIndex { get; private set; }

    public bool EOF => ReaderIndex >= Length;

    public int Length => data.Count;

    public bool CanRead(int count)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (count < 0) return false;
        return Length - ReaderIndex >= count;
    }

    public void SkipBytes(int count)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (count <= 0) return;
        ReaderIndex += Math.Clamp(count, 0, Length);
    }

    public void WriteBytes(ReadOnlySpan<byte> value)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        data.AddRange(value);
        WriterIndex += value.Length;
    }

    public void WriteByte(byte value)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        data.Add(value);
        WriterIndex += 1;
    }

    public long ReadByte()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (EOF) return -1;

        var b = data[ReaderIndex];
        ReaderIndex++;

        return b;
    }

    public long Peek()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        if (EOF) return -1;

        return data[ReaderIndex];
    }

    public byte[] ReadBytes(int count)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return [.. data.GetRange(ReaderIndex, count)];
    }

    public void Dispose()
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        disposed = true;
        ReaderIndex = 0;
        WriterIndex = 0;
        data.Clear();
    }

    public override string ToString() => $"EndstackStream(Size={Length}, ReaderIndex={ReaderIndex}, WriterIndex={WriterIndex}, Disposed={disposed})";
}
