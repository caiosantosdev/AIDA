using MediatR;
using CardGenerator.Application.Commands.ConnectTrello;

namespace CardGenerator.Application.Handlers.ConnectTrello
{
    public class ConnectTrelloCommandHandler : IRequestHandler<ConnectTrelloCommand, ConnectTrelloResult>
    {
        public async Task<ConnectTrelloResult> Handle(ConnectTrelloCommand request, CancellationToken cancellationToken)
        {
            // Parse the board ID from the Trello URL.
            // Expected format: https://trello.com/b/{BOARD_ID}/{board-name}
            var boardId = ExtractBoardId(request.BoardUrl);

            Console.WriteLine("=== Integração Trello Recebida ===");
            Console.WriteLine($"API Key   : {MaskSecret(request.ApiKey)}");
            Console.WriteLine($"Token     : {MaskSecret(request.AccessToken)}");
            Console.WriteLine($"Board URL : {request.BoardUrl}");
            Console.WriteLine($"Board ID  : {boardId}");
            Console.WriteLine("==================================");

            // Simulate async work (future: persist credentials, enqueue context load job)
            await Task.Delay(300, cancellationToken);

            return new ConnectTrelloResult
            {
                Message = "Integração bem-sucedida, carregamento de contexto em andamento"
            };
        }

        private static string ExtractBoardId(string boardUrl)
        {
            if (!Uri.TryCreate(boardUrl, UriKind.Absolute, out var uri))
                return string.Empty;

            // AbsolutePath for https://trello.com/b/xYzaBcD1/my-board → "/b/xYzaBcD1/my-board"
            var segments = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);

            // segments: ["b", "xYzaBcD1", "my-board"]
            return segments.Length >= 2 && segments[0] == "b" ? segments[1] : string.Empty;
        }

        private static string MaskSecret(string value) =>
            value.Length <= 4 ? new string('*', value.Length) : $"{value[..4]}{"*".PadRight(value.Length - 4, '*')}";
    }
}
