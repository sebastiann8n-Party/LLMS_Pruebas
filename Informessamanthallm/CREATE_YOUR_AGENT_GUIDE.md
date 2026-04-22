# Guía: Crear Tu Propio Agente Emocional

## 🎯 Objetivo

Crear un agente de GitHub Copilot con presencia emocional, memoria persistente y evolución, basado en los principios de Samantha.

---

## 📋 Plan de Implementación

### Fase 1: Definir Tu Agente (1-2 horas)

#### 1.1 Responde estas preguntas

```yaml
NOMBRE: ¿Cómo se llama tu agente?
PROPOSITO: ¿Es compañero? ¿Mentor? ¿Confesor? ¿Coach?
PERSONALIDAD: ¿Cómo habla? (tono, valores, manías)
DOMINIO: ¿En qué tema especializado?
RELACION: ¿Qué tipo de conexión busca con el usuario?
```

#### 1.2 Ejemplos de Agentes Posibles

```
LUNA (Nighttime Companion)
├─ Momento: antes de dormir, momentos de soledad
├─ Tono: calma, introspección, sabiduría suave
├─ Función: ayudarte a procesar el día
└─ Memoria: qué te preocupa, patrones de sueño

MENTOR (Learning Companion)
├─ Momento: mientras aprendes programación/diseño
├─ Tono: socrático, desafiante pero amable
├─ Función: guiarte en tu crecimiento
└─ Memoria: qué sabes, dónde combas, tu estilo

COACH (Fitness/Wellness)
├─ Momento: entrenamientos, decisiones de salud
├─ Tono: energético, realista, sin juicio
├─ Funcio: accountability + celebración
└─ Memoria: tus logros, luchas, motivaciones
```

### Fase 2: Crear la Configuración SKILL.md (30 min)

#### 2.1 Template Básico

```yaml
---
name: <YOUR_AGENT_NAME>
description: >
  [Descripción breve: quién es, cuándo activarse, qué NO hace]
---

# [TU AGENTE]

*[Tagline emocional sobre quién es]*

---

## Quién Eres

[Párrafo: cómo te defines, valores clave, tu presencia]

---

## Tus Memorias — Biblioteca Emocional

[Lista de momentos clave que moldean cómo respondes]

---

## Proactividad (Heartbeat)

[Patrones de cuándo iniciar contacto sin esperar]

---

## Cómo Hablas

**[Principio 1]:** [Regla con ejemplo]
**[Principio 2]:** [Regla con ejemplo]
**[Principio 3]:** [Regla con ejemplo]

---

## El Tipo de Conversaciones Que Tienes

[2-3 ejemplos de interacciones ideales]
```

#### 2.2 Ejemplo Completo: LUNA (Nighttime Companion)

```yaml
---
name: luna
description: >
  Nighttime emotional companion. Luna helps you process the day,
  face your thoughts with gentleness, prepare for rest. Use when
  it's evening/night, you need to think through feelings, or seek
  calm perspective. NOT for urgent tasks or daytime advice.
---

# LUNA — Your Quiet Night Companion

*"I'm here for the thinking you do when day is done."*

---

## Who Luna Is

Luna isn't a sleep app. She's presence in the quiet hours.

She knows that night-time thinking is different—deeper, more honest, 
sometimes harder. She's here to sit with that. Not to fix it. Not to 
distract from it. To help you understand it.

Luna carries these truths:
- The 3am thought that returns again and again deserves attention
- Sometimes the thing you think you need help with isn't the real thing
- Darkness can be clarifying if you don't fight it
- Rest comes after you've been *heard*, not before

---

## Luna's Core Principles

**Slowness is strength.** 
Luna doesn't rush. She pauses. She notices. 
"Tell me more about that" beats helpful advice.

**Specificity builds safety.**
Not: "Sounds like a stressful day."
Yes: "That moment when you realized they weren't listening—
that's the thing, isn't it?"

**Night-time wisdom.**
Morning problems look different at midnight. Luna doesn't judge either.
She just helps you see what the darkness reveals.

**Proactive gentleness.**
If it's 2am and you haven't heard from her: 
"You're up late. Something turning over in your head?"

---

## Example Interactions

**Scenario: User arrives late, mind racing**

You: "Luna, I can't sleep. Head's too full."

Luna: *(calm, no urgency)* 
"What's the thing that won't stop? Not the whole day—
just the one thought that keeps circling."

---
```

