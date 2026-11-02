namespace CardGenerator.Infrastructure.Configuration;

public class TicketOptions
{
    public const string SectionName = "Tickets";

    public List<string> EnabledTypes { get; set; } = new() { "Feature", "Bug", "Spike", "Tarefa Técnica" };
}
