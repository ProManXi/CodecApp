using System;

namespace CodecApp.Exceptions
{
    public class CodecException : Exception
    {
        public CodecException(string message) : base(message) { }
        public CodecException(string message, Exception inner) : base(message, inner) { }
    }
}