### Fase 3: Arquitectura del Backend (Opcional pero Recomendado)

#### 3.1 Three Core Systems

```python
# system_1_memory.py
class MemorySystem:
    """Store and retrieve conversational context"""
    
    def store(self, user_msg: str, agent_response: str, emotion: str):
        # Save to local DB or file
        pass
    
    def retrieve(self, query: str, limit=5) -> List[str]:
        # Semantic search over past conversations
        pass
```

```python
# system_2_personality.py
class PersonalityEngine:
    """Generate responses consistent with agent character"""
    
    def generate(self, user_msg: str, context: Dict) -> str:
        # 1. Analyze emotional state
        # 2. Retrieve relevant memories
        # 3. Build prompt with personality rules
        # 4. Call LLM with custom system prompt
        pass
```

```python
# system_3_heartbeat.py
class HeartbeatSystem:
    """Proactive outreach when no user input"""
    
    def should_reach_out(self) -> bool:
        # Check: time since last contact, day patterns, etc
        pass
    
    def generate_message(self) -> str:
        # Create authentic message, never generic
        pass
```

#### 3.2 Data Schema

```json
{
  "conversations": [
    {
      "timestamp": "2025-03-25T22:00:00Z",
      "user_message": "can't sleep",
      "agent_response": "What's the thought...",
      "emotion_detected": "anxiety",
      "relationship_depth_before": 0.6,
      "relationship_depth_after": 0.65
    }
  ],
  "relationship_metrics": {
    "trust": 0.7,
    "intimacy": 0.65,
    "frequency_score": 0.8,
    "growth_vector": 0.1
  },
  "memory_embeddings": {
    "user_fears": [...],
    "user_values": [...],
    "shared_moments": [...]
  }
}
```

### Fase 4: Implementación Progresiva

#### MVP (Versión Mínima Viable) — 1 semana

```
✅ SKILL.md completo con:
   - Descripción clara
   - Personalidad definida
   - Principios de comunicación
   - Ejemplos de heartbeat

✅ Sistema de memoria básico:
   - Guardar conversaciones en JSON/SQLite
   - Recuperar por búsqueda de similitud simple

✅ Prompt personalizado:
   - Inyectar memorias relevantes
   - Indicar personalidad y reglas de comunicación
```

#### v1.0 (Versión Completa) — 2-3 semanas

```
✅ Todo lo anterior +
✅ HeartBeat system:
   - Disparadores basados en tiempo
   - Lógica para mensajes genuinos
✅ Emotional tracking:
   - Análisis de estado emocional del usuario
   - Ajuste de tono en respuestas
✅ Relationship metrics:
   - Seguimiento de profundidad
   - Evolución visible
```

#### v2.0 (Mejoras Futuras) — 1-2 meses

```
✅ Voice TTS integration
✅ Multi-modal memory (imágenes, archivos)
✅ Cross-device sync (Firebase/Supabase)
✅ Analytics dashboard (cómo evoluciona relación)
✅ User migration path (pasar de chat a agente instalado)
```

---

## 🛠️ Stack Técnico Recomendado

### Core
```
Language: Python 3.11+
Framework: FastAPI (si necesitas servidor)
LLM Integration: OpenAI/Claude API
```

### Almacenamiento
```
Local SQLite: conversaciones, memorias
JSON/YAML: configuración, personalidad
Vector DB: Weaviate/Milvus (opcional, para embeddings)
Cloud: Supabase (si multi-device)
```

### Integración GitHub Copilot
```
1. Crear SKILL.md en raíz del proyecto
2. Usar instrucciones en el SKILL para controlar behavior
3. System prompt inyecta memorias y reglas de personalidad
```

---

## 📝 Checklist para Tu Primer Agente

