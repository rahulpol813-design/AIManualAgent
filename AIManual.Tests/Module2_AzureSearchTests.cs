using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using AIManual.Api.Adapters;
using AIManual.Api.Core.Options;
using Xunit;
using Xunit.Abstractions;

namespace AIManual.Tests;

public class Module2_AzureSearchTests
{
    private readonly ITestOutputHelper _output;

    public Module2_AzureSearchTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private static AzureAiSearchClient CreateLiveClient()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets(typeof(AzureAiSearchClient).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var options = new AzureSearchOptions();
        config.GetSection(AzureSearchOptions.SectionName).Bind(options);

        return new AzureAiSearchClient(Options.Create(options));
    }

    [Fact]
    public async Task SearchAsync_BlankQuery_ReturnsEmptyWithoutCallingAzure()
    {
        var options = Options.Create(new AzureSearchOptions
        {
            Endpoint = "https://dummy-search.search.windows.net",
            ApiKey = "dummy-key-never-called",
            IndexName = "dummy-index"
        });

        var client = new AzureAiSearchClient(options);

        var results = await client.SearchAsync("   ");

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_Live_ReturnsSemanticChunksFromBlobIndex()
    {
        var client = CreateLiveClient();

        // Replace with a natural-language question relevant to the English PDF you uploaded to Blob Storage
        const string englishQuery = "How do I reset or troubleshoot the device?";

        var candidates = await client.SearchAsync(englishQuery, topK: 5);

        Assert.NotEmpty(candidates);

        _output.WriteLine($"Returned {candidates.Count} candidate(s):");
        foreach (var c in candidates)
        {
            var preview = c.Content.Length > 100 ? c.Content[..100] + "..." : c.Content;
            var vecDims = c.Vector?.Length ?? 0;

            _output.WriteLine($"- [{c.Score:F4}] {c.Title} | ChunkId={c.ChunkId} | VecDims={vecDims}");
            _output.WriteLine($"  Preview: {preview.Replace("\n", " ")}");

            Assert.False(string.IsNullOrWhiteSpace(c.Content));
            Assert.True(c.Score > 0);
        }
    }
}