using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using AIManual.Api.Adapters;
using AIManual.Api.Core.Models;
using AIManual.Api.Core.Options;
using AIManual.Api.Core.Services;
using Xunit;
using Xunit.Abstractions;

namespace AIManual.Tests;

public class Module4_EndToEndRagTests
{
    private readonly ITestOutputHelper _output;

    public Module4_EndToEndRagTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private (RagOrchestrator Orchestrator, string DeploymentName) CreateLiveOrchestrator()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets(typeof(AzureOpenAiClient).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var translatorOpts = new AzureTranslatorOptions();
        config.GetSection(AzureTranslatorOptions.SectionName).Bind(translatorOpts);

        var searchOpts = new AzureSearchOptions();
        config.GetSection(AzureSearchOptions.SectionName).Bind(searchOpts);

        var dedupOpts = new DeduplicationOptions();
        config.GetSection(DeduplicationOptions.SectionName).Bind(dedupOpts);

        var openAiOpts = new AzureOpenAiOptions();
        config.GetSection(AzureOpenAiOptions.SectionName).Bind(openAiOpts);

        var translator = new AzureTranslatorClient(Options.Create(translatorOpts));
        var search = new AzureAiSearchClient(Options.Create(searchOpts));
        var deduplicator = new ResultDeduplicator(Options.Create(dedupOpts));
        var generator = new AzureOpenAiClient(Options.Create(openAiOpts));

        var orchestrator = new RagOrchestrator(translator, search, deduplicator, generator);
        return (orchestrator, openAiOpts.ChatDeploymentName);
    }

    [Fact]
    public async Task AskAsync_Live_EnglishQuery_ReturnsGroundedAnswerWithCitations()
    {
        var (orchestrator, deployment) = CreateLiveOrchestrator();

        var request = new ApiDtos.QueryRequest(
            Question: "How do I recalibrate the pressure sensor after a power outage?",
            ManualTitle: null,
            TopN: 4);

        var response = await orchestrator.AskAsync(request);

        _output.WriteLine($"Deployment        : {deployment}");
        _output.WriteLine($"Detected Language : {response.Language}");
        _output.WriteLine($"Answer            :\n{response.Answer}\n");
        _output.WriteLine($"Sources ({response.Sources.Count}):");
        foreach (var src in response.Sources)
        {
            _output.WriteLine($"- [{src.Score:F4}] {src.Title} ({src.ChunkId})");
        }

        Assert.Equal("en", response.Language);
        Assert.NotEmpty(response.Sources);
        Assert.True(response.Sources.Count <= 4);
        Assert.Contains("Calibrate", response.Answer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AskAsync_Live_SpanishQuery_TranslatesQueryAndAnswerEndToEnd()
    {
        var (orchestrator, deployment) = CreateLiveOrchestrator();

        var request = new ApiDtos.QueryRequest(
            Question: "¿Cómo recalibro el sensor de presión después de un corte de energía?",
            ManualTitle: null,
            TopN: 3);

        var response = await orchestrator.AskAsync(request);

        _output.WriteLine($"Deployment        : {deployment}");
        _output.WriteLine($"Detected Language : {response.Language}");
        _output.WriteLine($"Spanish Answer    :\n{response.Answer}\n");
        foreach (var src in response.Sources)
        {
            var preview = src.Excerpt.Length > 100 ? src.Excerpt[..100] + "..." : src.Excerpt;
            _output.WriteLine($"- [{src.Score:F4}] {preview.Replace("\n", " ")}");
        }

        Assert.Equal("es", response.Language);
        Assert.NotEmpty(response.Sources);
        Assert.False(string.IsNullOrWhiteSpace(response.Answer));
        Assert.DoesNotContain("I could not find this information", response.Answer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AskAsync_Live_OutOfScopeQuestion_RefusesHallucination()
    {
        var (orchestrator, _) = CreateLiveOrchestrator();

        var request = new ApiDtos.QueryRequest(
            Question: "How do I brew espresso beans using the SmartPump X200?",
            ManualTitle: null,
            TopN: 4);

        var response = await orchestrator.AskAsync(request);

        _output.WriteLine($"Guardrail Answer: {response.Answer}");

        Assert.Contains("could not find", response.Answer, StringComparison.OrdinalIgnoreCase);
    }
}