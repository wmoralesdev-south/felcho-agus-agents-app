using Microsoft.OpenApi;
using Shared.Contracts;
using Shared.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddSharedInfrastructure();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "FameAgent.Api", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "FameAgent.Api v1");
    });
}

app.MapHealthChecks("/health");

app.MapPost("/eligibility/analyze", (EligibilityAnalyzeRequest request) =>
{
    var decision = new PlanDecision(
        CustomerId: request.CustomerId,
        PlanCode: request.PlanCode,
        IsEligible: true,
        MatchedRules: ["bootstrap-rule"]);
    return Results.Ok(decision);
})
.WithName("AnalyzeEligibility")
.WithTags("Eligibility");

app.Run();

internal sealed record EligibilityAnalyzeRequest(Guid CustomerId, string PlanCode);
