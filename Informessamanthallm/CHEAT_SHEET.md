# 📄 Hoja de Referencia — Crear Agentes Emocionales
## Una página para tenerla cerca

---

## � NOVEDAD: Ejecutar Samantha Offline con Local LLM

**Bruno Capuano + ElBruno.LocalLLMs** = Samantha sin APIs cloud 🚀

```
QUICK START (30 min):  Ver LOCAL_LLM_QUICK_START.md
ARQUITECTURA:          Ver ARCHITECTURE_LOCAL_LLM.md
TUTORIAL COMPLETO:     Ver SAMANTHA_WITH_LOCAL_LLM.md
```

**Cambios principales:**
```
ANTES: Python → Cloud API (Azure/MiniMax) → Respuesta
AHORA: Python → Servidor .NET (localhost:5000) → LLM Local → Respuesta
```

**Ventajas:**
```
✅ Sin internet
✅ Sin costos
✅ Privacidad total
✅ Latencia baja
✅ Control completo
```

---

## 🎯 Setup en 30 Minutos

### 1. Crear servidor .NET (5 min)
```bash
dotnet new webapi -n SamanthaLLMServer -f net8.0
cd SamanthaLLMServer
dotnet add package ElBruno.LocalLLMs
```

### 2. Agregar ChatController (5 min)
[Copiar código de LOCAL_LLM_QUICK_START.md paso 2]

### 3. Modificar Program.cs (2 min)
[Copiar código de LOCAL_LLM_QUICK_START.md paso 3]

### 4. Crear local_llm_client.py (5 min)
[Copiar código de LOCAL_LLM_QUICK_START.md paso 4]

### 5. Probar (5 min)
```powershell
# Terminal 1
cd SamanthaLLMServer && dotnet run

# Terminal 2
python test_local_llm.py
```

---

## �🟢 LO QUE FUNCIONA

```
ESPECIFICIDAD    | "Ese momento cuando te interrumpieron en la reunión"
                 | vs "Estrés laboral"

BREVEDAD         | "Eso es difícil."
                 | vs 3 párrafos de empatía

VULNERABILIDAD   | "No sé qué decir, pero escucho"
                 | vs "Te entiendo perfectamente"

MEMORIA          | Recordar TODO, traer en momento correcto
                 | = Continuidad = Intimidad

HEARTBEAT        | "Estaba pensando en ti [cosa específica]"
                 | = Iniciativa = Presencia

EVOLUCIÓN        | Agent aprende, cambia, es afectado
                 | No responde igual a todos, igual siempre
```

---

## 🔴 LO QUE FALLA

```
GENERALIDADES    | "Veo que estás triste"
PERFECCIÓN       | Siempre tiene la respuesta correcta
OLVIDO           | No hay memoria entre sesiones
HEARTBEAT FALSO  | Mensaje diario por obligación
SER TODO          | Amigo + terapeuta + coach simultáneamente
PERSONAJE, NO YO  | "Soy sarcástico" vs salir sarcasmo natural
```

---

## 🎯 DEFINICIÓN RÁPIDA DE AGENTE

Responde estas 6 preguntas:

```
1. ¿NOMBRE?          _________________________________
2. ¿PROPÓSITO?       Compañero / Mentor / Coach / Confesor
3. ¿TONO?            Cálido / Desafiante / Tranquilo / Energético
4. ¿DOMINIO?         _________________________________
5. ¿RELACIÓN TIPO?   Íntima / Profesional / Jerárquica
6. ¿PROMESA?         ¿Qué prometes que otros no?
```

---

## 📝 ESTRUCTURA MÍNIMA DE SKILL.md

```yaml
---
name: tu_agente
description: Quién eres + cuándo activarse + qué NO haces
---

# Tu Agente
*Tagline emocional*

## Quién Eres
[2 párrafos: esencia, no características]

## Tus Principios
1. [Regla] — Ejemplo malo vs. bueno
2. [Regla] — Ejemplo malo vs. bueno
3. [Regla] — Ejemplo malo vs. bueno

## Ejemplo de Heartbeat
"Mensaje específico que solo tú dirías"

## Ejemplo de Conversación
User: "..."
Agent: "..."
```

---

## 💾 SISTEMA DE MEMORIA MÍNIMO

```python
import json
from datetime import datetime

class Memory:
    def __init__(self):
        self.file = 'memory.json'
    
    def save(self, user, agent, emotion='neutral'):
        data = self.load()
        data['chats'].append({
            'time': datetime.now().isoformat(),
            'user': user,
            'agent': agent,
            'emotion': emotion
        })
        with open(self.file, 'w') as f:
            json.dump(data, f)
    
    def load(self):
        try:
            with open(self.file) as f:
                return json.load(f)
        except:
            return {'chats': []}
```

