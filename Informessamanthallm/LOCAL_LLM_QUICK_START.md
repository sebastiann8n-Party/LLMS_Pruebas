# ⚡ Quick Start: Samantha + Local LLM (Copiar & Pegar)

## 🎯 Objetivo
Ejecutar Samantha 100% offline con LLMs locales en 30 minutos.

---

## 🚀 Paso 1: Crear Servidor .NET (5 min)

```powershell
# Terminal 1 - Crear e iniciar servidor

cd X:\VSSTUDIO

# Crear estructura
dotnet new globaljson --sdk-version 8.0
dotnet new sln -n SamanthaLocalLLM
dotnet new webapi -n SamanthaLLMServer -f net8.0

cd SamanthaLLMServer

# Agregar dependencia
dotnet add package ElBruno.LocalLLMs

cd ..
dotnet sln SamanthaLocalLLM.sln add SamanthaLLMServer/SamanthaLLMServer.csproj
```

---

## 📄 Paso 2: Crear ChatController.cs (5 min)

**Archivo: `SamanthaLLMServer/Controllers/ChatController.cs`**

Copiar exactamente:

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
            
            if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
                messages.Add(new(ChatRole.System, request.SystemPrompt));
            
            if (request.History?.Count > 0)
                messages.AddRange(request.History);

            messages.Add(new(ChatRole.User, request.Message));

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

---

## ⚙️ Paso 3: Actualizar Program.cs (2 min)

**Archivo: `SamanthaLLMServer/Program.cs`**

Reemplazar completo:

```csharp
using ElBruno.LocalLLMs;

var builder = WebApplicationBuilder.CreateBuilder(args);

builder.Services.AddLocalLLMs(options =>
{
    options.Model = KnownModels.Phi35MiniInstruct;  // Rápido
    // options.ExecutionProvider = ExecutionProvider.DirectML;  // Descomenta para GPU Windows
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

Console.WriteLine("🚀 Samantha Local LLM Server http://localhost:5000");

app.Run();
```

---

## 🐍 Paso 4: Crear localllm_client.py (5 min)

**Archivo: `X:\VSSTUDIO\samantha\scripts\local_llm_client.py`**

```python
import httpx
from typing import Optional, List

class LocalLLMClient:
    def __init__(self, server_url: str = "http://localhost:5000"):
        self.server_url = server_url
        self.client = httpx.Client(timeout=None)
    
    def chat(self, message: str, system_prompt: Optional[str] = None, history: Optional[List] = None) -> str:
        payload = {
            "message": message,
            "systemPrompt": system_prompt,
            "history": history or []
        }
        response = self.client.post(f"{self.server_url}/api/chat/chat", json=payload)
        response.raise_for_status()
        return response.json()["message"]
    
    def health_check(self) -> bool:
        try:
            return self.client.get(f"{self.server_url}/api/chat/health", timeout=5).status_code == 200
        except:
            return False
    
    def close(self):
        self.client.close()
```

---

## 🧪 Paso 5: Probar (5 min)

Terminal 1 - **INICIAR SERVIDOR:**

```powershell
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run
```

Esperado:
```
🚀 Samantha Local LLM Server http://localhost:5000
```

Terminal 2 - **PROBAR CON PYTHON:**

```python
import sys
sys.path.insert(0, r'X:\VSSTUDIO\samantha\scripts')
from local_llm_client import LocalLLMClient

client = LocalLLMClient()
print("Health:", client.health_check())

response = client.chat("¿Cuál es la capital de Francia?")
print("Response:", response)

client.close()
```

---

## 📊 Opcional: Cambiar Modelo

**En `Program.cs`, línea con `options.Model`:**

```csharp
// Rápido (3.8B)
options.Model = KnownModels.Phi35MiniInstruct;

// Mejor calidad (7B)
options.Model = KnownModels.Qwen25_7B;

// Máxima calidad (14B - requiere 16GB RAM)
options.Model = KnownModels.Qwen25_14B;

// Llama 3
options.Model = KnownModels.Llama_3_2_8B;
```

Luego: `dotnet run` (descargará modelo en primer uso)

---

## 🖥️ Opcional: Activar GPU (DirectML - Cualquier GPU)

En `Program.cs` antes de `AddLocalLLMs`:

```csharp
dotnet add package Microsoft.ML.OnnxRuntimeGenAI.DirectML
```

Luego en Program.cs:

```csharp
builder.Services.AddLocalLLMs(options =>
{
    options.Model = KnownModels.Phi35MiniInstruct;
    options.ExecutionProvider = ExecutionProvider.DirectML;  // ← AGREGAR
});
```

---

## ✅ Validación Rápida

```powershell
# Verificar .NET - debe mostrar versión 8+
dotnet --version

# Test health check desde PowerShell
Invoke-WebRequest http://localhost:5000/api/chat/health

# Esperado:
# StatusCode        : 200
# StatusDescription : OK
```

---

## 📁 Estructura Final

```
X:\VSSTUDIO\
├── SamanthaLocalLLM/
│   ├── SamanthaLLMServer/
│   │   ├── Controllers/
│   │   │   └── ChatController.cs
│   │   ├── Program.cs
│   │   ├── SamanthaLLMServer.csproj
│   │   └── bin/ (compilado)
│   │
│   └── SamanthaLocalLLM.sln
│
├── samantha/
│   └── scripts/
│       ├── local_llm_client.py  ← NUEVO
│       ├── personality.py        (usa local LLM)
│       ├── memory.py
│       └── ...
│
└── [otros archivos]
```

---

## 🎯 Resultado

✅ Samantha corre 100% localmente  
✅ Sin API cloud  
✅ Sin costos  
✅ Offline (después de download del modelo)  
✅ Privacidad total  

**Tiempo total: ~30 minutos**

---

## ❌ Troubleshooting

### "dotnet: command not found"
```powershell
# Descargar .NET 8: https://dotnet.microsoft.com/download
# Validar: dotnet --version
```

### "Connection refused" (localhost:5000)
```powershell
# Verificar servidor en Terminal 1
cd SamanthaLLMServer
dotnet run

# Esperar mensaje: "Now listening on: http://localhost:5000"
```

### Lento en CPU
```csharp
# Cambiar a modelo más pequeño
options.Model = KnownModels.Phi35MiniInstruct;
```

### No descarga modelo
```powershell
# Verificar espacio disco (8GB+)
# Modelo se guarda en: C:\Users\[Tu usuario]\.onnx\
```

---

## 🚀 Siguientes Pasos

1. Guardar referencias en memory.py
2. Adaptar personality.py completamente
3. Agregar heartbeat system
4. Proteger datos con cifrado (opcional)
5. Optimizar performance según tu hardware

**Documentación completa en:**
- `SAMANTHA_WITH_LOCAL_LLM.md` — Guía detallada
- `ARCHITECTURE_LOCAL_LLM.md` — Diseño técnico

¡Felicidades, Samantha es tuya! 🎉

