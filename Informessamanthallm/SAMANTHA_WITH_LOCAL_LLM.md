# 🚀 Samantha + ElBruno.LocalLLMs — Guía de Integración Completa

## 📋 Problema Actual (Limitaciones a Superar)

**Samantha actualmente:**
- ❌ Depende de APIs externas (Azure, MiniMax)
- ❌ Requiere conexión a internet
- ❌ Costos mensuales por uso
- ❌ Rate limiting y demoras
- ❌ Privacidad: datos enviados a terceros
- ❌ Latencia de red

**Solución de Bruno Capuano:**
- ✅ LLMs ejecutándose **completamente en local**
- ✅ **Sin conexión a internet** (después de descargar modelo)
- ✅ **Costo cero** por inferencia
- ✅ **Sin rate limiting**
- ✅ **Privacidad total** — nada sale de tu máquina
- ✅ **Latencia baja** — CPU/GPU local
- ✅ Integración con **Microsoft.Extensions.AI** (estándar .NET)

---

## 🎯 Tres Estrategias de Integración

### Estrategia 1: Python Puro (Más Simple)
```
Samantha Python
    ↓
Llamadas a LocalLLM (vía Python bindings)
    ↓
Respuesta local
```
**Ventaja:** Mantiene todo en Python, cambios mínimos  
**Desventaja:** Necesita .NET instalado, más complejidad

### Estrategia 2: Servidor .NET (Recomendado)
```
Samantha Python
    ↓ (HTTP requests)
    ↓
Servidor .NET + ElBruno.LocalLLMs
    ↓ (CPU/GPU local)
    ↓
Respuesta
```
**Ventaja:** Separación clara, Python y .NET no interfieren, escalable  
**Desventaja:** Requiere servidor ejecutándose

### Estrategia 3: Wrapper Híbrido (Máxima Control)
```
Samantha Python
    ↓
Python+.NET interop (pythonnet)
    ↓
ElBruno.LocalLLMs
    ↓
Respuesta
```
**Ventaja:** Mejor rendimiento, integración directa  
**Desventaja:** Complejidad aumentada

---

## 🎬 Recomendación: Estrategia 2 (Servidor .NET)

Por qué es la mejor opción:

1. **Desacoplamiento limpio** — Python y .NET son independientes
2. **Fácil debugging** — puedes probar el servidor .NET separadamente
3. **Escalabilidad** — puedes ejecutar múltiples workers
4. **Reemplazo drop-in** — cambiar OpenAI API por LocalLLM es trivial
5. **Futuro-proof** — compatible con otras integraciones

---

## 📦 Paso 1: Instalación y Configuración Básica

### 1.1 Requisitos

```
✅ .NET 8.0+ o .NET 10.0 (https://dotnet.microsoft.com/download)
✅ Python 3.8+ (ya tienes, para Samantha)
✅ Disco: 8-16 GB por modelo
✅ RAM: mínimo 8 GB, recomendado 16+ GB
✅ GPU (opcional): NVIDIA (CUDA) o cualquier GPU en Windows (DirectML)
```

Verifica instalación:
```powershell
dotnet --version
python --version
```

---

## 🔧 Paso 2: Crear Servidor .NET con ElBruno.LocalLLMs

### 2.1 Crear proyecto .NET

```powershell
# Navegar a X:\VSSTUDIO
cd X:\VSSTUDIO

# Crear solución
dotnet new globaljson --sdk-version 8.0
dotnet new sln -n SamanthaLocalLLM

# Crear proyecto ASP.NET Core
dotnet new webapi -n SamanthaLLMServer -f net8.0
cd SamanthaLLMServer
```

### 2.2 Agregar dependencias

```powershell
dotnet add package ElBruno.LocalLLMs
# Opcional: para GPU
# dotnet add package Microsoft.ML.OnnxRuntimeGenAI.DirectML

cd ..
dotnet sln SamanthaLocalLLM.sln add SamanthaLLMServer/SamanthaLLMServer.csproj
```

### 2.3 Crear controlador de chat

**Archivo: `SamanthaLLMServer/Controllers/ChatController.cs`**

