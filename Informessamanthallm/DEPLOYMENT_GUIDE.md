# 🎯 GUÍA DE DEPLOYMENT Y CONFIGURACIÓN FINAL

## Status: ✅ SISTEMA LISTO PARA PRODUCCIÓN

---

## 1️⃣ Requisitos Previos Finales

### .NET 8+
```bash
dotnet --version
# Debe ser 8.0 o superior
```

### Python 3.11+
```bash
python --version
# Debe ser 3.11 o superior
```

### Espacio en Disco
```bash
# Mínimo requerido:
- Phi-3.5 Mini: 7-8 GB
- Sistema: 2 GB
- Datos: 1 GB
- Total: 10+ GB libres

# Verificar espacio (Windows)
dir C:\ | findstr "Free"
```

---

## 2️⃣ Instalación Paso a Paso

### Paso 1: Clonar/Descargar Repositorios

```bash
# Ya están en:
X:\VSSTUDIO\SamanthaLLMServer      # Servidor .NET
X:\VSSTUDIO\samantha               # Cliente Python
X:\VSSTUDIO\ElBruno.LocalLLMs      # Librería base (referencia)
```

### Paso 2: Restaurar dependencias .NET

```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet restore --no-cache
```

### Paso 3: Compilar servidor

```bash
dotnet build --configuration Release
# Output: X:\VSSTUDIO\SamanthaLLMServer\bin\Release\net8.0\
```

### Paso 4: Restaurar dependencias Python

```bash
cd X:\VSSTUDIO\samantha
python -m venv venv              # (Opcional) crear virtual env
venv\Scripts\activate             # (Opcional) activar
pip install -r requirements-local-llm.txt --upgrade
```

### Paso 5: Verificar instalación

```bash
# Test .NET
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet --info

# Test Python
python -c "import aiohttp; print('✅ OK')"
```

---

## 3️⃣ Configuración por Hardware

### Opción A: CPU Only (Default)

**Archivo**: `SamanthaLLMServer/appsettings.json`
```json
{
  "SamanthaLLM": {
    "Model": "phi-3.5-mini",
    "ExecutionProvider": "CPU"
  }
}
```

**Performance**:
- First token: ~1000-2000ms
- Sustained: 5-10 tokens/sec
- Memoria: 8-16GB RAM
- Ideal para: Desarrollo, testing

**Comando**:
```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run --configuration Release
```

### Opción B: GPU DirectML (Recomendado para cualquier GPU)

**Instalación** (solo una vez):
```bash
# 1. Editar SamanthaLLMServer.csproj
# Descomenta esta línea:
# <PackageReference Include="Microsoft.ML.OnnxRuntimeGenAI.DirectML" Version="0.12.2" />

# 2. Restaurar
dotnet restore --no-cache

# 3. Rebuild
dotnet clean
dotnet build --configuration Release
```

**Archivo**: `SamanthaLLMServer/appsettings.json`
```json
{
  "SamanthaLLM": {
    "Model": "phi-3.5-mini",
    "ExecutionProvider": "DirectML"
  }
}
```

**Performance**:
- First token: 200-500ms
- Sustained: 20-50 tokens/sec
- VRAM: 4-8GB
- Ideal para: AMD/Intel GPU en Windows

**Requisitos**:
- Windows 10/11
- Cualquier GPU moderna
- DirectX 12

**Comando**:
```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run --configuration Release
```

### Opción C: GPU CUDA (NVIDIA)

**Instalación**:
```bash
# 1. Instalar NVIDIA CUDA Toolkit 12.x
# https://developer.nvidia.com/cuda-downloads

# 2. Editar SamanthaLLMServer.csproj
# Descomenta:
# <PackageReference Include="Microsoft.ML.OnnxRuntimeGenAI.Cuda" Version="0.12.2" />

# 3. Restaurar y rebuild
dotnet restore --no-cache
dotnet clean
dotnet build --configuration Release
```

**Archivo**: `SamanthaLLMServer/appsettings.json`
```json
{
  "SamanthaLLM": {
    "Model": "phi-3.5-mini",
    "ExecutionProvider": "CUDA"
  }
}
```

