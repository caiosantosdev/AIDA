using CardGenerator.Application.Commands.ProcessCard;
using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.ProcessCard;

public class ProcessCardCommandHandler : IRequestHandler<ProcessCardCommand, ProcessCardResult>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IChatRepository _chatRepository;
    private readonly IIaService _iaService;
    private readonly ICurrentUser _currentUser;

    public ProcessCardCommandHandler(
        IProjectRepository projectRepository,
        IChatRepository chatRepository,
        IIaService iaService,
        ICurrentUser currentUser)
    {
        _projectRepository = projectRepository;
        _chatRepository = chatRepository;
        _iaService = iaService;
        _currentUser = currentUser;
    }

    public async Task<ProcessCardResult> Handle(ProcessCardCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserInput))
            throw new DomainException("O conteúdo da demanda não pode ser vazio.");

        var ownerId = _currentUser.GetRequiredId();
        var project = await _projectRepository.GetByIdForOwnerAsync(request.ProjectId, ownerId, cancellationToken);
        if (project == null)
            throw new KeyNotFoundException($"Projeto com Id '{request.ProjectId}' não encontrado.");

        var completedSession = project.OnboardingSessions
            .Where(s => s.IsCompleted)
            .OrderByDescending(s => s.CompletedAt ?? s.CreatedAt)
            .FirstOrDefault();

        if (completedSession == null)
            throw new DomainException("Conclua o onboarding do projeto antes de criar um ticket.");

        var projectContextItems = completedSession.Questions
            .Where(q => !string.IsNullOrWhiteSpace(q.AnswerText))
            .OrderBy(q => q.Order)
            .Select(q => new ProjectContextItem(q.ProjectPart, q.QuestionText, q.AnswerText!.Trim()))
            .ToList();

        var projectContext = new ProjectContext(
            project.Name,
            project.Scope,
            project.Description,
            projectContextItems);

        // A IA é chamada ANTES de qualquer persistência
        var grillMeResult = await _iaService.GenerateGrillMeQuestionsAsync(
            request.UserInput,
            projectContext,
            cancellationToken);

        var chat = project.CreateChat(request.UserInput);

        foreach (var q in grillMeResult.Questions)
        {
            chat.AddGrillMeQuestion(q.Text, q.Reason, q.SuggestedAnswer);
        }

        await _chatRepository.AddAsync(chat, cancellationToken);
        await _chatRepository.SaveChangesAsync(cancellationToken);

        var questionsDto = chat.GrillMeQuestions
            .OrderBy(q => q.Order)
            .Select(q => new GrillMeQuestionDto(q.Id, q.Text, q.Reason, q.SuggestedAnswer, q.Order))
            .ToList();

        return new ProcessCardResult(chat.Id, questionsDto);
    }
}