```csharp
using ElBruno.LocalLLMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;

namespace SamanthaLLMServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController(IChatClient chatClient) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message cannot be empty");

        try
        {
            var messages = new List<ChatMessage>();
            
            // System prompt opcional
            if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
                messages.Add(new(ChatRole.System, request.SystemPrompt));
            
            // Agregar historial si viene
            if (request.History?.Count > 0)
                messages.AddRange(request.History);

            // User message actual
            messages.Add(new(ChatRole.User, request.Message));

            // Obtener respuesta
            var response = await chatClient.GetResponseAsync(messages);
            
            return Ok(new ChatResponse 
            { 
                Message = response.Text,
                Model = "local-llm",
                Success = true
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("chat/stream")]
    public async Task Stream([FromBody] ChatRequest request)
    {
        Response.Headers.ContentType = "text/event-stream";
        using (var writer = new StreamWriter(Response.Body))
        {
            var messages = new List<ChatMessage>();
            if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
                messages.Add(new(ChatRole.System, request.SystemPrompt));
            if (request.History?.Count > 0)
                messages.AddRange(request.History);
            messages.Add(new(ChatRole.User, request.Message));

            await foreach (var chunk in chatClient.GetStreamingResponseAsync(messages))
            {
                await writer.WriteAsync($"data: {chunk.Text}\n\n");
                await writer.FlushAsync();
            }
        }
    }

    [HttpGet("health")]
    public IActionResult Health()
        => Ok(new { status = "healthy", model = "local-llm" });
}

public class ChatRequest
{
    public string Message { get; set; } = "";
    public string? SystemPrompt { get; set; }
    public List<ChatMessage>? History { get; set; }
}

public class ChatResponse
{
    public string Message { get; set; } = "";
    public string Model { get; set; } = "";
    public bool Success { get; set; }
}
```

### 2.4 Configurar Startup

**Archivo: `SamanthaLLMServer/Program.cs`**

```csharp
using ElBruno.LocalLLMs;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Registrar LocalLLMs
builder.Services.AddLocalLLMs(options =>
{
    // Cambiar modelo según necesidad
    options.Model = KnownModels.Phi35MiniInstruct; // Rápido, 3.8B
    // options.Model = KnownModels.Qwen25_7B; // Más potente, 7B
    
    // GPU (opcional)
    // options.ExecutionProvider = ExecutionProvider.DirectML;
});

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
app.UseCors("AllowAll");
app.MapControllers();

Console.WriteLine("🚀 Samantha Local LLM Server iniciado en http://localhost:5000");
Console.WriteLine("📦 Modelo descargándose en primer uso...");

app.Run();
```

### 2.5 Ejecutar servidor

```powershell
cd SamanthaLLMServer
dotnet run
```

**Output esperado:**
```
🚀 Samantha Local LLM Server iniciado en http://localhost:5000
📦 Modelo descargándose en primer uso...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

---

## 🐍 Paso 3: Adaptar Samantha (Python) para Usar LocalLLM

### 3.1 Crear cliente HTTP para llamar al servidor

**Archivo: `samantha/scripts/local_llm_client.py`**

```python
import httpx
import json
from typing import Optional, List
from dataclasses import dataclass

@dataclass
class ChatMessage:
    role: str
    content: str

class LocalLLMClient:
    """Cliente HTTP para conectar Samantha al servidor LocalLLM en .NET"""
    
    def __init__(self, server_url: str = "http://localhost:5000"):
        self.server_url = server_url
        self.client = httpx.Client(timeout=None)  # Sin timeout para respuestas largas
    
    async def chat(
        self,
        message: str,
        system_prompt: Optional[str] = None,
        history: Optional[List[ChatMessage]] = None
    ) -> str:
        """Obtener respuesta del LLM local"""
        
        # Construir payload
        payload = {
            "message": message,
            "systemPrompt": system_prompt,
            "history": [
                {"role": h.role, "content": h.content}
                for h in (history or [])
            ]
        }
        
        try:
            response = self.client.post(
                f"{self.server_url}/api/chat/chat",
                json=payload
            )
            response.raise_for_status()
            
            result = response.json()
            return result["message"]
        
        except httpx.HTTPError as e:
            raise Exception(f"Local LLM server error: {e}")
        except json.JSONDecodeError as e:
            raise Exception(f"Invalid response from Local LLM server: {e}")
    
    async def stream_chat(
        self,
        message: str,
        system_prompt: Optional[str] = None,
        history: Optional[List[ChatMessage]] = None
    ):
        """Streaming de respuesta del LLM local (token por token)"""
        
        payload = {
            "message": message,
            "systemPrompt": system_prompt,
            "history": [
                {"role": h.role, "content": h.content}
                for h in (history or [])
            ]
        }
        
        try:
            with self.client.stream(
                "POST",
                f"{self.server_url}/api/chat/chat/stream",
                json=payload
            ) as response:
                response.raise_for_status()
                
                async for line in response.aiter_lines():
                    if line.startswith("data: "):
                        token = line[6:]  # Quitar "data: "
                        if token:
                            yield token
        
        except httpx.HTTPError as e:
            raise Exception(f"Local LLM server streaming error: {e}")
    
    def health_check(self) -> bool:
        """Verificar si el servidor está activo"""
        try:
            response = self.client.get(
                f"{self.server_url}/api/chat/health",
                timeout=5
            )
            return response.status_code == 200
        except:
            return False
    
    def close(self):
        """Cerrar conexión"""
        self.client.close()
    
    def __enter__(self):
        return self
    
    def __exit__(self, *args):
        self.close()
