namespace CardGenerator.Domain.Exceptions;

public class ValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors)
        : base(errors.FirstOrDefault() ?? "Erro de validação.")
    {
        Errors = errors.ToList().AsReadOnly();
    }

    public ValidationException(string error)
        : base(error)
    {
        Errors = new List<string> { error }.AsReadOnly();
    }
}

