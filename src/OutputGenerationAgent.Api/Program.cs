using Microsoft.OpenApi;
using Shared.Contracts;
using Shared.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddSharedInfrastructure();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "OutputGenerationAgent.Api", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "OutputGenerationAgent.Api v1");
    });
}

app.MapHealthChecks("/health");

app.MapPost("/exports/generate", (ExportRequest request) =>
{
    var artifactName = request.Format switch
    {
        OutputFormat.Pdf => "report.pdf",
        OutputFormat.PowerPoint => "report.pptx",
        OutputFormat.Spreadsheet => "report.xlsx",
        _ => "report.bin"
    };

    return Results.Ok(new ExportResponse(
        Message: "Stub: no binary generated yet.",
        Format: request.Format,
        ArtifactName: artifactName));
})
.WithName("GenerateExport")
.WithTags("Exports");

app.Run();

internal sealed record ExportResponse(string Message, OutputFormat Format, string ArtifactName);
