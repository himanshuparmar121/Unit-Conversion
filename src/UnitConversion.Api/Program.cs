using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Domain;
using UnitConversion.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Return RFC 7807 ProblemDetails for framework-generated errors (e.g. 400/404/500)
// so that error responses are consistent with those produced by the controllers.
builder.Services.AddProblemDetails();

// Domain services. The catalog is a singleton (immutable, hardcoded data); the
// conversion service is stateless and cheap, registered as a singleton too.
builder.Services.AddSingleton<IUnitCatalog, InMemoryUnitCatalog>();
builder.Services.AddSingleton<IConversionService, ConversionService>();

// OpenAPI / Swagger UI for interactive documentation.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Unit Conversion API",
        Version = "v1",
        Description = "Convert numerical values between units of measurement "
            + "(length, mass, temperature, and more).",
    });

    // Surface the XML doc comments (summaries, examples) in Swagger.
    var xmlPath = Path.Combine(AppContext.BaseDirectory, "UnitConversion.Api.xml");
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Unit Conversion API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at the application root.
    });
}

app.UseHttpsRedirection();

app.MapControllers();

// Redirect the root to Swagger UI outside Development, where RoutePrefix is not empty.
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

// Exposed so an integration-test host could reference the entry point if needed.
public partial class Program;
