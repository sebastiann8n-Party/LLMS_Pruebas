using Microsoft.AspNetCore.Mvc;
using SamanthaLLMServer.Models;
using SamanthaLLMServer.Services;

namespace SamanthaLLMServer.Controllers;

/// <summary>
/// Chat Controller - Endpoints REST para interactuar con el LLM local
/// 
/// SEGURIDAD:
/// - Solo acepta requests de localhost
/// - Valida payloads antes de procesarlos
/// - No expone información sensible en errores
/// - Logging sin datos de usuario
/// </summary>
[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly LocalLLMService _llmService;
    private readonly ILogger<ChatController> _logger;

    // Límites de seguridad
    private const int MaxMessageLength = 4096;
    private const int MaxSystemPromptLength = 2000;
    private const int MaxHistoryMessages = 20;

    public ChatController(LocalLLMService llmService, ILogger<ChatController> logger)
    {
        _llmService = llmService;
        _logger = logger;
    }

    /// <summary>
    /// Health check endpoint
    /// GET /api/chat/health
    /// </summary>
    [HttpGet("health")]
    public async Task<ActionResult<HealthResponse>> Health()
    {
        try
        {
            if (!_llmService.IsInitialized)
            {
                _logger.LogInformation("Health check: inicializando LLM");
                await _llmService.InitializeAsync();
            }

            return Ok(new HealthResponse
            {
                Status = "healthy",
                Model = "phi-3.5-mini",
                ModelLoaded = _llmService.IsInitialized,
                Message = $"LLM server is running [{_llmService.ActiveProvider}]"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en health check");
            return StatusCode(500, new HealthResponse
            {
                Status = "unhealthy",
                ModelLoaded = false,
                Message = "LLM initialization failed"
            });
        }
    }

    /// <summary>
    /// Chat endpoint - Respuesta completa
    /// POST /api/chat/chat
    /// </summary>
    [HttpPost("chat")]
    public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            // Validación de payload
            var validationError = ValidateRequest(request);
            if (!string.IsNullOrEmpty(validationError))
            {
                _logger.LogWarning("Validación fallida: {ValidationError}", validationError);
                return BadRequest(new ChatResponse
                {
                    Message = "",
                    Success = false,
                    Error = validationError,
                    ProcessingTimeMs = (long)(DateTime.UtcNow - startTime).TotalMilliseconds
                });
            }

            // Inicializar LLM si es necesario
            if (!_llmService.IsInitialized)
            {
                _logger.LogInformation("Inicializando LLM en primer request");
                await _llmService.InitializeAsync();
            }

            // Obtener respuesta
            _logger.LogDebug("Procesando chat request. MessageLength={Length}, HasHistory={HasHistory}",
                request.Message.Length, request.History?.Count ?? 0);

            var response = await _llmService.GetResponseAsync(
                userMessage: request.Message,
                systemPrompt: request.SystemPrompt ?? "You are a helpful assistant.",
                history: request.History,
                maxTokens: request.MaxTokens,
                temperature: request.Temperature,
                topP: request.TopP);

            var elapsedMs = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;

            _logger.LogInformation("Chat completado en {ElapsedMs}ms. ResponseLength={ResponseLength}",
                elapsedMs, response.Length);

            return Ok(new ChatResponse
            {
                Message = response,
                Model = "phi-3.5-mini",
                Success = true,
                ProcessingTimeMs = elapsedMs
            });
        }
        catch (Exception ex)
        {
            var elapsedMs = (long)(DateTime.UtcNow - startTime).TotalMilliseconds;
            _logger.LogError(ex, "Error procesando chat request");

            return StatusCode(500, new ChatResponse
            {
                Message = "",
                Success = false,
                Error = "Internal server error",
                ProcessingTimeMs = elapsedMs
            });
        }
    }

    /// <summary>
    /// Chat endpoint - Streaming (Server-Sent Events)
    /// POST /api/chat/stream
    /// </summary>
    [HttpPost("stream")]
    public async Task Stream([FromBody] ChatRequest request)
    {
        try
        {
            // Validación
            var validationError = ValidateRequest(request);
            if (!string.IsNullOrEmpty(validationError))
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new ChatResponse
                {
                    Success = false,
                    Error = validationError
                });
                return;
            }

            // Inicializar LLM si es necesario
            if (!_llmService.IsInitialized)
            {
                _logger.LogInformation("Inicializando LLM en streaming request");
                await _llmService.InitializeAsync();
            }

            // Configurar respuesta para streaming
            Response.ContentType = "text/event-stream";
            Response.Headers.CacheControl = "no-cache";
            Response.Headers.Connection = "keep-alive";

            _logger.LogDebug("Iniciando streaming chat");

            // Enviar tokens conforme se generan
            await foreach (var token in _llmService.GetStreamingResponseAsync(
                userMessage: request.Message,
                systemPrompt: request.SystemPrompt ?? "You are a helpful assistant.",
                history: request.History))
            {
                var data = System.Text.Json.JsonSerializer.Serialize(new { token });
                await Response.WriteAsync($"data: {data}\n\n");
                await Response.Body.FlushAsync();
            }

            _logger.LogInformation("Streaming completado");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en streaming");
            Response.StatusCode = 500;
            await Response.WriteAsJsonAsync(new ChatResponse
            {
                Success = false,
                Error = "Streaming failed"
            });
        }
    }

    /// <summary>
    /// Validar request de chat
    /// Retorna null si es válido, mensaje de error si no
    /// </summary>
    private string? ValidateRequest(ChatRequest request)
    {
        // Mensaje requerido
        if (request == null)
            return "Request cannot be null";

        if (string.IsNullOrWhiteSpace(request.Message))
            return "Message cannot be empty";

        // Longitud de mensaje
        if (request.Message.Length > MaxMessageLength)
            return $"Message exceeds {MaxMessageLength} characters";

        // System prompt
        if (!string.IsNullOrEmpty(request.SystemPrompt) &&
            request.SystemPrompt.Length > MaxSystemPromptLength)
            return $"System prompt exceeds {MaxSystemPromptLength} characters";

        // Historial
        if (request.History != null && request.History.Count > MaxHistoryMessages)
            return $"History exceeds {MaxHistoryMessages} messages";

        if (request.History != null)
        {
            foreach (var msg in request.History)
            {
                if (string.IsNullOrEmpty(msg.Role) || string.IsNullOrEmpty(msg.Content))
                    return "History messages must have role and content";
            }
        }

        // Parámetros de generación
        if (request.MaxTokens < 1 || request.MaxTokens > 4096)
            return "MaxTokens must be between 1 and 4096";

        if (request.Temperature < 0 || request.Temperature > 2)
            return "Temperature must be between 0 and 2";

        if (request.TopP < 0 || request.TopP > 1)
            return "TopP must be between 0 and 1";

        return null; // Válido
    }
}
