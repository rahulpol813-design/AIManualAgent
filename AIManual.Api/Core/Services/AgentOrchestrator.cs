using AIManual.Api.Core.Interfaces;
using AIManual.Api.Core.Models;
using AIManual.Api.Core.Options;
using Azure;
using Azure.AI.Extensions.OpenAI;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using OpenAI.Responses;
using System.Text.RegularExpressions;
using static AIManual.Api.Core.Models.ApiDtos;

#pragma warning disable AAIP002
#pragma warning disable OPENAI001

namespace AIManual.Api.Core.Services
{
    public class AgentOrchestrator : IRagOrchestrator
    {
        //public ProjectResponsesClient _responsesClient { get; set; }
        public FoundryAgentOptions _options { get; set; }
        private AIProjectClient _projectClient { get; set; }
        public ProjectConversationsClient _conversationsClient { get; set; }
        public AgentOrchestrator(IOptions<FoundryAgentOptions> Options)
        {
            _options = Options.Value;

            if (string.IsNullOrWhiteSpace(_options.Endpoint))
                throw new ArgumentException("AgentOrchestrator:Endpoint is required.", nameof(Options));
            if (string.IsNullOrWhiteSpace(_options.ApiKey))
                throw new ArgumentException("AgentOrchestrator:ApiKey is required.", nameof(Options));
            if (string.IsNullOrWhiteSpace(_options.AgentName))
                throw new ArgumentException("AgentOrchestrator:AgentName is required.", nameof(Options));

            _projectClient = new AIProjectClient(new Uri(_options.Endpoint), new DefaultAzureCredential());
            _conversationsClient = _projectClient.ProjectOpenAIClient.GetProjectConversationsClient();
        }
        public async Task<ApiDtos.QueryResponse> AskAsync(ApiDtos.QueryRequest request, CancellationToken cancellationToken = default)
        {
            if( string.IsNullOrWhiteSpace(request.Question))
                throw new ArgumentException("Question cannot be empty.", nameof(request));

            string? conversationId = request.ConversationId?.Trim();
            if (string.IsNullOrWhiteSpace(conversationId))
            {
                var conv = await _conversationsClient.CreateProjectConversationAsync(cancellationToken: cancellationToken);
                conversationId = conv.Value.Id; 
            }
            

            string prompt = BuildPrompt(request.Question, request.ManualTitle);
            var responsesClient = _projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(_options.AgentName, conversationId);
            var response = await responsesClient.CreateResponseAsync(prompt, cancellationToken: cancellationToken);
            var answerText = response.Value.GetOutputText()?.Trim()??string.Empty;

            return new ApiDtos.QueryResponse(
            Answer: answerText,
            Language: "auto-agent",
            ConversationId: conversationId,
            Sources: ExtractCitations(response));

        }

        private string BuildPrompt(string question, string? manualTitle)
        {
            return string.IsNullOrWhiteSpace(manualTitle)
            ? question
            : $"[Target Manual: {manualTitle}]\n{question}";
        }

        private List<SourceCitation> ExtractCitations(ResponseResult response)
        {
            var citations = new List<ApiDtos.SourceCitation>();
            int idx = 1;

            foreach (var item in response.OutputItems)
            {
                if (item is not MessageResponseItem messageItem)
                    continue;

                foreach (ResponseContentPart part in messageItem.Content)
                {
                    foreach (ResponseMessageAnnotation annotation in part.OutputTextAnnotations)
                    {
                        if (annotation is UriCitationMessageAnnotation uriCitation)
                        {
                            citations.Add(new ApiDtos.SourceCitation(
                                ChunkId: $"foundry_ref_{idx++}",
                                Title: uriCitation.Title ?? "SmartPump X200 Manual",
                                Score: 1.0,
                                Excerpt: uriCitation.Uri?.ToString() ?? string.Empty));
                        }
                        else if (annotation is FileCitationMessageAnnotation fileCitation)
                        {
                            citations.Add(new ApiDtos.SourceCitation(
                                ChunkId: fileCitation.FileId ?? $"foundry_file_{idx++}",
                                Title: fileCitation.Filename ?? "SmartPump X200 Manual",
                                Score: 1.0,
                                Excerpt: $"Cited file: {fileCitation.Filename}"));
                        }
                    }
                }
            }
            return citations;
        }
    }
}
