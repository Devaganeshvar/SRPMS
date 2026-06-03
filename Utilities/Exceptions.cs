// File: Utilities/Exceptions.cs
// OOP Concepts: Custom exception hierarchy, inheritance from Exception
using System;
namespace Project
{
    public class SRPMSException          : Exception { public SRPMSException(string m) : base(m) { } }
    public class ValidationException     : SRPMSException { public ValidationException(string m) : base(m) { } }
    public class DuplicateRecordException: SRPMSException { public DuplicateRecordException(string m) : base(m) { } }
    public class AuthenticationException : SRPMSException { public AuthenticationException(string m) : base(m) { } }
    public class UnauthorizedAccessException : SRPMSException { public UnauthorizedAccessException(string m) : base(m) { } }
    public class RecordNotFoundException: SRPMSException { public RecordNotFoundException(string m) : base(m) { } }
    public class MaxIDReachedException   : SRPMSException { public MaxIDReachedException(string m) : base(m) { } }
}
