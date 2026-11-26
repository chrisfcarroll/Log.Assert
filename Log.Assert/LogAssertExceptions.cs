#if EXTENSIONS_LOGGING
namespace Log.Assert;
#elif SERILOG
namespace Serilog.Assert;
#endif

/// <summary>Represents a failed assertion.</summary>
public class AssertionFailedException : Exception
{
    /// <summary>Initializes an assertion failure with the specified message.</summary>
    public AssertionFailedException(string? message) : base(message) { }
}

/// <summary>Represents a failed precondition.</summary>
public class PreconditionFailedException : AssertionFailedException
{
    /// <summary>Initializes a precondition failure with the specified message.</summary>
    public PreconditionFailedException(string? message) : base(message) { }
}

/// <summary>Represents a failed postcondition.</summary>
public class PostconditionFailedException : AssertionFailedException
{
    /// <summary>Initializes a postcondition failure with the specified message.</summary>
    public PostconditionFailedException(string? message) : base(message) { }
}
