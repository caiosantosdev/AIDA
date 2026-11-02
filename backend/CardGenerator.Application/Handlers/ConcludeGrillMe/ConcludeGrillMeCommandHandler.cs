using CardGenerator.Application.Commands.ConcludeGrillMe;
using CardGenerator.Application.Commands.ProcessCard;
using CardGenerator.Application.Interfaces;
using CardGenerator.Application.Queries.GetChatTickets;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.ConcludeGrillMe;

public class ConcludeGrillMeCommandHandler : IRequestHandler<ConcludeGrillMeCommand, ConcludeGrillMeResult>
{
    private readonly IChatRepository _chatRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IIaService _iaService;
    private readonly ICurrentUser _currentUser;

    public ConcludeGrillMeCommandHandler(
        IChatRepository chatRepository,
        IProjectRepository projectRepository,
        IIaService iaService,
        ICurrentUser currentUser)
    {
        _chatRepository = chatRepository;
        _projectRepository = projectRepository;
        _iaService = iaService;
        _currentUser = currentUser;
    }

    public async Task<ConcludeGrillMeResult> Handle(ConcludeGrillMeCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.GetRequiredId();
        var chat = await _chatRepository.GetByIdForOwnerAsync(request.ChatId, ownerId, cancellationToken);
        if (chat == null)
            throw new KeyNotFoundException($"Chat com Id '{request.ChatId}' não encontrado.");

        if (!chat.IsPending)
            throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados.");

        var project = await _projectRepository.GetByIdForOwnerAsync(chat.ProjectId, ownerId, cancellationToken);
        var completedSession = project?.OnboardingSessions
            .Where(s => s.IsCompleted)
            .OrderByDescending(s => s.CompletedAt ?? s.CreatedAt)
            .FirstOrDefault();

        var projectContextItems = completedSession != null
            ? completedSession.Questions
                .Where(q => !string.IsNullOrWhiteSpace(q.AnswerText))
                .OrderBy(q => q.Order)
                .Select(q => new ProjectContextItem(q.ProjectPart, q.QuestionText, q.AnswerText!.Trim()))
                .ToList()
            : new List<ProjectContextItem>();

        var projectContext = new ProjectContext(
            project?.Name ?? string.Empty,
            project?.Scope ?? CardGenerator.Domain.Enums.ProjectScope.Backend,
            project?.Description,
            projectContextItems);

        var newlyAnsweredQuestions = new List<GrillMeAnswer>();
        var answersToApply = new List<(Guid QuestionId, string Answer)>();

        if (request.Answers != null)
        {
            foreach (var answerInput in request.Answers)
            {
                if (string.IsNullOrWhiteSpace(answerInput.Answer))
                    continue;

                var question = chat.GrillMeQuestions.FirstOrDefault(q => q.Id == answerInput.QuestionId && !q.IsAnswered);
                if (question != null)
                {
                    var trimmed = answerInput.Answer.Trim();
                    newlyAnsweredQuestions.Add(new GrillMeAnswer(question.Text, trimmed));
                    answersToApply.Add((question.Id, trimmed));
                }
            }
        }

        var allAnsweredQuestions = chat.GrillMeQuestions
            .Where(q => q.IsAnswered && !string.IsNullOrWhiteSpace(q.Answer))
            .Select(q => new GrillMeAnswer(q.Text, q.Answer!))
            .Concat(newlyAnsweredQuestions)
            .ToList();

        // Avalia 2ª rodada a critério da IA se estiver na rodada 1 e o usuário tiver fornecido respostas
        if (chat.CurrentRound == 1 && newlyAnsweredQuestions.Count > 0)
        {
            var round2Result = await _iaService.GenerateGrillMeRound2QuestionsAsync(
                chat.UserInput,
                projectContext,
                allAnsweredQuestions,
                cancellationToken);

            if (round2Result.Questions != null && round2Result.Questions.Count > 0)
            {
                foreach (var (questionId, answer) in answersToApply)
                {
                    chat.AnswerGrillMeQuestion(questionId, answer);
                }

                chat.DiscardUnansweredGrillMeQuestions();
                chat.AdvanceToNextGrillMeRound();

                foreach (var q in round2Result.Questions)
                {
                    chat.AddGrillMeQuestion(q.Text, q.Reason, q.SuggestedAnswer);
                }

                await _chatRepository.SaveChangesAsync(cancellationToken);

                var round2QuestionsDto = chat.GrillMeQuestions
                    .Where(q => !q.IsAnswered)
                    .OrderBy(q => q.Order)
                    .Select(q => new GrillMeQuestionDto(q.Id, q.Text, q.Reason, q.SuggestedAnswer, q.Order))
                    .ToList();

                return ConcludeGrillMeResult.NextRound(chat.CurrentRound, 2, round2QuestionsDto);
            }
        }

        // Caso não precise de rodada 2 ou já esteja na rodada final: gera os tickets
        var drafts = await _iaService.GenerateTicketDraftsAsync(
            chat.UserInput,
            projectContext,
            allAnsweredQuestions,
            cancellationToken);

        // Modifica o aggregate Chat somente após sucesso da IA
        foreach (var (questionId, answer) in answersToApply)
        {
            chat.AnswerGrillMeQuestion(questionId, answer);
        }

        chat.DiscardUnansweredGrillMeQuestions();

        foreach (var draftSeed in drafts)
        {
            chat.AddTicketDraft(draftSeed.TicketNumber, draftSeed.Title, draftSeed.Content);
        }

        // Persistência atômica em um único SaveChanges
        await _chatRepository.SaveChangesAsync(cancellationToken);

        var allDrafts = chat.TicketDrafts
            .OrderBy(d => d.TicketNumber)
            .ThenBy(d => d.CreatedAt)
            .Select(d => new TicketDraftDto(d.Id, d.TicketNumber, d.Title, d.Content, d.IsChosen))
            .ToList();

        var chosenTickets = allDrafts.Where(d => d.IsChosen).ToList();
        var distinctNumbers = allDrafts.Select(d => d.TicketNumber).Distinct().ToList();
        var chosenNumbersCount = chosenTickets.Select(d => d.TicketNumber).Distinct().Count();
        bool isAllChosen = distinctNumbers.Count > 0 && chosenNumbersCount == distinctNumbers.Count;

        var ticketsDto = new ChatTicketsDto(
            chat.Id,
            chat.ProjectId,
            chat.UserInput,
            isAllChosen,
            allDrafts,
            chosenTickets);

        return ConcludeGrillMeResult.Completed(chat.CurrentRound, 2, ticketsDto);
    }
}
