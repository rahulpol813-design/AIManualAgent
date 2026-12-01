
//QueryRequest, QueryResponse, SourceCitation
namespace AIManual.Api.Core.Models
{
    public class ApiDtos
    {
        public record TranslationResult(string TranslatedText, string DetectedSourceLanguage);
        public record SearchCandidate(string ChunkId, string ParentId, string Title, string Content, double Score, float[]? Vector);
        public record ContextChunkContextChunk(string Title, string ChunkId, string Content, double Score);
        public record QueryRequest(string Question, string? ManualTitle = null, string? Language = null, int? TopN = null, string? ConversationId = null);
        public record SourceCitation(string ChunkId, string Title, double Score, string Excerpt);
        public record QueryResponse(string Language, string Answer, IReadOnlyList<SourceCitation> Sources, string? ConversationId = null);
    }
}
