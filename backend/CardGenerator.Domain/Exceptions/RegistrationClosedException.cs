namespace CardGenerator.Domain.Exceptions;

public class RegistrationClosedException : DomainException
{
    public RegistrationClosedException(string message = "O cadastro está encerrado no momento.") : base(message)
    {
    }
}
