using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Turning.API.Extensions;
using Turning.API.Middleware;
using Turning.API.Publishers;
using Turning.API.WebSockets;
using Turning.Application.DependencyInjection;
using Turning.Application.Interfaces;
using Turning.Infrastructure.DependencyInjection;
using Turning.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Agregar servicios
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration);

builder.Services.AddSingleton<EnrichedConversationWebSocketManager>();
builder.Services.AddSingleton<IRealTimePublisher, WebSocketRealTimePublisher>();

builder.Services.AddCorsConfiguration();

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "Turning.API";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "Turning.Web";
var jwtSigningKey = builder.Configuration["Jwt:SigningKey"]
    ?? "please-change-this-development-key-with-at-least-32-chars";
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSigningKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// Agregar controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TurningDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configurar middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Turning API v1");
    });
}

app.UseExceptionHandling();
app.UseHttpsRedirection();
app.UseWebSockets();
app.UseCors("AllowSpecific");

app.Map("/ws/enriched-conversation", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    var socketManager = context.RequestServices.GetRequiredService<EnrichedConversationWebSocketManager>();
    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
    var socketId = Guid.NewGuid().ToString();
    await socketManager.AddSocketAsync(socketId, webSocket);
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
