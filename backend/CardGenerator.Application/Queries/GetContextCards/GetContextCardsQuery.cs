using MediatR;

namespace CardGenerator.Application.Queries.GetContextCards
{
    public class GetContextCardsQuery : IRequest<List<ContextCardResult>>
    {
    }
}