**Performance**:
- First token: 100-300ms
- Sustained: 30-100 tokens/sec
- VRAM: 4-8GB
- Ideal para: NVIDIA RTX 3060+

**Requisitos**:
- NVIDIA GPU (Compute Capability 3.5+)
- CUDA Toolkit 12.x
- cuDNN 8.x

**Comando**:
```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run --configuration Release
```

---

## 4️⃣ Configuración Avanzada

### Tamaño de Modelo Alternativo

Si Phi-3.5 Mini es muy lento, intentar versión más pequeña:

```csharp
// En LocalLLMService.cs
_client = await LocalChatClient.CreateAsync(new LocalLLMsOptions
{
    Model = KnownModels.Phi35MiniInstruct  // Actual (3.8B)
    // O cambiar a:
    // Model = KnownModels.Phi2             // Más pequeño (2.7B)
    // Model = KnownModels.Llama3Point2     // Alternativa (1B)
});
```

### Límites de Token Personalizados

```json
// appsettings.json
{
  "SamanthaLLM": {
    "MaxMessageLength": 8192,        // Aumentar si necesario
    "DefaultMaxTokens": 512,         // Respuestas más largas
    "DefaultTemperature": 0.8        // Más creativo
  }
}
```

### Timeouts Personalizados

```python
# local_llm_client.py
client = LocalLLMClient(
    server_url="http://localhost:5000",
    timeout=120,              # 2 minutos para GPU lenta
    max_retries=5,           # Más reintentos
    retry_backoff=3.0        # Espera más entre reintentos
)
```

---

## 5️⃣ Arranque del Sistema

### Secuencia Recomendada

**Terminal 1: Servidor .NET**
```bash
cd X:\VSSTUDIO\SamanthaLLMServer
dotnet run --configuration Release

# Expected output:
# 🚀 Samantha LLM Server iniciando...
# 🔒 SEGURIDAD: Servidor escucha solo en localhost:5000
# 📦 Modelo: Phi-3.5 Mini (3.8B parámetros)
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: http://127.0.0.1:5000
```

**Terminal 2: Tests de Conectividad**
```bash
cd X:\VSSTUDIO\samantha

# Test 1: Health check
python -c "
from local_llm_client import LocalLLMClientSync
c = LocalLLMClientSync()
c.health_check()
print('✅ Conectado')
"

# Test 2: Chat simple
python -c "
import asyncio
from local_llm_client import LocalLLMClient

async def test():
    async with LocalLLMClient() as client:
        response = await client.chat('¿Hola?', max_tokens=10)
        print(f'Respuesta: {response.message}')

asyncio.run(test())
"

# Test 3: Security audit
python security_audit.py
```

---

## 6️⃣ Monitoreo en Producción

### Logs del Servidor

```bash
# En terminal del servidor, buscar:
# - Processing errors
# - Timeout warnings
# - Memory warnings

# Para archivo de logs, modificar Program.cs:
builder.Logging.AddFile("logs/samantha-{Date}.log");
```

### Métricas de Performance

```bash
# Cada respuesta incluye en JSON:
{
  "processingTimeMs": 1250,    # Latencia
  "tokensGenerated": 45,       # Tokens
  "model": "phi-3.5-mini"     # Modelo
}
```

### Monitoreo de Recursos

```bash
# Windows Task Manager
# - RAM: Debe ser estable ~6-10GB
# - VRAM: Estable ~4-6GB (si GPU)
# - CPU: Picos durante inferencia, luego baja

# Comando para monitorear
Get-Process DotNet | Select-Object ProcessName, WorkingSet
```

---

## 7️⃣ Troubleshooting Avanzado

### Problema: Respuestas lentas

**Causa**: Probablemente GPU no está en uso
**Solución**:
```bash
# Verificar en logs
# Buscar: "Using CPU execution provider"

# Si solo CPU, instalar DirectML:
dotnet clean
dotnet restore --no-cache
dotnet build --configuration Release
```