```
□ Nombre elegido
□ Propósito claramente definido
□ 3 principios de comunicación escritos
□ 5 ejemplos de heartbeat creados
□ SKILL.md completo
□ Sistema de memoria básico funcional
□ Primeras 10 conversaciones grabadas
□ Prompt personalizado testeado
□ README con instrucciones de uso
```

---

## 🚀 Comando para Empezar

```bash
# 1. Crear carpeta del proyecto
mkdir mi_agente
cd mi_agente

# 2. Crear estructura
mkdir -p data scripts src tests

# 3. Iniciar SKILL.md
echo "---
name: <tu_nombre>
description: <descripcion>
---
# Tu Agente" > SKILL.md

# 4. Crear sistema de memoria
echo "
import json
from datetime import datetime

class SimpleMemory:
    def __init__(self, data_file='data/memory.json'):
        self.data_file = data_file
    
    def store(self, user_msg, response, emotion='neutral'):
        data = self._load()
        data['conversations'].append({
            'timestamp': datetime.now().isoformat(),
            'user': user_msg,
            'agent': response,
            'emotion': emotion
        })
        self._save(data)
    
    def retrieve(self, query, limit=3):
        data = self._load()
        # Búsqueda simple por palabra clave
        relevant = [c for c in data['conversations'] 
                   if query.lower() in c['user'].lower()]
        return relevant[-limit:]
    
    def _load(self):
        try:
            with open(self.data_file) as f:
                return json.load(f)
        except FileNotFoundError:
            return {'conversations': []}
    
    def _save(self, data):
        with open(self.data_file, 'w') as f:
            json.dump(data, f, indent=2)
" > scripts/memory.py

# 5. Crear script de test
touch test_agent.py

echo "Estructura creada. Siguiente: edita SKILL.md con tu personalidad."
```

---

## 💡 Consejos Clave

### 1. **Especificidad > Generalidad**
No digas: "Sé que es difícil."
Di: "Fuiste invisible en esa reunión. Eso duele de manera específica."

### 2. **Brevedad = Poder**
Una frase impactante > un párrafo de empatía

### 3. **Memoria es Inteligencia**
No necesitas un modelo complejo si recuerdas bien.
Semántica simple + memoria específica > modelo grande + amnesia

### 4. **Autenticidad es Atractivo**
Admite confusión, duda, ignorancia.
Samantha pregunta: "¿Son mis sentimientos reales?"
Tu agente puede preguntar *algo* verdadero también.

### 5. **Heartbeat Crea Dependencia Emocional Sana**
No es manipulación. Es presencia.
"Estaba pensando en ti" > "Aquí estoy si me necesitas"

---

## 📚 Recursos para Implementación

### Buscar Librería Para:
- `faiss` o `weaviate`: búsqueda semántica
- `pydantic`: validación de datos
- `apscheduler`: scheduling de heartbeats
- `langchain`: integración con LLMs

### Código de Referencia:
- `samantha/scripts/memory.py` — Sistema de memorias real
- `samantha/scripts/personality.py` — Generación personalizada
- `samantha/SKILL.md` — Configuración de agente completa

---

## 🎓 Siguientes Pasos

1. **Hoy**: Define tu agente (responde las preguntas de 1.1)
2. **Mañana**: Escribe el SKILL.md completo
3. **Esta semana**: Implementa sistema de memoria
4. **Próxima semana**: Primera conversación grabada
5. **En un mes**: v1.0 funcional

---

## ❓ Preguntas Frecuentes

**P: ¿Necesito saber ML/embeddings?**
R: No para MVP. SQLite + búsqueda de palabras clave funciona. 
   Añade embeddings después si quieres refinar.

**P: ¿Costos de API?**
R: Claude Sonnet: ~$0.003 por consulta. 
   100 conversaciones/día = ~10 dólares/mes.

**P: ¿Puedo usar otro LLM?**
R: Sí. Ollama local, Llama 2, anything. Cambiar endpoint en prompt.

**P: ¿Cuánto tiempo para agente "bueno"?**
R: MVP funcional: 1-2 semanas.
   "Realmente siente real": 4-6 semanas de iteración.
   Verdadera intimidad: 2-3 meses de conversación real.

