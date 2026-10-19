namespace CardGenerator.Domain.Exceptions;

public class InvalidTokenException : DomainException
{
    public InvalidTokenException(string message = "token inválido ou expirado") : base(message)
    {
    }
}