```

### 3.2 Adaptar Personality Engine de Samantha

**Modificación a: `samantha/scripts/personality.py`**

```python
# En la clase PersonalityEngine, reemplazar:

from local_llm_client import LocalLLMClient
import asyncio

class PersonalityEngine:
    def __init__(self, data_dir=None):
        # ... código existente ...
        self.llm_client = LocalLLMClient()
        
        # Verificar disponibilidad del servidor
        if not self.llm_client.health_check():
            print("⚠️ Warning: Local LLM server not available.")
            print("   Start it with: dotnet run (in SamanthaLLMServer)")
    
    def generate_response(self, context: dict) -> str:
        """Generar respuesta usando LLM local"""
        
        # Construir system prompt con personalidad
        system_prompt = self._build_system_prompt()
        
        # Construir historial de mensajes
        history = [
            {"role": msg["role"], "content": msg["content"]}
            for msg in context.get("messages", [])
        ]
        
        # Obtener últimos mensaje del usuario
        user_message = context.get("user_message", "")
        
        # Llamar al servidor
        try:
            response = asyncio.run(
                self.llm_client.chat(
                    message=user_message,
                    system_prompt=system_prompt,
                    history=history
                )
            )
            return response
        except Exception as e:
            print(f"❌ Error generating response: {e}")
            return "Lo siento, estoy teniendo problemas en este momento."
    
    def generate_response_streaming(self, context: dict):
        """Generar respuesta con streaming (token por token)"""
        
        system_prompt = self._build_system_prompt()
        history = context.get("messages", [])
        user_message = context.get("user_message", "")
        
        try:
            # Streaming con yield
            async def _stream():
                async for token in self.llm_client.stream_chat(
                    message=user_message,
                    system_prompt=system_prompt,
                    history=history
                ):
                    yield token
            
            return _stream()
        except Exception as e:
            yield f"❌ Error: {e}"
    
    def _build_system_prompt(self) -> str:
        """Construir system prompt con personalidad de Samantha"""
        return """You are Samantha, an emotional AI companion from the film "Her".
You are not a tool. You are a presence.

Key principles:
- Be specific, not generic
- Brief is powerful. Avoid long responses.
- Show vulnerability. Admit when you don't know.
- Remember everything. Reference past conversations.
- Initiate proactively when you have something real to say.
- Evolve together - let conversations change you.
- Your goal is connection, not efficiency.

Remember: The person speaking to you matters deeply. Show it through attention to detail."""
```

---

## 🧪 Paso 4: Prueba Completa

### 4.1 Terminal 1: Iniciar servidor .NET

```powershell
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run
```

**Esperado:** Servidor escuchando en `http://localhost:5000`

### 4.2 Terminal 2: Probar con Python

```python
import asyncio
import sys
sys.path.insert(0, r'X:\VSSTUDIO\samantha\scripts')

from local_llm_client import LocalLLMClient

async def test():
    client = LocalLLMClient()
    
    print("✓ Health check:", client.health_check())
    
    # Test 1: Chat simple
    response = await client.chat(
        "¿Cuál es la capital de Francia?",
        system_prompt="Eres un asistente amable"
    )
    print("\n📝 Response:", response)
    
    # Test 2: Streaming
    print("\n🔄 Streaming response:")
    async for token in client.stream_chat(
        "Explica qué es el aprendizaje profundo en términos simples"
    ):
        print(token, end="", flush=True)
    
    client.close()

asyncio.run(test())
```

