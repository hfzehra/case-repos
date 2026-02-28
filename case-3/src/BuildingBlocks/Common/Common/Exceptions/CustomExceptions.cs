namespace Common.Exceptions;

/// <summary>
/// Custom exception for not found resources.
/// Following clean exception handling pattern.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string name, object key) 
        : base($"Entity \"{name}\" ({key}) was not found.")
    {
    }
}

/// <summary>
/// Custom exception for validation errors.
/// </summary>
public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException() : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<FluentValidation.Results.ValidationFailure> failures) : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }
}

/// <summary>
/// Custom exception for unauthorized access.
/// </summary>
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Unauthorized access") : base(message)
    {
    }
}

/// <summary>
/// Custom exception for forbidden access.
/// </summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "Access forbidden") : base(message)
    {
    }
}
