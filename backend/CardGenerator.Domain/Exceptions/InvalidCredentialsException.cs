namespace CardGenerator.Domain.Exceptions;

public class InvalidCredentialsException : DomainException
{
    public InvalidCredentialsException(string message = "e-mail ou senha incorretos") : base(message)
    {
    }
}

