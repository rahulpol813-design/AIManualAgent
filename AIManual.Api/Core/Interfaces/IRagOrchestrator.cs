
//End-to-end multilingual Q&A contract
using AIManual.Api.Core.Models;

namespace AIManual.Api.Core.Interfaces
{
    public interface IRagOrchestrator
    {
        Task<ApiDtos.QueryResponse> AskAsync(
        ApiDtos.QueryRequest request,
        CancellationToken cancellationToken = default);
    }
}
