using System.Collections.Generic;

namespace CodecApp.Models
{
    public class Message
    {
        public Dictionary<string, string> Headers { get; set; } = new();
        public byte[] Payload { get; set; } = new byte[0];
    }
}
