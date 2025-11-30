using CodecApp.Exceptions;
using System;
using System.IO;
using System.Text;

namespace CodecApp.Helpers
{
    /// <summary>
    /// Reads binary data deterministically using big-endian semantics.
    /// Supporting exact reads, Big-Endian integers, and raw byte blocks.
    /// </summary>
    public sealed class ByteReader
    {
        private readonly byte[] _data;
        private int _offset;

        public ByteReader(byte[] data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _offset = 0;
        }

        private void Ensure(int count)
        {
            if (_offset + count > _data.Length)
                throw new CodecException("Unexpected end of data.");
        }

        /// <summary>
        /// Read a single byte.
        /// </summary>
        public byte ReadByte()
        {
            Ensure(1);
            return _data[_offset++];
        }

        /// <summary>
        /// Read raw bytes of fixed length.
        /// </summary>
        public byte[] ReadRaw(int length)
        {
            if (length < 0)
                throw new CodecException("Length cannot be negative.");

            Ensure(length);
            var result = new byte[length];

            Buffer.BlockCopy(_data, _offset, result, 0, length);
            _offset += length;

            return result;
        }

        /// <summary>
        /// Read unsigned 16-bit integer big-endian.
        /// </summary>
        public ushort ReadUInt16BE()
        {
            Ensure(2);
            ushort value = (ushort)((_data[_offset] << 8) | _data[_offset + 1]);
            _offset += 2;
            return value;
        }

        /// <summary>
        /// Read unsigned 32-bit integer big-endian.
        /// </summary>
        public uint ReadUInt32BE()
        {
            Ensure(4);
            uint value =
                ((uint)_data[_offset] << 24) |
                ((uint)_data[_offset + 1] << 16) |
                ((uint)_data[_offset + 2] << 8) |
                _data[_offset + 3];

            _offset += 4;
            return value;
        }

        /// <summary>
        /// Decode fixed-length ASCII bytes into string.
        /// </summary>
        public string ReadAscii(int length)
        {
            var bytes = ReadRaw(length);
            return Encoding.ASCII.GetString(bytes);
        }
    }
}
