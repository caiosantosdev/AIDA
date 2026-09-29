using CardGenerator.Application.Commands.UpdateOnboardingQuestion;
using CardGenerator.Application.Queries.GetOnboardingSession;
using CardGenerator.Domain.Interfaces;
using MediatR;

namespace CardGenerator.Application.Handlers.UpdateOnboardingQuestion;

public class UpdateOnboardingQuestionAnswerCommandHandler : IRequestHandler<UpdateOnboardingQuestionAnswerCommand, OnboardingQuestionDto>
{
    private readonly IOnboardingSessionRepository _repository;

    public UpdateOnboardingQuestionAnswerCommandHandler(IOnboardingSessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<OnboardingQuestionDto> Handle(UpdateOnboardingQuestionAnswerCommand request, CancellationToken cancellationToken)
    {
        var question = await _repository.GetQuestionByIdAsync(request.QuestionId, cancellationToken);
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