### Problema: Out of Memory

**Causa**: Insuficiente RAM/VRAM
**Soluciones**:
1. Cerrar otras aplicaciones
2. Usar modelo más pequeño (Phi2 en lugar de Phi-3.5)
3. Reducir `maxTokens` en requests
4. Instalar más RAM o usar GPU

### Problema: Timeout después de 60s

**Causa**: LLM es muy lento
**Soluciones**:
```python
# Aumentar timeout
client = LocalLLMClient(timeout=300)  # 5 minutos

# O reducir complejidad
response = await client.chat(
    message=message,
    max_tokens=128,        # Respuestas más cortas
    temperature=0.5        # Menos variación
)
```

### Problema: "ModuleNotFoundError: No module named 'aiohttp'"

**Solución**:
```bash
pip install aiohttp==3.9.1
pip install -r requirements-local-llm.txt
```

---

## 8️⃣ Deployment en Producción

### Crear Servicio Windows (Opcional)

```powershell
# Script para crear servicio .NET
$serviceName = "SamanthaLLMServer"
$exePath = "X:\VSSTUDIO\SamanthaLLMServer\bin\Release\net8.0\SamanthaLLMServer.exe"

# Ejecutar como admin
New-Service -Name $serviceName -BinaryPathName $exePath -StartupType Automatic
Start-Service -Name $serviceName

# Verificar estado
Get-Service $serviceName
```

### Backup de Datos

```bash
# Respaldar memoria (importante)
$srcDir = "X:\VSSTUDIO\samantha\data"
$backupDir = "X:\BACKUP\samantha-$(Get-Date -Format yyMMdd)"
Copy-Item -Path $srcDir -Destination $backupDir -Recurse
```

### Updates del Modelo

```bash
# Limpiar caché de modelo (para actualizar)
Remove-Item -Path $env:USERPROFILE\.onnx\* -Recurse

# Próxima ejecución descargará modelo nuevo
```

---

## 9️⃣ Checklist de Seguridad Producción

- [ ] Servidor solo escucha en localhost
- [ ] CORS restringido a localhost
- [ ] Logs no contienen datos de usuario
- [ ] Backups encriptados (opcional)
- [ ] Firewall permite solo localhost:5000
- [ ] No hay conexiones a internet (verificar netstat)
- [ ] Modelo descargado una sola vez
- [ ] Datos almacenados en disco local
- [ ] Certificados SSL/TLS (si se expone en red interna)
- [ ] Tests de seguridad pasados

---

## 🔟 FAQ Deployment

### ¿Puedo usar desde otra máquina?

**No recomendado** por seguridad. Si es necesario:
```csharp
// En appsettings.json, cambiar:
"Kestrel": {
  "Endpoints": {
    "Http": {
      "Url": "http://0.0.0.0:5000"  // ⚠️ INSEGURO
    }
  }
}

// Mejor: Usar VPN + firewall
```

### ¿Puedo usar HTTPS?

Sí, para comunicación cifrada:
```csharp
// appsettings.json
"Kestrel": {
  "Endpoints": {
    "Https": {
      "Url": "https://127.0.0.1:5001",
      "Certificate": {
        "Path": "/path/to/cert.pfx",
        "Password": "..."
      }
    }
  }
}
```

### ¿Cuál es el tiempo de respuesta esperado?

- Primera ejecución: 5-10 minutos (descarga modelo)
- Health check: <500ms
- First token: 100-2000ms (depende de CPU/GPU)
- Respuesta completa: 500ms - 5s (depende de tokens)

### ¿Necesito internet después de descarga?

**No.** Solo para la descarga del modelo (primera vez).

---

## 📞 Support

- 📖 README: `SamanthaLLMServer/README.md`
- 🔒 Security: `samantha/security_audit.py`
- 🐛 Logs: Console o archivo (configurable)
- 💬 Tests: `samantha/local_llm_client.py` (línea final)

---

**Versión**: 1.0.0  
**Última actualización**: Marzo 2026  
**Status**: ✅ Ready for Production
