using MediatR;
using CardGenerator.Application.Commands.ConfirmFinalTicket;

namespace CardGenerator.Application.Handlers.ConfirmFinalTicket
{
    public class ConfirmFinalTicketCommandHandler : IRequestHandler<ConfirmFinalTicketCommand, bool>
    {
        public async Task<bool> Handle(ConfirmFinalTicketCommand request, CancellationToken cancellationToken)
        {
            Console.WriteLine("=== Ticket Final Confirmado ===");
            Console.WriteLine(request.MarkdownContent);
            Console.WriteLine("================================");

            await Task.Delay(100, cancellationToken);

            return true;
        }
    }
}
