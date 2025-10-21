// WebApplicationBuilder configures services and settings
var builder = WebApplication.CreateBuilder(args);

// ─── Service Registration ───
// Register controller services (scans for [ApiController] classes)
builder.Services.AddControllers();

// OpenAPI/Swagger for API documentation (learn more: https://aka.ms/aspnet/openapi)
builder.Services.AddOpenApi();

// Build the application with registered services
var app = builder.Build();

// ─── HTTP Request Pipeline Configuration ───
// Middleware executes in the order defined below

if (app.Environment.IsDevelopment())
{
    // Enable OpenAPI endpoint in development only
    app.MapOpenApi();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// Map controller endpoints (discovers routes from [Route] attributes)
app.MapControllers();

// Start the web server and listen for requests
app.Run();
