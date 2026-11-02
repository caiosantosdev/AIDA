using CardGenerator.Domain.Entities;
using CardGenerator.Domain.Exceptions;
using Xunit;

namespace CardGenerator.Domain.Tests;

public class GrillMeQuestionTests
{
    [Fact]
    public void Creation_WithValidParameters_ShouldStartUnanswered()
    {
        var chatId = Guid.NewGuid();

        var question = new GrillMeQuestion(chatId, 0, "  Qual o escopo?  ", "  Escopo vago ", " Só backend ");

        Assert.NotEqual(Guid.Empty, question.Id);
        Assert.Equal(chatId, question.ChatId);
        Assert.Equal(0, question.Order);
        Assert.Equal("Qual o escopo?", question.Text);
        Assert.Equal("Escopo vago", question.Reason);
        Assert.Equal("Só backend", question.SuggestedAnswer);
        Assert.Null(question.Answer);
        Assert.Null(question.AnsweredAt);
        Assert.False(question.IsAnswered);
    }

    [Fact]
    public void Creation_WithBlankOptionals_ShouldStoreNull()
    {
        var question = new GrillMeQuestion(Guid.NewGuid(), 0, "Pergunta", "  ", null);

        Assert.Null(question.Reason);
        Assert.Null(question.SuggestedAnswer);
    }

    [Fact]
    public void Creation_WithEmptyChatId_ShouldThrow()
    {
        var ex = Assert.Throws<DomainException>(() => new GrillMeQuestion(Guid.Empty, 0, "Pergunta"));
        Assert.Equal("O ID do chat é obrigatório.", ex.Message);
    }

    [Fact]
    public void Creation_WithNegativeOrder_ShouldThrow()
    {
        var ex = Assert.Throws<DomainException>(() => new GrillMeQuestion(Guid.NewGuid(), -1, "Pergunta"));
        Assert.Equal("A ordem da pergunta deve ser maior ou igual a zero.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Creation_WithEmptyText_ShouldThrow(string? text)
    {
        var ex = Assert.Throws<DomainException>(() => new GrillMeQuestion(Guid.NewGuid(), 0, text!));
        Assert.Equal("O texto da pergunta não pode ser vazio.", ex.Message);
    }

    [Fact]
    public void RegisterAnswer_ShouldSetAnswerAndAnsweredAt()
    {
        var question = new GrillMeQuestion(Guid.NewGuid(), 0, "Pergunta");

        question.RegisterAnswer("  Minha resposta ");

        Assert.Equal("Minha resposta", question.Answer);
        Assert.NotNull(question.AnsweredAt);
        Assert.True(question.AnsweredAt <= DateTime.UtcNow);
        Assert.True(question.IsAnswered);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void RegisterAnswer_WithEmptyAnswer_ShouldThrowAndStayUnanswered(string? answer)
    {
        var question = new GrillMeQuestion(Guid.NewGuid(), 0, "Pergunta");

        var ex = Assert.Throws<DomainException>(() => question.RegisterAnswer(answer!));

        Assert.Equal("A resposta não pode ser vazia.", ex.Message);
        Assert.False(question.IsAnswered);
    }

    [Fact]
    public void RegisterAnswer_WhenAlreadyAnswered_ShouldThrowAndKeepFirstAnswer()
    {
        var question = new GrillMeQuestion(Guid.NewGuid(), 0, "Pergunta");
        question.RegisterAnswer("Primeira");
        var answeredAt = question.AnsweredAt;

        var ex = Assert.Throws<DomainException>(() => question.RegisterAnswer("Segunda"));

        Assert.Equal("A pergunta já foi respondida.", ex.Message);
        Assert.Equal("Primeira", question.Answer);
        Assert.Equal(answeredAt, question.AnsweredAt);
    }

    [Fact]
    public void Chat_AddGrillMeQuestion_ShouldAssignSequentialOrderStartingAtOne()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");

        var q1 = chat.AddGrillMeQuestion("Primeira", "Motivo", "Sugestão");
        var q2 = chat.AddGrillMeQuestion("Segunda");

        Assert.Equal(1, q1.Order);
        Assert.Equal(2, q2.Order);
        Assert.Equal(chat.Id, q1.ChatId);
        Assert.Equal(2, chat.GrillMeQuestions.Count);
        Assert.Equal(2, chat.LastAssignedGrillMeOrder);
        Assert.Equal(1, chat.CurrentRound);
    }

    [Fact]
    public void Chat_AddGrillMeQuestion_AfterDiscardingQuestions_ShouldContinueSequenceFromLastAssignedOrder()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");

        var q1 = chat.AddGrillMeQuestion("Primeira");
        var q2 = chat.AddGrillMeQuestion("Segunda");
        var q3 = chat.AddGrillMeQuestion("Terceira");

        Assert.Equal(1, q1.Order);
        Assert.Equal(2, q2.Order);
        Assert.Equal(3, q3.Order);
        Assert.Equal(3, chat.LastAssignedGrillMeOrder);

        // Usuário responde apenas q1
        chat.AnswerGrillMeQuestion(q1.Id, "Resposta 1");
        // Descarta q2 e q3
        chat.DiscardUnansweredGrillMeQuestions();
        Assert.Single(chat.GrillMeQuestions);

        // Avança para a rodada 2 e adiciona nova pergunta
        chat.AdvanceToNextGrillMeRound();
        Assert.Equal(2, chat.CurrentRound);

        var q4 = chat.AddGrillMeQuestion("Quarta (Round 2)");
        Assert.Equal(4, q4.Order);
        Assert.Equal(4, chat.LastAssignedGrillMeOrder);
    }

    [Fact]
    public void Chat_AdvanceToNextGrillMeRound_ShouldEnforceMaximumTwoRounds()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");
        Assert.Equal(1, chat.CurrentRound);

        chat.AdvanceToNextGrillMeRound();
        Assert.Equal(2, chat.CurrentRound);

        var ex = Assert.Throws<DomainException>(() => chat.AdvanceToNextGrillMeRound());
        Assert.Equal("O Grill Me já atingiu o limite máximo de rodadas (2).", ex.Message);
    }

    [Fact]
    public void Chat_NewChat_ShouldHaveNoGrillMeQuestions()
    {
        var chat = new Chat(Guid.NewGuid(), "Demanda");

        Assert.Empty(chat.GrillMeQuestions);
        Assert.Equal(1, chat.CurrentRound);
        Assert.Equal(0, chat.LastAssignedGrillMeOrder);
    }
}

