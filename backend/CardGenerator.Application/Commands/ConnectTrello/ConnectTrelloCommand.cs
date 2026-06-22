using MediatR;

namespace CardGenerator.Application.Commands.ConnectTrello
{
    public class ConnectTrelloCommand : IRequest<ConnectTrelloResult>
    {
        public string ApiKey { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string BoardUrl { get; set; } = string.Empty;
    }
}
