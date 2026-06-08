namespace CardGenerator.Application.Commands.ProcessCard
{
    public class ProcessCardResult
    {
        public bool Success { get; set; }
        public string MarkdownOutput { get; set; } = string.Empty;
    }
}