using System;

namespace CustomApiDemo.Exceptions
{
    public class BadRequestForBusinessException : Exception
    {
        public BadRequestForBusinessException(string message) : base(message)
        {
        }
    }
}
