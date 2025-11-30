using CodecApp.Exceptions;
using CodecApp.Helpers;
using CodecApp.Models;
using CodecSample;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodecApp
{
    public class BinaryMessageCodec : IMessageCodec
    {
        private const int MAX_HEADER_COUNT = 63;
        private const int MAX_NAME_VALUE_BYTES = 1023;
        private const int MAX_PAYLOAD_BYTES = 256 * 1024; // 256KiB
        private const byte VERSION = 1;

        private static readonly Encoding Ascii = Encoding.ASCII;

        public byte[] Encode(Message message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var headers = message.Headers ?? new Dictionary<string, string>();

            if (headers.Count > MAX_HEADER_COUNT)
                throw new CodecException($"Header count exceeds maximum of {MAX_HEADER_COUNT}. Found {headers.Count}.");

            using var writer = new ByteWriter();

            // ───────────────────────────────
            // First Byte: Version (2 bits) + HeaderCount (6 bits)
            // ───────────────────────────────
            if (VERSION > 3)
                throw new InvalidOperationException("VERSION must fit in 2 bits (0–3).");

            byte firstByte = (byte)((VERSION << 6) | (headers.Count & 0x3F));
            writer.WriteByte(firstByte);

            // ───────────────────────────────
            // Write Headers
            // ───────────────────────────────
            foreach (var kv in headers)
            {
                if (kv.Key == null)
                    throw new CodecException("Header name cannot be null.");

                if (kv.Value == null)
                    throw new CodecException($"Header value cannot be null for '{kv.Key}'.");

                if (!IsAscii(kv.Key))
                    throw new CodecException($"Header name contains non-ASCII characters: '{kv.Key}'.");

                if (!IsAscii(kv.Value))
                    throw new CodecException($"Header value contains non-ASCII characters for '{kv.Key}'.");

                var nameBytes = Ascii.GetBytes(kv.Key);
                var valueBytes = Ascii.GetBytes(kv.Value);

                if (nameBytes.Length > MAX_NAME_VALUE_BYTES)
                    throw new CodecException($"Header name '{kv.Key}' exceeds {MAX_NAME_VALUE_BYTES} bytes.");

                if (valueBytes.Length > MAX_NAME_VALUE_BYTES)
                    throw new CodecException($"Header value for '{kv.Key}' exceeds {MAX_NAME_VALUE_BYTES} bytes.");

                // name length (2 bytes big-endian)
                writer.WriteUInt16BE((ushort)nameBytes.Length);

                // value length (2 bytes big-endian)
                writer.WriteUInt16BE((ushort)valueBytes.Length);

                // raw bytes
                writer.WriteRaw(nameBytes);
                writer.WriteRaw(valueBytes);
            }

            // ───────────────────────────────
            // Write Payload
            // ───────────────────────────────
            var payload = message.Payload ?? Array.Empty<byte>();

            if (payload.Length > MAX_PAYLOAD_BYTES)
                throw new CodecException($"Payload exceeds max allowed size of {MAX_PAYLOAD_BYTES} bytes.");

            writer.WriteUInt32BE((uint)payload.Length);
            writer.WriteRaw(payload);

            return writer.ToArray();
        }

        public Message Decode(byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            var reader = new ByteReader(data);

            // ───────────────────────────────
            // First Byte
            // ───────────────────────────────
            byte firstByte = reader.ReadByte();
            byte version = (byte)((firstByte >> 6) & 0x03);
            int headerCount = firstByte & 0x3F;

            if (version != VERSION)
                throw new CodecException($"Unsupported codec version {version}. Expected: {VERSION}");

            if (headerCount > MAX_HEADER_COUNT)
                throw new CodecException($"Header count exceeds limit: {headerCount} > {MAX_HEADER_COUNT}");

            var headers = new Dictionary<string, string>(StringComparer.Ordinal);

            // ───────────────────────────────
            // Read Headers
            // ───────────────────────────────
            for (int i = 0; i < headerCount; i++)
            {
                ushort nameLen = reader.ReadUInt16BE();
                ushort valueLen = reader.ReadUInt16BE();

                if (nameLen > MAX_NAME_VALUE_BYTES)
                    throw new CodecException($"Header name length {nameLen} exceeds allowed maximum.");

                if (valueLen > MAX_NAME_VALUE_BYTES)
                    throw new CodecException($"Header value length {valueLen} exceeds allowed maximum.");

                var nameBytes = reader.ReadRaw(nameLen);
                var valueBytes = reader.ReadRaw(valueLen);

                if (!IsAscii(nameBytes))
                    throw new CodecException($"Header name contains non-ASCII bytes at header #{i}.");

                if (!IsAscii(valueBytes))
                    throw new CodecException($"Header value contains non-ASCII bytes at header #{i}.");

                var name = Ascii.GetString(nameBytes);
                var value = Ascii.GetString(valueBytes);

                if (headers.ContainsKey(name))
                    throw new CodecException($"Duplicate header name detected: '{name}'.");

                headers[name] = value;
            }

            // ───────────────────────────────
            // Read Payload
            // ───────────────────────────────
            uint payloadLength = reader.ReadUInt32BE();

            if (payloadLength > MAX_PAYLOAD_BYTES)
                throw new CodecException($"Payload length {payloadLength} exceeds allowed maximum.");

            byte[] payload = reader.ReadRaw((int)payloadLength);

            return new Message
            {
                Headers = headers,
                Payload = payload
            };
        }

        // ───────────────────────────────
        // ASCII Validation Helpers
        // ───────────────────────────────
        private static bool IsAscii(string s)
        {
            foreach (char c in s)
                if (c > 0x7F) return false;

            return true;
        }

        private static bool IsAscii(byte[] bytes)
        {
            foreach (var b in bytes)
                if (b > 0x7F) return false;

            return true;
        }
    }
}
