namespace CardGenerator.Application.Commands.GenerateTicketOptions
{
    /// <summary>
    /// Representa um "slot" na resposta da geração: um único tópico de ticket
    /// expresso em duas variantes ligeiramente diferentes de Markdown para o usuário escolher.
    /// </summary>
    public class TicketOptionSetDto
    {
        public int SetIndex { get; set; }
        public List<string> Options { get; set; } = new();
    }
}
