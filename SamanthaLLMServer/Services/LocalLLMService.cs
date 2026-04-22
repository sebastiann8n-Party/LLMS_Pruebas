using ElBruno.LocalLLMs;
using Microsoft.Extensions.AI;

namespace SamanthaLLMServer.Services;

/// <summary>
/// Servicio para interactuar con el LLM local (Phi-3.5 Mini)
/// Singleton — el modelo se carga una sola vez y persiste en memoria
/// Estrategia: intenta GPU CUDA, si falla usa CPU
/// </summary>
public class LocalLLMService
{
    private readonly ILogger<LocalLLMService> _logger;
    private IChatClient? _client;
    private bool _initialized = false;
    private string _activeProvider = "none";

    public LocalLLMService(ILogger<LocalLLMService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Inicializar el cliente del LLM
    /// Estrategia: GPU (DirectML) → CPU fallback automático
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        // Intento 1: GPU con CUDA (GTX 1050 Ti, CC 6.1, CUDA 12)
        try
        {
            _logger.LogInformation("Intentando inicializar con GPU CUDA (GTX 1050 Ti)...");

            _client = await LocalChatClient.CreateAsync(new LocalLLMsOptions
            {
                Model = KnownModels.Qwen25_15BInstruct,   // 1.5B, ~700 MB VRAM
                ExecutionProvider = ExecutionProvider.Cuda,
            });

            _initialized = true;
            _activeProvider = "CUDA GPU";
            _logger.LogInformation("✅ Modelo cargado con CUDA GPU (Qwen2.5-1.5B)");
            return;
        }
        catch (Exception exGpu)
        {
            _logger.LogWarning("⚠️ GPU CUDA falló: {Message}. Intentando CPU...", exGpu.Message);
        }

        // Intento 2: CPU fallback (siempre funciona)
        try
        {
            _logger.LogInformation("Iniciando con CPU (Qwen2.5-1.5B ONNX)...");

            _client = await LocalChatClient.CreateAsync(new LocalLLMsOptions
            {
                Model = KnownModels.Qwen25_15BInstruct,
                ExecutionProvider = ExecutionProvider.Cpu,
            });

            _initialized = true;
            _activeProvider = "CPU";
            _logger.LogInformation("✅ Modelo cargado con CPU (Qwen2.5-1.5B)");
        }
        catch (Exception exCpu)
        {
            _logger.LogError(exCpu, "❌ Falló GPU y CPU. Modelo no disponible.");
            throw;
        }
    }

    /// <summary>
    /// Obtener respuesta de chat (no-streaming)
    /// </summary>
    public async Task<string> GetResponseAsync(
        string userMessage,
        string systemPrompt = "You are a helpful assistant.",
        List<Models.ChatMessage>? history = null,
        int maxTokens = 256,
        double temperature = 0.7,
        double topP = 0.9)
    {
        if (_client == null)
            throw new InvalidOperationException("LocalLLMService not initialized");

        var messages = new List<ChatMessage>();
        messages.Add(new ChatMessage(ChatRole.System, systemPrompt));

        if (history != null && history.Count > 0)
        {
            foreach (var msg in history)
            {
                var role = msg.Role.ToLower() switch
                {
                    "assistant" => ChatRole.Assistant,
                    "user" => ChatRole.User,
                    "system" => ChatRole.System,
                    _ => ChatRole.User
                };
                messages.Add(new ChatMessage(role, msg.Content));
            }
        }

        messages.Add(new ChatMessage(ChatRole.User, userMessage));

        _logger.LogDebug(
            "Enviando request al LLM [{Provider}]. MessageLength={MessageLength}, HistoryCount={HistoryCount}",
            _activeProvider, userMessage.Length, history?.Count ?? 0);

        var response = await _client.GetResponseAsync(messages);
        return response.Text;
    }

    /// <summary>
    /// Obtener respuesta en streaming (token por token)
    /// </summary>
    public async IAsyncEnumerable<string> GetStreamingResponseAsync(
        string userMessage,
        string systemPrompt = "You are a helpful assistant.",
        List<Models.ChatMessage>? history = null)
    {
        if (_client == null)
            throw new InvalidOperationException("LocalLLMService not initialized");

        var messages = new List<ChatMessage>();
        messages.Add(new ChatMessage(ChatRole.System, systemPrompt));

        if (history != null && history.Count > 0)
        {
            foreach (var msg in history)
            {
                var role = msg.Role.ToLower() switch
                {
                    "assistant" => ChatRole.Assistant,
                    "user" => ChatRole.User,
                    "system" => ChatRole.System,
                    _ => ChatRole.User
                };
                messages.Add(new ChatMessage(role, msg.Content));
            }
        }

        messages.Add(new ChatMessage(ChatRole.User, userMessage));

        await foreach (var update in _client.GetStreamingResponseAsync(messages))
        {
            if (!string.IsNullOrEmpty(update.Text))
            {
                yield return update.Text;
            }
        }
    }

    public bool IsInitialized => _initialized;
    public string ActiveProvider => _activeProvider;
}
