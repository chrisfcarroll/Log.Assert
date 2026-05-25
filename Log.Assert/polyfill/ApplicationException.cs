#if NETSTANDARD && !NETSTANDARD2_0_OR_GREATER

namespace System
{
    class ApplicationException : Exception
    {
        public ApplicationException(string? message) : base(message) { }
    }
}

#endif
