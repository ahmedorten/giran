namespace Giran.Domain.Exceptions;

/// <summary>Base class for expected, client-facing failures mapped to HTTP status codes.</summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message) { }

    public static NotFoundException For(string entity, object key) =>
        new($"{entity} with id '{key}' was not found.");
}

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You are not allowed to perform this action.") : base(message) { }
}

public sealed class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }
}

public sealed class BadRequestException : AppException
{
    public BadRequestException(string message) : base(message) { }
}
