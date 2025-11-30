
using CodecApp;
using CodecApp.Models;
using CodecSample;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static void Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IMessageCodec, BinaryMessageCodec>(); // register singleton codec
        var provider = services.BuildServiceProvider();

        var codec = provider.GetRequiredService<IMessageCodec>();

        var msg = new Message
        {
            Headers = new System.Collections.Generic.Dictionary<string, string>
            {
                ["From"] = "Parth",
                ["To"] = "Stevan"
            },
            Payload = System.Text.Encoding.UTF8.GetBytes("hello sinch")
        };

        var bytes = codec.Encode(msg);
        Console.WriteLine($"Encoded {bytes.Length} bytes");

        var decoded = codec.Decode(bytes);
        Console.WriteLine($"Decoded headers: {string.Join(", ", decoded.Headers)}");
        Console.WriteLine($"Payload: {System.Text.Encoding.UTF8.GetString(decoded.Payload)}");
    }
}