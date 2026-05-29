using UserManagementAPI.Middleware;
using UserManagementAPI.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// CONFIGURE SERVICES (Dependency Injection)
// ========================================

// Add Controllers with API behavior options
builder.Services.AddControllers();

// Configure Dependency Injection for Services
// Register IUserService with UserService implementation.
// Use Singleton lifetime for in-memory storage so data persists across requests.
builder.Services.AddSingleton<IUserService, UserService>();

// Add OpenAPI/Swagger support for API documentation
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy (optional, but useful for frontend applications)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add logging configuration
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// ========================================
// CONFIGURE MIDDLEWARE PIPELINE
// ========================================

// Global Exception Handling Middleware (should be first)
app.UseGlobalExceptionHandler();

// Custom Logging Middleware
app.UseRequestLogging();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Enable Swagger and Swagger UI in development
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
        options.RoutePrefix = "swagger";
    });

    // Enable OpenAPI/Swagger in development
    app.MapOpenApi();

    // Add Scalar UI for interactive API testing (modern alternative to Swagger UI for .NET 10)
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("User Management API")
               .WithTheme(ScalarTheme.Purple)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

// Enable HTTPS redirection outside Development to avoid local profile warnings.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Enable CORS
app.UseCors("AllowAll");

// Enable Authorization middleware
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

// Provide a friendly root endpoint instead of returning 404 for '/'
app.MapGet("/", (IHostEnvironment env) =>
    env.IsDevelopment()
        ? Results.Redirect("/scalar/v1")
        : Results.Ok(new { message = "User Management API is running" }));

// Log application startup
app.Logger.LogInformation("User Management API started successfully");
app.Logger.LogInformation("Swagger UI available at: /swagger");
app.Logger.LogInformation("API Documentation (Scalar UI) available at: /scalar/v1");
app.Logger.LogInformation("OpenAPI specification available at: /openapi/v1.json");

app.Run();
