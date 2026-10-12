namespace CardGenerator.Domain.Exceptions;

public class ChatAlreadyConcludedException : Exception
{
    public ChatAlreadyConcludedException(string message = "Este chat já teve os tickets gerados.") : base(message)
    {
    }

    public ChatAlreadyConcludedException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
