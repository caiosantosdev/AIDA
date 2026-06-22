using MediatR;

namespace CardGenerator.Application.Commands.GenerateTicketOptions
{
    public class GenerateTicketOptionsCommand : IRequest<GenerateTicketOptionsResult>
    {
        public List<ContextCardEvaluation> Evaluations { get; set; } = new();
    }
}
