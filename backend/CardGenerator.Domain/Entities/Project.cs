using CardGenerator.Domain.Common;
using CardGenerator.Domain.Enums;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class Project : AuditableEntity
{
    private readonly List<OnboardingSession> _onboardingSessions = new();
    private readonly List<Chat> _chats = new();

    public string Name { get; private set; } = string.Empty;
    public ProjectScope Scope { get; private set; }
    public string? Description { get; private set; }
    public Guid? OwnerId { get; private set; }

    public IReadOnlyCollection<OnboardingSession> OnboardingSessions => _onboardingSessions.AsReadOnly();
    public IReadOnlyCollection<Chat> Chats => _chats.AsReadOnly();

    public Project(string name, ProjectScope scope, Guid ownerId, string? description = null) : base()
    {
        if (ownerId == Guid.Empty)
            throw new DomainException("O projeto precisa ter um dono.");

        SetName(name);
        Scope = scope;
        OwnerId = ownerId;
        SetDescription(description);
    }

    protected Project() : base()
    {
    }

    public void UpdateName(string name)
    {
        SetName(name);
        Touch();
    }

    public void UpdateScope(ProjectScope scope)
    {
        Scope = scope;
        Touch();
    }

    public void UpdateDescription(string? description)
    {
        SetDescription(description);
        Touch();
    }

    public OnboardingSession CreateOnboardingSession()
    {
        if (_onboardingSessions.Any(s => !s.IsCompleted))
            throw new DomainException("O projeto já possui uma sessão de onboarding em andamento.");

        var session = new OnboardingSession(Id);
        _onboardingSessions.Add(session);
        Touch();
        return session;
    }

    public Chat CreateChat(string userInput)
    {
        var chat = new Chat(Id, userInput);
        _chats.Add(chat);
        Touch();
        return chat;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome do projeto não pode ser vazio.");

        Name = name.Trim();
    }

    private void SetDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
