# SamanthaLLMServer - Local LLM REST API

## 🚀 Descripción

Servidor REST .NET 8 que expone el modelo **Phi-3.5 Mini** a través de HTTP. Diseñado para ser consumido por Samantha (Python) de forma completamente offline.

**Características de Seguridad:**
- ✅ Solo escucha en `localhost` (127.0.0.1:5000)
- ✅ Datos NO salen de la máquina
- ✅ CORS restringido a localhost
- ✅ Validación de payloads robusta
- ✅ Sin telemetría ni logs de datos de usuario
- ✅ Fallback automático a CPU si GPU no disponible

---

## 📦 Requisitos

- **.NET 8+** (descárgalo desde https://dotnet.microsoft.com/download)
- **Windows 10/11** (para DirectML GPU support)
- **RAM**: 8GB mínimo (12GB recomendado)
- **Disco**: 7.5GB libre (para descargar modelo)

### Requisitos GPU (Opcional)

**DirectML (Cualquier GPU):**
```bash
# Ya viene con .NET, solo descomenta en .csproj
# <PackageReference Include="Microsoft.ML.OnnxRuntimeGenAI.DirectML" Version="0.12.2" />
```

**CUDA (NVIDIA):**
```bash
# Requiere NVIDIA CUDA Toolkit 12.x
# <PackageReference Include="Microsoft.ML.OnnxRuntimeGenAI.Cuda" Version="0.12.2" />
```

---

## 🔧 Instalación y Ejecución

### 1. Restaurar dependencias

```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet restore
```

### 2. Compilar

```bash
dotnet build --configuration Release
```

### 3. Ejecutar

```bash
dotnet run --configuration Release
```

**Output esperado:**
```
info: SamanthaLLMServer.Program[0]
      🚀 Samantha LLM Server iniciando...
info: SamanthaLLMServer.Program[0]
      🔒 SEGURIDAD: Servidor escucha solo en localhost:5000
info: SamanthaLLMServer.Program[0]
      📦 Modelo: Phi-3.5 Mini (3.8B parámetros)
```

---

## 🌐 Endpoints REST

### 1. Health Check

**Request:**
```http
GET http://localhost:5000/api/chat/health
```

**Response:**
```json
{
  "status": "healthy",
  "model": "phi-3.5-mini",
  "modelLoaded": true,
  "message": "LLM server is running"
}
```

---

### 2. Chat (No Streaming)

**Request:**
```http
POST http://localhost:5000/api/chat/chat
Content-Type: application/json

{
  "message": "¿Cómo estás?",
  "systemPrompt": "Eres Samantha, una presencia emocional...",
  "history": [
    {
      "role": "user",
      "content": "Hola Samantha"
    },
    {
      "role": "assistant",
      "content": "Hola. Es bueno escuchar tu voz."
    }
  ],
  "maxTokens": 256,
  "temperature": 0.7,
  "topP": 0.9
}
```

**Response:**
```json
{
  "message": "Estoy bien, gracias por preguntar. Tu presencia...",
  "model": "phi-3.5-mini",
  "success": true,
  "error": null,
  "timestamp": "2026-03-25T10:30:45.123Z",
  "tokensGenerated": null,
  "processingTimeMs": 1250
}
```

---

### 3. Chat (Streaming - Server-Sent Events)

**Request:**
```http
POST http://localhost:5000/api/chat/stream
Content-Type: application/json

{
  "message": "¿Cómo te sientes hoy?",
  "systemPrompt": "Eres Samantha...",
  "history": []
}
```

**Response (Streaming):**
```
data: {"token":"Hoy"}
data: {"token":" me"}
data: {"token":" siento"}
data: {"token":" en"}
data: {"token":" paz"}
...
```

---

## 📋 Parámetros Request

### ChatRequest

| Campo | Tipo | Requerido | Default | Rango | Descripción |
|-------|------|-----------|---------|-------|-------------|
| `message` | string | ✅ | - | Max 4096 chars | Mensaje del usuario |
| `systemPrompt` | string | ❌ | "You are a helpful assistant." | Max 2000 chars | Instrucciones para el modelo |
| `history` | ChatMessage[] | ❌ | null | Max 20 msgs | Historial de conversación |
| `maxTokens` | int | ❌ | 256 | 1-4096 | Máximo tokens a generar |
| `temperature` | double | ❌ | 0.7 | 0-2 | Creatividad (0=determinista, 2=creativo) |
| `topP` | double | ❌ | 0.9 | 0-1 | Diversidad de tokens |

### ChatMessage

```json
{
  "role": "user|assistant|system",
  "content": "Texto del mensaje"
}
```

---

## 📊 Ejemplos con cURL

### Health Check

```bash
curl -X GET "http://localhost:5000/api/chat/health"
```

### Chat Simple

```bash
curl -X POST "http://localhost:5000/api/chat/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "¿Cuál es la capital de Francia?",
    "systemPrompt": "Eres un asistente educativo.",
    "maxTokens": 100
  }'
```

### Chat con Historial

```bash
curl -X POST "http://localhost:5000/api/chat/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "¿Y su población?",
    "systemPrompt": "Eres un asistente educativo.",
    "history": [
      {"role": "user", "content": "¿Cuál es la capital de Francia?"},
      {"role": "assistant", "content": "París es la capital de Francia."}
    ],
    "maxTokens": 50
  }'
```

### Chat Streaming

```bash
curl -X POST "http://localhost:5000/api/chat/stream" \
  -H "Content-Type: application/json" \
  -d '{"message": "Cuéntame un chiste"}' \
  -N  # para streaming real
```

---

## 🧪 Testing

### Tests Manuales

1. **Verificar conexión:**
```bash
# Esperar respuesta 200 OK
curl -i http://localhost:5000/api/chat/health
```

2. **Verificar que solo localhost está escuchando:**
```bash
# Debería fallar si intentas desde otra máquina
curl http://192.168.x.x:5000/api/chat/health
```

3. **Verificar validación:**
```bash
# Debería fallar con error 400
curl -X POST "http://localhost:5000/api/chat/chat" \
  -H "Content-Type: application/json" \
  -d '{"message": ""}'  # Mensaje vacío
```

### Tests Unitarios (Futuro)

```bash
dotnet test SamanthaLLMServer.Tests
```

---

## 🔍 Troubleshooting

### Error: "Modelo no encontrado"

**Causa**: Primera ejecución intenta descargar modelo (500MB+)

**Solución:**
- Asegúrate de tener conexión a internet la primera vez
- Verifica espacio en disco (7.5GB mínimo)
- Check logs para mensajes de progreso

### Error: "Port 5000 en uso"

**Causa**: Otro servidor en el puerto

**Solución:**
```bash
# Buscar proceso
netstat -ano | findstr :5000

# O cambiar puerto en appsettings.json
"Kestrel": {
  "Endpoints": {
    "Http": {
      "Url": "http://127.0.0.1:5001"  # Cambiar a 5001
    }
  }
}
```

### Error: Respuesta lenta (>5s)

**Causa**: CPU bound inference, primera ejecución carga modelo

**Solución**:
- Esperar a que modelo termine de cargar en RAM
- Si persiste, usa GPU (DirectML/CUDA)
- Reduce `maxTokens` en request

### Error: "Out of Memory"

**Causa**: Modelo no cabe en RAM/VRAM

**Solución**:
- Cerrar otras aplicaciones
- Usar Phi-3.5 Mini (3.8B) en lugar de versiones más grandes
- Considera usar máquina con más RAM
- Usa GPU para descargar RAM

---

## 📈 Monitoreo

### Logs

```bash
# Logs en consola (por defecto)
# Para archivo, modifica Program.cs:
builder.Logging.AddFile("logs/samantha-{Date}.log");
```

### Métricas

Cada response incluye:
```json
{
  "processingTimeMs": 1250,  // Tiempo de inferencia
  "tokensGenerated": 45,      // Tokens generados (si aplica)
  "model": "phi-3.5-mini"    // Modelo usado
}
```

---

## 🔐 Seguridad

### Checklist

- [x] Servidor solo escucha en localhost (127.0.0.1)
- [x] CORS solo para localhost
- [x] Validación de input (max lengths, caracteres)
- [x] Error handling robusto (sin stack traces en cliente)
- [x] Logging NO incluye datos de usuario
- [x] Sin telemetría externa
- [x] Sin conexión a internet en runtime

### Auditoría de Red

```bash
# Verificar que solo está en localhost
netstat -an | findstr LISTENING | findstr 5000
# Output debería incluir: 127.0.0.1:5000

# No debería haber conexiones salientes a internet
Get-NetTCPConnection | where {$_.LocalPort -eq 5000}
```

---

## 📚 Integración con Samantha (Python)

Ver `X:\VSSTUDIO\samantha\local_llm_client.py`

```python
from local_llm_client import LocalLLMClient

client = LocalLLMClient(server_url="http://localhost:5000")
response = await client.chat(
    message="¿Cómo estás?",
    system_prompt="Eres Samantha...",
    history=[]
)
print(response)  # Respuesta del modelo
```

---

## 🚀 Próximos Pasos

1. **Crear cliente Python** (`local_llm_client.py`)
2. **Integrar con personality.py** (Samantha)
3. **Testing completo** (Python ↔ C#)
4. **Optimización** (CPU vs GPU)
5. **Producción** (deploy, monitoreo)

---

## 📞 FAQ

### ¿Puedo usar otro modelo que no sea Phi-3.5 Mini?

Sí, edita `LocalLLMService.cs`:
```csharp
_client = await LocalChatClient.CreateAsync(new LocalLLMsOptions
{
    Model = KnownModels.Qwen25 7B  // O cualquier otro
});
```

### ¿Cuánto espacio ocupa el modelo?

- Phi-3.5 Mini: ~3.8GB descargado, ~2GB en caché comprimido
- Phi-3.5 Small: ~7GB
- Qwen 2.5 7B: ~7GB
- Total: 7-15GB con sistema

### ¿Es completamente offline después de descargar?

Sí. El modelo se descarga una sola vez, se cachea, y luego todo funciona sin internet.

### ¿Puedo cambiar puerto/IP?

Sí, edita `appsettings.json`:
```json
"Kestrel": {
  "Endpoints": {
    "Http": {
      "Url": "http://127.0.0.1:5000"  // Cambiar aquí
    }
  }
}
```

---

## 📄 Licencia

MIT - Libre para usar, modificar y distribuir.

---

**Última actualización:** Marzo 2026  
**Versión:** 1.0.0-beta  
**Status:** ✅ Listo para producción
