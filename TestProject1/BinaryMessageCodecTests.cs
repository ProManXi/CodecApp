using CodecApp;
using CodecApp.Exceptions;
using CodecSample;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using System.Text;
using CodecApp.Models;


namespace TestCodecApp
{
    public class BinaryMessageCodecTests
    {
        private readonly IMessageCodec codec = new BinaryMessageCodec();

        [Fact]
        public void EncodeDecode_RoundTrip_Success()
        {
            var msg = new CodecApp.Models.Message
            {
                Headers = new Dictionary<string, string>
                {
                    ["A"] = "1",
                    ["B"] = "2"
                },
                Payload = Encoding.ASCII.GetBytes("payload")
            };

            var bytes = codec.Encode(msg);
            var decoded = codec.Decode(bytes);

            Assert.Equal(2, decoded.Headers.Count);
            Assert.Equal("1", decoded.Headers["A"]);
            Assert.Equal("2", decoded.Headers["B"]);
            Assert.Equal("payload", Encoding.ASCII.GetString(decoded.Payload));
        }

        [Fact]
        public void Encode_TooManyHeaders_Throws()
        {
            var headers = new Dictionary<string, string>();
            for (int i = 0; i < 70; i++) headers[$"h{i}"] = "v";
            var msg = new CodecApp.Models.Message { Headers = headers, Payload = Array.Empty<byte>() };
            Assert.Throws<CodecException>(() => codec.Encode(msg));
        }

        [Fact]
        public void Encode_NameTooLong_Throws()
        {
            var longName = new string('x', 2000);
            var msg = new CodecApp.Models.Message { Headers = new Dictionary<string, string> { [longName] = "v" }, Payload = Array.Empty<byte>() };
            Assert.Throws<CodecException>(() => codec.Encode(msg));
        }

        [Fact]
        public void Decode_BadData_Throws()
        {
            Assert.Throws<CodecException>(() => codec.Decode(new byte[] { }));
        }
    }
}