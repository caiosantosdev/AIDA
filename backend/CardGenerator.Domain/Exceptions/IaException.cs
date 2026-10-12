namespace CardGenerator.Domain.Exceptions;

public class IaException : Exception
{
    public IaException(string message) : base(message)
    {
    }

    public IaException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
