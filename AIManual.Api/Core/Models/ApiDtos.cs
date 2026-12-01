
//QueryRequest, QueryResponse, SourceCitation
namespace AIManual.Api.Core.Models
{
    public class ApiDtos
    {
        public record QueryRequest(string Question, string? ManualTitle = null, string? Language = null, int? TopN = null, string? ConversationId = null);
        public record SourceCitation(string ChunkId, string Title, string Excerpt);
        public record QueryResponse(string Answer, IReadOnlyList<SourceCitation> Sources, string? ConversationId = null);
    }
}
