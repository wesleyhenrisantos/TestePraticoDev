using System;

namespace TestePraticoDevCSharp.Domain.Exceptions
{
    public sealed class ConcurrencyException : Exception
    {
        public ConcurrencyException(string message)
            : base(message)
        {
        }
    }
}
