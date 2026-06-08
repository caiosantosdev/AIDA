using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using CardGenerator.Application.Commands.ProcessCard;

namespace CardGenerator.Application.Handlers.ProcessCard
{
    public class ProcessCardCommandHandler : IRequestHandler<ProcessCardCommand, ProcessCardResult>
{
    public async Task<ProcessCardResult> Handle(ProcessCardCommand request, CancellationToken cancellationToken)
    {
        // Aqui, no futuro, entra a orquestração do RAG e da LLM.
        // Por enquanto, provamos que o fluxo funciona logando a string gigante.
        
        Console.WriteLine("=== Demanda Bruta Recebida ===");
        Console.WriteLine(request.RawContent);
        Console.WriteLine("==============================");

        // Simulando um processamento (remover depois)
        await Task.Delay(500, cancellationToken);

        return new ProcessCardResult
        {
            Success = true,
            MarkdownOutput = "## Sucesso\nSua demanda chegou ao núcleo da aplicação!"
        };
    }
}
}