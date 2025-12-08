using ConfigurationBasics.Models; // Import models namespace for MySettingsOption

var builder = WebApplication.CreateBuilder(args); // Create a WebApplication builder with command-line args

// Swagger configuration for API documentation
builder.Services.AddEndpointsApiExplorer(); // Add support for endpoint API explorer (for Swagger)
builder.Services.AddSwaggerGen(); // Add Swagger generator for API documentation

// Add support for controllers (MVC pattern)
builder.Services.AddControllers(); // Register controllers for handling HTTP requests

// Add configuration from JSON file and bind to options pattern
builder.Services.AddOptions<MySettingsOption>() // Register MySettingsOption for dependency injection
    .Bind(builder.Configuration.GetSection("MySettings")); // Bind "MySettings" section from configuration to MySettingsOption
builder.Configuration.AddJsonFile("MySetings.json", optional: true, reloadOnChange: true); // Add configuration from "MySetings.json" (optional, reload on change)

// Build the application
var app = builder.Build(); // Build the WebApplication

// Enable Swagger middleware for API documentation
app.UseSwagger(); // Enable middleware to serve Swagger JSON
app.UseSwaggerUI(); // Enable middleware to serve Swagger UI

// Map controller routes
app.MapControllers(); // Map attribute-routed controllers

// Run the application
app.Run(); // Start the web application
