using SamanthaLLMServer.Services;

var builder = WebApplication.CreateBuilder(args);

// ========== CONFIGURACIÓN ==========

// 1. Servicios de Aplicación
builder.Services.AddSingleton<LocalLLMService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// 3. CORS - SOLO LOCALHOST (Seguridad)
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalhostOnly", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost", "http://localhost:37856",
                "http://127.0.0.1", "http://127.0.0.1:37856",
                "http://localhost:3000", "http://127.0.0.1:3000")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// 4. Kestrel - SOLO ESCUCHA EN LOCALHOST (Seguridad)
builder.WebHost.UseKestrel(options =>
{
    // HTTP en localhost:37856
    options.ListenLocalhost(37856);
});

// ========== BUILD APP ==========
var app = builder.Build();

// 5. Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("LocalhostOnly");
app.UseAuthorization();
app.MapControllers();

// 6. Inicializar LLM al startup (opcional - carga el modelo)
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("🚀 Samantha LLM Server iniciando...");
logger.LogInformation("🔒 SEGURIDAD: Servidor escucha solo en localhost:37856");
logger.LogInformation("📦 Modelo: Qwen2.5-1.5B ONNX (CUDA — GTX 1050 Ti)");
logger.LogInformation("🌐 Chat UI: http://localhost:37856");

// Precargar modelo al startup — Singleton garantiza que se cargue 1 sola vez
try
{
    var llmService = app.Services.GetRequiredService<LocalLLMService>();
    await llmService.InitializeAsync();
    logger.LogInformation("✅ Modelo cargado: {Provider}", llmService.ActiveProvider);
}
catch (Exception ex)
{
    logger.LogError(ex, "⚠️ Error al cargar modelo al inicio.");
}

app.Run();

