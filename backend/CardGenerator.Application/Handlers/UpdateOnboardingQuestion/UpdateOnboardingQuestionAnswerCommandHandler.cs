using CardGenerator.Application.Commands.UpdateOnboardingQuestion;
using CardGenerator.Application.Interfaces;
using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.UpdateOnboardingQuestion;

public class UpdateOnboardingQuestionAnswerCommandHandler : IRequestHandler<UpdateOnboardingQuestionAnswerCommand, OnboardingQuestionDto>
{
    private readonly IOnboardingSessionRepository _repository;
    private readonly ICurrentUser _currentUser;

    public UpdateOnboardingQuestionAnswerCommandHandler(
        IOnboardingSessionRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<OnboardingQuestionDto> Handle(UpdateOnboardingQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var ownerId = _currentUser.GetRequiredId();
        var question = await _repository.GetQuestionByIdForOwnerAsync(request.QuestionId, ownerId, cancellationToken);
        if (question == null)
            throw new KeyNotFoundException($"Pergunta com Id '{request.QuestionId}' não encontrada.");

        question.Answer(request.AnswerText);

        await _repository.SaveChangesAsync(cancellationToken);

        return new OnboardingQuestionDto(
            question.Id,
            question.QuestionText,
            question.AnswerText,
            question.ProjectPart.ToString(),
            question.Order);
    }
}