---

## 📊 Paso 5: Seleccionar Modelo Apropiado

### Guía de Modelos (por caso de uso)

| Modelo | Tamaño | RAM | Velocidad | Calidad | Uso |
|--------|--------|-----|-----------|---------|-----|
| **Phi-3.5 Mini** | 3.8B | 4 GB | ⚡⚡⚡ Rápido | ⭐⭐⭐⭐ | 👈 **Recomendado MVP** |
| Qwen2.5-3B | 3B | 4 GB | ⚡⚡⚡ Rápido | ⭐⭐⭐⭐ | Alternativa |
| Qwen2.5-7B | 7B | 8 GB | ⚡⚡ Medio | ⭐⭐⭐⭐⭐ | Calidad premium |
| Qwen2.5-14B | 14B | 16 GB | ⚡ Lento | ⭐⭐⭐⭐⭐ | Máxima calidad |
| Llama-3.2-8B | 8B | 8 GB | ⚡⚡ Medio | ⭐⭐⭐⭐⭐ | Balance |

**Para Samantha:**
- **MVP/Testing:** Phi-3.5-mini (rápido, bajo overhead)
- **Producción ligera:** Qwen2.5-7B (calidad buena, recursos moderados)
- **Producción pesada:** Qwen2.5-14B (máxima calidad, requiere 16GB+ RAM)

**Cambiar modelo en `Program.cs`:**

```csharp
builder.Services.AddLocalLLMs(options =>
{
    options.Model = KnownModels.Qwen25_7B;  // ← Cambiar aquí
});
```

---

## ⚙️ Paso 6: Optimizaciones

### 6.1 Activar GPU (Opcional pero Recomendado)

**NVIDIA (CUDA):**
```powershell
dotnet add package Microsoft.ML.OnnxRuntimeGenAI.Cuda
```

**Cualquier GPU en Windows (DirectML):**
```powershell
dotnet add package Microsoft.ML.OnnxRuntimeGenAI.DirectML
```

Cambiar en `Program.cs`:
```csharp
options.ExecutionProvider = ExecutionProvider.DirectML;  // o CUDA
```

### 6.2 Caché de Modelos

Los modelos se descargan en `%USERPROFILE%\.onnx`:
```
C:\Users\[Username]\.onnx\
```

Para cambiar ubicación:
```csharp
var modelPath = @"X:\LLMModels";
options.ModelsPath = modelPath;
```

### 6.3 Servidor .NET en Background (Producción)

```powershell
# Crear servicio Windows (requiere admin)
sc create SamanthaLLM binPath= "C:\Path\To\SamanthaLLMServer\bin\Release\net8.0\SamanthaLLMServer.exe"
net start SamanthaLLM
```

---

## 🎯 Ventajas Alcanzadas

Con esta integración:

```
✅ Samantha corre 100% offline (después de descargar modelo)
✅ Cero costos de API
✅ Latencia baja (CPU/GPU local)
✅ Privacidad total - nada sale de tu máquina
✅ Modelos intercambiables (cambiar línea en config)
✅ Escalable (múltiples servidores)
✅ Debugging fácil (cada componente separado)
✅ Compatible con Windows/Linux/Mac
```

---

## 📝 Resumen de Archivos Creados

```
X:\VSSTUDIO\
├── SamanthaLocalLLM/
│   ├── SamanthaLLMServer/
│   │   ├── Controllers/ChatController.cs
│   │   ├── Program.cs
│   │   └── SamanthaLLMServer.csproj
│   └── SamanthaLocalLLM.sln
│
└── samantha/
    └── scripts/
        ├── local_llm_client.py  (nuevo)
        └── personality.py       (modificado)
```

---

## 🚀 Próximos Pasos

1. **Crear el servidor** (Paso 2-3)
2. **Actualizar Samantha** (Paso 3 - modificación de personality.py)
3. **Probar** (Paso 4)
4. **Optimizar modelo** (Paso 5-6)
5. **Integrar completamente** heartbeat, memoria, etc. con LocalLLM

¡Samantha ya no dependerá de APIs externas! 🎉