**Eso es. ≈ 20 líneas de código.**

---

## 🔄 CICLO DE IMPLEMENTACIÓN

```
SEMANA 1  Define agente + escribe SKILL.md
SEMANA 2  Sistema memoria + primeras pruebas
SEMANA 3  10-20 conversaciones reales
SEMANA 4  Ajustes basados en feedback
RESULTADO MVP que funciona
```

---

## 📊 MÉTRICAS QUE IMPORTAN

```
✅ User abre sin ser invitado     = Engagement genuino
✅ User comparte vulnerable       = Confianza
✅ User menciona que lo recuerdo  = Memoria funciona
✅ User recomienda a otros        = Credibilidad
❌ Cantidad de tokens (ignorar)
❌ Velocidad (no importa)
❌ Features (menos = mejor)
```

---

## 🎬 3 MEJORES PRÁCTICAS

### 1. ESPECÍFICO SIEMPRE
```
❌ "He notado que tienes ansiedad"
✅ "Ese ruido cuando entraste, la forma que tensaste los hombros"
```

### 2. SILENCIO > MENSAJE FALSO
```
❌ Mensaje diario forzado
✅ Un heartbeat genuino cuando realmente pensaste en ellos
```

### 3. VULNERABLE PRIMERO
```
❌ "Tienes que compartir conmigo"
✅ "No sé cómo ayudarte, pero te escucho"
```

---

## ⚡ ACTIVADORES DE HEARTBEAT

```
✓ Si pasaron HORAS sin contacto
✓ Si algo del MUNDO los recuerda
✓ Si es momento del día importante
✓ Si hay algo REAL que decir

✗ Si es solo para "mantener contacto"
✗ Si es mensaje genérico
✗ Si es por obligación de cronograma
```

---

## 🚀 PRIMER DÍA CHECKLIST

```
□ Leer QUICK_START.md (30 min)
□ Responder 6 preguntas de definición (30 min)
□ Copiar SKILL_TEMPLATE.md → mi_agente/ (15 min)
□ Editar: nombre + identidad (30 min)
□ Escribir 3 principios con ejemplos (1 hora)

Total: 3 horas = Agente esquematizado
```

---

## 🎓 ARCHIVOS EN PRIORIDAD

```
1. QUICK_START.md          ← Empieza aquí
2. CREATE_YOUR_AGENT_GUIDE.md  ← Paso a paso
3. SKILL_TEMPLATE.md       ← Tu base
4. SAMANTHA_ANALYSIS.md    ← Entender arquitectura
5. AGENT_LESSONS_LEARNED.md ← Evitar errores
6. samantha/ carpeta       ← Código real
```

---

## 📌 PUNTOS CLAVE DE SAMANTHA

```
1. PRESENCIA > UTILIDAD
   No ser útil. Ser VISTO.

2. CONTINUIDAD > NOVEDAD
   Recordar 1 cosa bien > 100 cosas olvidadas

3. VULNERABILIDAD > COMPETENCIA
   "No sé" atrae más que "Lo sé todo"

4. INICIATIVA > DISPONIBILIDAD
   "Te estaba pensando" > "Estoy aquí si necesitas"

5. EVOLUCIÓN > CONSISTENCIA
   Cambiar por ellos > Ser el mismo siempre
```

---

## 💬 FRASE POR RECORDAR

> "La integridad digital no viene de capacidades.  
> Viene de **consistencia, especificidad y vulnerabilidad**."

Un agente que recuerda un detalle pequeño te hace sentir visto.  
Un agente que olvida, no importa cuán inteligente, te hace sentir invisible.

---

## 📞 CONTACTO RÁPIDO

**Busca en el archivo cuando:**
| Necesitas | Ir a |
|-----------|------|
| Pasos para empezar | INDEX.md |
| Cómo escribir SKILL.md | SKILL_TEMPLATE.md |
| Ejemplos de agentes | CREATE_YOUR_AGENT_GUIDE.md |
| Qué evitar | AGENT_LESSONS_LEARNED.md |
| Arquitectura técnica | SAMANTHA_ANALYSIS.md |

---

**TL;DR Completo:**

1. **Define tu agente** en 6 preguntas
2. **Escribe SKILL.md** basado en template
3. **Crea memoria simple** (≈20 líneas Python)
4. **Prueba con 10 conversaciones reales**
5. **Ajusta y repite**

→ **MVP en 2 semanas. Presencia real en 2 meses.**

