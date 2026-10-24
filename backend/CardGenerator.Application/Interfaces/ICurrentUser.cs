namespace CardGenerator.Application.Interfaces;

public interface ICurrentUser
{
    Guid? Id { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
}

public static class CurrentUserExtensions
{
    public static Guid GetRequiredId(this ICurrentUser currentUser)
    {
        return currentUser.Id ?? throw new UnauthorizedAccessException("Usuário não autenticado.");
    }
}
