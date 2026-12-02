// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Text;

namespace SynDev.Endstack.VirtualMachine.Extensions;

public static class StreamExtensions
{
    extension(Stream stream)
    {
        public List<string> ReadAllLines()
        {
            var contents = stream.ReadString();
            var lines = contents.Split("\n");
            return [.. lines];
        }

        public byte[] ToByteArray()
        {
            byte[] data;

            if (stream is MemoryStream ms)
            {
                data = ms.ToArray();
            }
            else
            {
                using var memoryStream = new MemoryStream();
                stream.CopyTo(memoryStream);
                data = memoryStream.ToArray();
            }

            return data;
        }

        public string ReadString() => Encoding.UTF8.GetString(stream.ToByteArray());
    }

}
