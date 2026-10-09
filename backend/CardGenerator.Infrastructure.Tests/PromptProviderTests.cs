using CardGenerator.Infrastructure.Prompts;
using Xunit;

namespace CardGenerator.Infrastructure.Tests;

public class PromptProviderTests
{
    [Fact]
    public void GetGrillMeInstruction_ShouldLoadEmbeddedResourceWithoutFilePath()
    {
        var provider = new EmbeddedPromptProvider();

        var text = provider.GetGrillMeInstruction();

        Assert.False(string.IsNullOrWhiteSpace(text));
        Assert.Contains("analista de requisitos sênior", text);
        Assert.Contains("\"questions\"", text);
        Assert.Contains("suggestedAnswer", text);
    }

    [Fact]
    public void GetGrillMeInstruction_ShouldReturnSameCachedText()
    {
        var provider = new EmbeddedPromptProvider();

        Assert.Same(provider.GetGrillMeInstruction(), provider.GetGrillMeInstruction());
    }
}

