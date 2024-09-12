using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Exceptions
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException() : base() { }

        public UserNotFoundException(string message) : base(message) { }

        public UserNotFoundException(string message, Exception innerEx) : base(message, innerEx) { }
    }
}
