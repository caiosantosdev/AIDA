using CardGenerator.Application.Interfaces;
using CardGenerator.Domain.Exceptions;
using CardGenerator.Domain.Interfaces;
using FluentValidation;

namespace CardGenerator.Application.Commands.ConcludeGrillMe;

public class ConcludeGrillMeCommandValidator : AbstractValidator<ConcludeGrillMeCommand>
{
    private const int MaxAnswerLength = 4000;

    public ConcludeGrillMeCommandValidator(IChatRepository chatRepository, ICurrentUser currentUser)
    {
        RuleFor(x => x)
            .CustomAsync(async (command, context, cancellationToken) =>
            {
                var ownerId = currentUser.GetRequiredId();
                var chat = await chatRepository.GetByIdForOwnerAsync(command.ChatId, ownerId, cancellationToken);
                if (chat == null)
                    throw new KeyNotFoundException($"Chat com Id '{command.ChatId}' não encontrado.");

                if (!chat.IsPending)
                    throw new ChatAlreadyConcludedException("Este chat já teve os tickets gerados.");

                if (command.Answers == null || command.Answers.Count == 0)
                    return;

                var questionsById = chat.GrillMeQuestions.ToDictionary(q => q.Id);

                // Check duplicate question IDs
                var seenQuestionIds = new HashSet<Guid>();
                var duplicateReported = new HashSet<Guid>();

                foreach (var answerInput in command.Answers)
                {
                    if (!seenQuestionIds.Add(answerInput.QuestionId) && duplicateReported.Add(answerInput.QuestionId))
                    {
                        if (questionsById.TryGetValue(answerInput.QuestionId, out var q))
                        {
                            context.AddFailure(nameof(command.Answers),
                                $"A pergunta \"{q.Text}\" foi respondida mais de uma vez.");
                        }
                        else
                        {
                            context.AddFailure(nameof(command.Answers),
                                $"A pergunta com id '{answerInput.QuestionId}' foi enviada mais de uma vez.");
                        }
                    }
                }

                // Check each answer
                foreach (var answerInput in command.Answers)
                {
                    if (!questionsById.TryGetValue(answerInput.QuestionId, out var q))
                    {
                        context.AddFailure(nameof(command.Answers),
                            $"A pergunta com id '{answerInput.QuestionId}' não pertence a este chat.");
                    }
                    else
                    {
                        if (answerInput.Answer != null && answerInput.Answer.Length > MaxAnswerLength)
                        {
                            context.AddFailure(nameof(command.Answers),
                                $"A resposta para a pergunta \"{q.Text}\" excede o limite de {MaxAnswerLength} caracteres.");
                        }
                    }
                }
            });
    }
}
