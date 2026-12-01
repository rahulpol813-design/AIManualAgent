using Microsoft.Extensions.Options;
using AIManual.Api.Core.Models;
using AIManual.Api.Core.Options;
using AIManual.Api.Core.Services;
using Xunit;
using Xunit.Abstractions;

namespace AIManual.Tests;

public class Module3_DeduplicatorTests
{
    private readonly ITestOutputHelper _output;

    public Module3_DeduplicatorTests(ITestOutputHelper output)
    {
        _output = output;
    }

    private static ResultDeduplicator CreateDeduplicator(DeduplicationOptions? opts = null)
        => new(Options.Create(opts ?? new DeduplicationOptions()));

    [Fact]
    public void Deduplicate_DropsCandidatesBelowMinScoreThreshold()
    {
        var dedup = CreateDeduplicator(new DeduplicationOptions { MinScoreThreshold = 0.35 });

        var candidates = new[]
        {
            new ApiDtos.SearchCandidate("doc1_pages_1", "doc1", "SmartPump X200", "Relevant calibration step.", 0.82, null),
            new ApiDtos.SearchCandidate("doc1_pages_2", "doc1", "SmartPump X200", "Off-topic warranty boilerplate.", 0.21, null),
            new ApiDtos.SearchCandidate("doc1_pages_3", "doc1", "SmartPump X200", "Unrelated shipping notice.", 0.34, null)
        };

        var result = dedup.Deduplicate(candidates);

        Assert.Single(result);
        Assert.Equal("doc1_pages_1", result[0].ChunkId);
    }

    [Fact]
    public void Deduplicate_MergesAdjacentChunksAndTrimsOverlappingText()
    {
        var dedup = CreateDeduplicator();
        const string overlap = "Hold the Calibrate button for 5 seconds until the LED flashes amber.";

        var chunk1 = new ApiDtos.SearchCandidate(
            ChunkId: "manualA_pages_4",
            ParentId: "manualA",
            Title: "SmartPump X200",
            Content: $"After a power outage, inspect the valve. {overlap}",
            Score: 0.78,
            Vector: new[] { 1f, 0f, 0f });

        var chunk2 = new ApiDtos.SearchCandidate(
            ChunkId: "manualA_pages_5",
            ParentId: "manualA",
            Title: "SmartPump X200",
            Content: $"{overlap} Then confirm zero-pressure on the display.",
            Score: 0.91,
            Vector: new[] { 0.9f, 0.1f, 0f });

        var result = dedup.Deduplicate(new[] { chunk2, chunk1 }); // intentionally out of order

        Assert.Single(result);
        _output.WriteLine($"Merged Content: {result[0].Content}");

        // Overlap should appear only once, and the higher score/vector should win
        int firstIdx = result[0].Content.IndexOf(overlap, StringComparison.OrdinalIgnoreCase);
        int lastIdx = result[0].Content.LastIndexOf(overlap, StringComparison.OrdinalIgnoreCase);
        Assert.True(firstIdx >= 0);
        Assert.Equal(firstIdx, lastIdx);
        Assert.Contains("confirm zero-pressure", result[0].Content);
        Assert.Equal(0.91, result[0].Score);
    }

    [Fact]
    public void Deduplicate_DoesNotMergeDifferentParentsOrNonAdjacentChunks()
    {
        var dedup = CreateDeduplicator();

        var candidates = new[]
        {
            new ApiDtos.SearchCandidate("docA_pages_1", "docA", "Manual A", "Section 1: Overview of pump.", 0.85, new[] { 1f, 0f, 0f }),
            new ApiDtos.SearchCandidate("docA_pages_3", "docA", "Manual A", "Section 3: Error code E04.", 0.80, new[] { 0f, 1f, 0f }),
            new ApiDtos.SearchCandidate("docB_pages_2", "docB", "Manual B", "Section 2: Filter replacement.", 0.75, new[] { 0f, 0f, 1f })
        };

        var result = dedup.Deduplicate(candidates, topN: 4);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void Deduplicate_MmrDropsHardDuplicateVectorsAndPromotesDiversePassage()
    {
        var dedup = CreateDeduplicator(new DeduplicationOptions
        {
            MmrLambda = 0.7,
            HardDuplicateThreshold = 0.88,
            TopN = 2
        });

        var candidates = new[]
        {
            // Top result: O-ring leak warning in Chapter 1
            new ApiDtos.SearchCandidate("doc1_pages_1", "doc1", "SmartPump X200", "Inspect O-rings for wear and replace if leaking.", 0.92, new[] { 1.0f, 0.0f, 0.0f }),
            // Near-duplicate boilerplate in Chapter 6 (cosine sim ~ 0.99 > 0.88) -> must be dropped
            new ApiDtos.SearchCandidate("doc1_pages_9", "doc1", "SmartPump X200", "WARNING: Always inspect O-rings for wear if leaking.", 0.90, new[] { 0.99f, 0.05f, 0.0f }),
            // Distinct troubleshooting angle (pressure limit) -> must be selected second
            new ApiDtos.SearchCandidate("doc1_pages_5", "doc1", "SmartPump X200", "Verify inlet pressure does not exceed 80 PSI.", 0.76, new[] { 0.0f, 1.0f, 0.0f })
        };

        var result = dedup.Deduplicate(candidates, topN: 2);

        Assert.Equal(2, result.Count);
        Assert.Equal("doc1_pages_1", result[0].ChunkId);
        Assert.Equal("doc1_pages_5", result[1].ChunkId);
    }

    [Fact]
    public void Deduplicate_NullVectors_FallsBackToLexicalJaccardDuplicateGuard()
    {
        var dedup = CreateDeduplicator(new DeduplicationOptions
        {
            HardDuplicateThreshold = 0.80,
            TopN = 3
        });

        var candidates = new[]
        {
            new ApiDtos.SearchCandidate("doc1_pages_1", "doc1", "SmartPump X200", "Disconnect power before opening the pump housing cover.", 0.88, null),
            new ApiDtos.SearchCandidate("doc1_pages_8", "doc1", "SmartPump X200", "Disconnect power before opening the pump housing cover!", 0.85, null),
            new ApiDtos.SearchCandidate("doc1_pages_4", "doc1", "SmartPump X200", "Flush the intake strainer with clean water monthly.", 0.72, null)
        };

        var result = dedup.Deduplicate(candidates, topN: 3);

        Assert.Equal(2, result.Count);
        Assert.Equal("doc1_pages_1", result[0].ChunkId);
        Assert.Equal("doc1_pages_4", result[1].ChunkId);
    }
}