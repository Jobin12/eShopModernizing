namespace eShop.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key) 
        : base($"Entity \"{name}\" ({key}) was not found.")
    {
    }
}

public class ValidationException : Exception
{
    public ValidationException(string message) 
        : base(message)
    {
    }
}

public class UnauthorizedAccessException : Exception
{
    public UnauthorizedAccessException(string message) 
        : base(message)
    {
    }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) 
        : base(message)
    {
    }
}
