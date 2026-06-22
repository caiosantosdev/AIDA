namespace CardGenerator.Application.Commands.GenerateTicketOptions
{
    public class ContextCardEvaluation
    {
        public string Name { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }
}
