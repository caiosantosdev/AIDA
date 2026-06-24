using MediatR;
using CardGenerator.Application.Commands.ConfirmFinalTicket;

namespace CardGenerator.Application.Handlers.ConfirmFinalTicket
{
    public class ConfirmFinalTicketCommandHandler : IRequestHandler<ConfirmFinalTicketCommand, bool>
    {
        public async Task<bool> Handle(ConfirmFinalTicketCommand request, CancellationToken cancellationToken)
        {
            Console.WriteLine($"=== {request.SelectedTickets.Count} Ticket(s) Final(is) Confirmado(s) ===");
            for (var i = 0; i < request.SelectedTickets.Count; i++)
            {
                Console.WriteLine($"--- Ticket {i + 1} ---");
                Console.WriteLine(request.SelectedTickets[i]);
            }
            Console.WriteLine("================================================");

            await Task.Delay(100, cancellationToken);

            return true;
        }
    }
}
