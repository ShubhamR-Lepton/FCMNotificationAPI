using System.Reflection;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using FCMNotificationAPI.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FCM Notification API",
        Version = "v1",
        Description = "REST API for sending Firebase Cloud Messaging (FCM) push notifications " +
                      "to single devices, multiple devices, and topics, plus topic subscription management."
    });

    // Include XML doc comments so the <summary> descriptions show up in Swagger UI
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Initialize Firebase Admin SDK
try
{
    var serviceAccountPath = Path.Combine(AppContext.BaseDirectory, "service-account.json");
    
    if (!File.Exists(serviceAccountPath))
    {
        throw new FileNotFoundException($"service-account.json not found at {serviceAccountPath}. Please place your Firebase service account JSON file in the application root directory.");
    }

    var credential = GoogleCredential.FromFile(serviceAccountPath);
    FirebaseApp.Create(new AppOptions
    {
        Credential = credential,
        ProjectId = GetProjectIdFromServiceAccount(serviceAccountPath)
    });
}
catch (Exception ex)
{
    throw new InvalidOperationException($"Failed to initialize Firebase: {ex.Message}", ex);
}

// Register services
builder.Services.AddSingleton<IFCMService, FCMService>();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "FCM Notification API v1");
    options.RoutePrefix = "swagger"; // UI served at /swagger
});

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();

// Helper method to extract ProjectId from service account JSON
static string GetProjectIdFromServiceAccount(string filePath)
{
    var json = File.ReadAllText(filePath);
    var document = System.Text.Json.JsonDocument.Parse(json);
    var projectId = document.RootElement.GetProperty("project_id").GetString();
    return projectId ?? throw new InvalidOperationException("project_id not found in service account");
}
