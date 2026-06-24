using MediatR;

namespace CardGenerator.Application.Commands.ConfirmFinalTicket
{
    public class ConfirmFinalTicketCommand : IRequest<bool>
    {
        public List<string> SelectedTickets { get; set; } = new();
    }
}
