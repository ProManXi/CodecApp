
using CodecApp.Models;

namespace CodecSample
{
    public interface IMessageCodec
    {   
            byte[] Encode(Message message);
            Message Decode(byte[] data);   
    }
}
