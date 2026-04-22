# CLAUDE.md — SamanthaLLM + Phi-3.5 Mini: Guía Operativa

## Estado Actual del Stack

| Componente | Estado |
|-----------|--------|
| .NET SDK | **10.0** |
| Puerto | **37856** (localhost only) |
| GPU | **NVIDIA GTX 1050 Ti via DirectML** |
| Modelo | **Phi-3.5 Mini Instruct — gpu/gpu-int4-awq-block-128** |
| Chat UI | **http://localhost:37856** |
| Python | 3.12+ |

---

## Arquitectura

```
X:\VSSTUDIO\
├── SamanthaLLMServer\        ← Servidor REST (.NET 10)
│   ├── Controllers\
│   │   └── ChatController.cs       # GET /health, POST /chat, POST /stream
│   ├── Services\
│   │   └── LocalLLMService.cs      # DirectML + Phi-3.5 Mini
│   ├── Models\
│   │   ├── ChatRequest.cs
│   │   └── ChatResponse.cs
│   ├── wwwroot\
│   │   └── index.html              # Chat UI (dark cyberpunk theme)
│   ├── Program.cs                  # Kestrel localhost:37856, CORS, static files
│   └── appsettings.json
│
├── ElBruno.LocalLLMs\             ← Librería local (ProjectReference)
│   └── src\ElBruno.LocalLLMs\
│       └── Models\KnownModels.cs   # Phi35MiniInstruct = GPU AWQ variant
│
└── samantha\                      ← Cliente Python
    ├── local_llm_client.py        # LocalLLMClientSync (asyncio.run compatible)
    ├── personality_llm_integration.py  # PersonalityEngineWithLLM
    └── scripts\samantha.py        # CLI interactivo
```

**Dependencia crítica:** `SamanthaLLMServer` referencia `ElBruno.LocalLLMs` como `ProjectReference` local,
NO como NuGet. El NuGet 0.1.0 tiene un bug con wildcards en rutas de descarga.

---

## Prerrequisitos

| Requisito | Versión |
|-----------|---------|
| .NET SDK | 10.0+ |
| Python | 3.12+ |
| RAM | 8 GB mínimo |
| Disco libre | 5 GB (modelo GPU AWQ ~2.3 GB) |
| GPU | NVIDIA GTX 1050 Ti (DirectML — no requiere CUDA) |
| OS | Windows 10/11 |

```bash
# Verificar .NET
dotnet --version   # debe mostrar 10.x.x

# Verificar Python
python --version   # debe mostrar 3.12.x
```

---

## Iniciar el Servidor

```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run --configuration Release
```

**Primera ejecución:** descarga el modelo GPU (~2.3 GB) desde HuggingFace. Puede tardar 5-15 min según conexión.
**Ejecuciones siguientes:** carga desde caché local en segundos.

**Logs esperados al iniciar:**
```
info: 🚀 Samantha LLM Server iniciando...
info: 🔒 SEGURIDAD: Servidor escucha solo en localhost:37856
info: 📦 Modelo: Phi-3.5 Mini GPU INT4 AWQ (DirectML — GTX 1050 Ti)
info: 🌐 Chat UI: http://localhost:37856
```

---

## Chat UI

Abrir en el navegador:
```
http://localhost:37856
```

Interfaz dark/cyberpunk con:
- Chat en tiempo real (streaming SSE)
- Panel de system prompt (toggle)
- Chips de mensajes rápidos
- Estadísticas de respuesta (modelo, provider, tiempo)
- Renderizado markdown

---

## Health Check

```bash
curl http://localhost:37856/api/chat/health
```

**Respuesta cuando el modelo está listo:**
```json
{
  "status": "healthy",
  "model": "phi-3.5-mini",
  "modelLoaded": true,
  "message": "Server is running and model is loaded"
}
```

Si `modelLoaded` es `false`: el modelo aún se está inicializando (primera carga). Reintentar en 30s.

---

## Endpoints de la API

### POST /api/chat/chat — Respuesta completa
```bash
curl -X POST http://localhost:37856/api/chat/chat \
  -H "Content-Type: application/json" \
  -d "{
    \"message\": \"Hola, ¿qué es la inteligencia artificial?\",
    \"systemPrompt\": \"Eres Samantha, una asistente amigable y concisa.\",
    \"maxTokens\": 200,
    \"temperature\": 0.7
  }"
```

### POST /api/chat/stream — Streaming SSE (token por token)
```bash
curl -X POST http://localhost:37856/api/chat/stream \
  -H "Content-Type: application/json" \
  -H "Accept: text/event-stream" \
  -d "{
    \"message\": \"Explica la IA en 3 oraciones.\",
    \"maxTokens\": 256,
    \"temperature\": 0.5
  }"
```

