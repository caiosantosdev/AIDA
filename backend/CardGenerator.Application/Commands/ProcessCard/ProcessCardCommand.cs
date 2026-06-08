using CardGenerator.Application.Commands.ProcessCard;
using MediatR;

namespace CardGenerator.Application.Commands.ProcessCard
{
    public class ProcessCardCommand : IRequest<ProcessCardResult>
    {
        public string RawContent { get; set; } = string.Empty;
    }
}