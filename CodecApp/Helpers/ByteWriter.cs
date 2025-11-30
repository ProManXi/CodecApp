using System;
using System.IO;

namespace CodecApp.Helpers
{
    /// <summary>
    /// Helper class for writing binary data in a deterministic, format-controlled way.
    /// Provides strict Big-Endian writers required by BinaryMessageCodec.
    /// </summary>
    public sealed class ByteWriter : IDisposable
    {
        private readonly MemoryStream _stream;

        public ByteWriter(int initialCapacity = 256)
        {
            _stream = new MemoryStream(initialCapacity);
        }

        /// <summary>
        /// Write a single byte.
        /// </summary>
        public void WriteByte(byte value) =>
            _stream.WriteByte(value);

        /// <summary>
        /// Write raw bytes without length prefix.
        /// </summary>
        public void WriteRaw(byte[] bytes)
        {
            if (bytes == null) throw new ArgumentNullException(nameof(bytes));
            _stream.Write(bytes, 0, bytes.Length);
        }

        /// <summary>
        /// Write 2 bytes unsigned integer (big-endian).
        /// </summary>
        public void WriteUInt16BE(ushort value)
        {
            _stream.WriteByte((byte)((value >> 8) & 0xFF));
            _stream.WriteByte((byte)(value & 0xFF));
        }

        /// <summary>
        /// Write 4 bytes unsigned integer (big-endian).
        /// </summary>
        public void WriteUInt32BE(uint value)
        {
            _stream.WriteByte((byte)((value >> 24) & 0xFF));
            _stream.WriteByte((byte)((value >> 16) & 0xFF));
            _stream.WriteByte((byte)((value >> 8) & 0xFF));
            _stream.WriteByte((byte)(value & 0xFF));
        }

        /// <summary>
        /// Convert written data to byte array.
        /// </summary>
        public byte[] ToArray() => _stream.ToArray();

        public void Dispose() => _stream.Dispose();
    }
}
