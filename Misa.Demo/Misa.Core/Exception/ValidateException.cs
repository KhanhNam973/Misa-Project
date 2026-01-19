using System;
using System.Collections.Generic;

namespace Misa.Core.Exception
{
    public class ValidateException : System.Exception
    {
        public List<string> Errors { get; }

        public ValidateException()
        {
            Errors = new List<string>();
        }

        public ValidateException(string message) : base(message)
        {
            Errors = new List<string> { message };
        }

        public ValidateException(List<string> errors)
        {
            Errors = errors;
        }
    }
}
