using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using AIManual.Api.Adapters;
using AIManual.Api.Core.Options;
using Xunit;
using Xunit.Abstractions;

namespace AIManual.Tests;

public class Module1_TranslatorTests
{
    private readonly ITestOutputHelper _output;

    public Module1_TranslatorTests(ITestOutputHelper output)
    {
        _output = output;
    }

    // Helper: loads the exact User Secrets you configured on AIManual.Api
    private static AzureTranslatorClient CreateLiveClient()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets(typeof(AzureTranslatorClient).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var options = new AzureTranslatorOptions();
        config.GetSection(AzureTranslatorOptions.SectionName).Bind(options);

        return new AzureTranslatorClient(Options.Create(options));
    }

    [Fact]
    public async Task TranslateAsync_SameLanguage_ShortCircuitsWithoutCallingAzure()
    {
        // Dummy key proves zero network call is made when source == target ("en" -> "en")
        var options = Options.Create(new AzureTranslatorOptions
        {
            ApiKey = "dummy-key-never-called",
            Region = "eastus"
        });

        var client = new AzureTranslatorClient(options);
        const string input = "How do I recalibrate the pressure sensor?";

        var result = await client.TranslateAsync(input, targetLanguage: "en", sourceLanguage: "en");

        Assert.Equal(input, result.TranslatedText);
        Assert.Equal("en", result.DetectedSourceLanguage);
    }

    [Fact]
    public async Task TranslateBatchAsync_SameLanguage_ShortCircuitsWithoutCallingAzure()
    {
        var options = Options.Create(new AzureTranslatorOptions
        {
            ApiKey = "dummy-key-never-called",
            Region = "eastus"
        });

        var client = new AzureTranslatorClient(options);
        var inputs = new[] { "Step 1: Power off.", "Step 2: Hold reset." };

        var results = await client.TranslateBatchAsync(inputs, targetLanguage: "en", sourceLanguage: "en");

        Assert.Equal(inputs, results);
    }

    [Fact]
    public async Task TranslateAsync_Live_TranslatesNonEnglishQueryToEnglish()
    {
        var client = CreateLiveClient();
        const string spanishQuery = "¿Cómo reinicio el sensor de presión después de un corte de energía?";

        var result = await client.TranslateAsync(spanishQuery, targetLanguage: "en");

        _output.WriteLine($"Detected Language : {result.DetectedSourceLanguage}");
        _output.WriteLine($"English Query     : {result.TranslatedText}");

        Assert.Equal("es", result.DetectedSourceLanguage);
        Assert.Contains("sensor", result.TranslatedText, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task TranslateBatchAsync_Live_TranslatesEnglishAnswerToArabic()
    {
        var client = CreateLiveClient();
        var englishTexts = new[]
        {
            "Hold the Calibrate button for 5 seconds until the LED flashes amber.",
            "Confirm zero-pressure on the display."
        };

        var translated = await client.TranslateBatchAsync(
            englishTexts,
            targetLanguage: "ar",
            sourceLanguage: "en");

        Assert.Equal(2, translated.Count);
        for (int i = 0; i < translated.Count; i++)
        {
            _output.WriteLine($"[{i}] {translated[i]}");
            Assert.False(string.IsNullOrWhiteSpace(translated[i]));
            Assert.NotEqual(englishTexts[i], translated[i]);
        }
    }
}