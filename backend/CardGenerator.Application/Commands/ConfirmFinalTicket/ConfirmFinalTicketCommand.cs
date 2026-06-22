using MediatR;

namespace CardGenerator.Application.Commands.ConfirmFinalTicket
{
    public class ConfirmFinalTicketCommand : IRequest<bool>
    {
        public string MarkdownContent { get; set; } = string.Empty;
    }
}
