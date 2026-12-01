using AIManual.Api.Core.Interfaces;
using AIManual.Api.Core.Models;
using AIManual.Api.Core.Options;
using AIManual.Api.Core.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();



// Bind strongly typed configuration sections
builder.Services.Configure<FoundryAgentOptions>(
    builder.Configuration.GetSection(FoundryAgentOptions.SectionName));

// Register adapters and services against your existing interfaces
builder.Services.AddSingleton<IRagOrchestrator, AgentOrchestrator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.MapOpenApi();


//app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapPost("/api/v1/manuals/query", async (
    ApiDtos.QueryRequest request,
    IRagOrchestrator orchestrator,
    CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.Question))
        return Results.BadRequest(new { error = "Question is required." });

    // Prevent client HTTP timeouts from aborting Azure calls while paused on breakpoints
    var effectiveToken = System.Diagnostics.Debugger.IsAttached
        ? CancellationToken.None
        : cancellationToken;

    var response = await orchestrator.AskAsync(request, effectiveToken);
    return Results.Ok(response);
});

app.MapGet("/api/v1/manuals/languages", (IOptions<FoundryAgentOptions> opts) => Results.Ok(new { supportedLanguages = opts.Value.SupportedLanguages }));
app.Run();
