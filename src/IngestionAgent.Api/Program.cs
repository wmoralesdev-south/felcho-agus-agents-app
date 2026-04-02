using Microsoft.OpenApi;
using Shared.Contracts;
using Shared.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddSharedInfrastructure();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "IngestionAgent.Api", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "IngestionAgent.Api v1");
    });
}

app.MapHealthChecks("/health");

app.MapPost("/customers", (IngestCustomerRequest request) =>
{
    var record = new CustomerRecord(
        Id: Guid.NewGuid(),
        DisplayName: request.DisplayName,
        CreatedAtUtc: DateTimeOffset.UtcNow);
    return Results.Created($"/customers/{record.Id}", record);
})
.WithName("IngestCustomer")
.WithTags("Customers");

app.Run();

internal sealed record IngestCustomerRequest(string DisplayName);