### Con historial de conversación
```bash
curl -X POST http://localhost:37856/api/chat/chat \
  -H "Content-Type: application/json" \
  -d "{
    \"message\": \"¿Y cuál fue mi primera pregunta?\",
    \"history\": [
      {\"role\": \"user\", \"content\": \"Hola\"},
      {\"role\": \"assistant\", \"content\": \"¡Hola! ¿En qué puedo ayudarte?\"}
    ],
    \"maxTokens\": 150
  }"
```

---

## Parámetros de la API

| Parámetro | Tipo | Default | Límite | Descripción |
|-----------|------|---------|--------|-------------|
| `message` | string | — | 4096 chars | Mensaje del usuario (requerido) |
| `systemPrompt` | string | "You are a helpful assistant." | 2000 chars | Instrucción de sistema |
| `history` | array | [] | 20 mensajes | Historial de conversación |
| `maxTokens` | int | 256 | 1-4096 | Tokens máximos a generar |
| `temperature` | float | 0.7 | 0-2 | Creatividad |
| `topP` | float | 0.9 | 0-1 | Nucleus sampling |

---

## Cliente Python

```bash
# Instalar dependencias
pip install aiohttp python-dotenv

# Test rápido del cliente
cd X:\VSSTUDIO\samantha
python -c "
from local_llm_client import LocalLLMClientSync
client = LocalLLMClientSync('http://localhost:37856')
print('Health:', client.health_check())
r = client.chat('Hola, ¿cómo estás?', max_tokens=100)
print('Respuesta:', r.message)
print('Tiempo:', r.processing_time_ms, 'ms')
"
```

## Samantha completa (modo interactivo)

```bash
cd X:\VSSTUDIO\samantha\scripts
python samantha.py -i
```

O con un mensaje único:
```bash
python samantha.py "¿Qué es la inteligencia artificial?"
```

---

## Swagger UI

```
http://localhost:37856/swagger
```

Disponible en modo Development (por defecto). Permite probar endpoints desde el navegador.

---

## Troubleshooting

### Puerto 37856 en uso
```bash
netstat -ano | findstr :37856
taskkill /PID <pid> /F
```

### Modelo no se descarga (error wildcard/404)
- Asegurar que el proyecto usa `ProjectReference` a `ElBruno.LocalLLMs` local, NO el NuGet 0.1.0
- El NuGet 0.1.0 tiene un bug que pasa literales `*` a la URL de descarga → HTTP 404
- El código local resuelve primero via `https://huggingface.co/api/models/{repoId}` y expande el patrón

### Respuestas lentas en CPU
- La GPU GTX 1050 Ti (DirectML) está configurada por defecto — verificar que `ExecutionProvider.DirectML` está activo en `LocalLLMService.cs`
- En CPU esperado: 30-60s para 256 tokens. Con GPU: 2-5s.

### Error `AllowedHosts` bloqueando requests
- `appsettings.json` debe tener `"AllowedHosts": "*"` (no `"127.0.0.1,localhost"` — rechaza requests con puerto en el Host header)

### Error `Timeout context manager should be used inside a task`
- Python 3.12 + aiohttp 3.13 incompatibilidad con `loop.run_until_complete()`
- `LocalLLMClientSync` en `local_llm_client.py` usa `asyncio.run()` por llamada — esto crea un Task propio y evita el error

### Double bind en Kestrel
- NO poner sección `Kestrel` en `appsettings.json` si ya se configura en `Program.cs` con `UseKestrel()`
- El archivo `appsettings.json` actual no tiene sección Kestrel (eliminada para evitar conflicto)

---

## Configuración GPU (ya activa)

En [LocalLLMService.cs](X:\VSSTUDIO\SamanthaLLMServer\Services\LocalLLMService.cs):
```csharp
_client = await LocalChatClient.CreateAsync(new LocalLLMsOptions
{
    Model = KnownModels.Phi35MiniInstruct,   // gpu/gpu-int4-awq-block-128
    ExecutionProvider = ExecutionProvider.DirectML,  // GTX 1050 Ti
});
```

**DirectML** funciona con cualquier GPU en Windows (NVIDIA/AMD/Intel) sin CUDA. La GTX 1050 Ti
está soportada desde DirectX 12 Feature Level 11.0.

---

## Comandos Rápidos

```bash
# Iniciar servidor
cd X:\VSSTUDIO\SamanthaLLMServer && dotnet run --configuration Release

# Health check
curl http://localhost:37856/api/chat/health

# Chat rápido
curl -X POST http://localhost:37856/api/chat/chat -H "Content-Type: application/json" -d "{\"message\":\"test\",\"maxTokens\":50}"

# Chat UI en navegador
start http://localhost:37856

# Swagger
start http://localhost:37856/swagger

# Cliente Python interactivo
cd X:\VSSTUDIO\samantha\scripts && python samantha.py -i
```
