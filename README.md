# Sistema de Monitoreo y Telemetría de Flotas GPS

Prototipo fullstack que recibe coordenadas GPS de vehículos, calcula su estado en tiempo real
(En movimiento, Detenido, Sin señal) y los muestra en un panel web con tabla y mapa.

🎥 **Video de sustentación:** [ENLACE DE YOUTUBE NO LISTADO]

## 1. Cómo ejecutarlo

Requisito: Docker Desktop.

```bash
git clone https://github.com/99JAAQ/simon-fleet-telemetry.git
cd Prueba tecnica - simon movilidad
docker compose up --build
```

| Servicio   | URL                             |
|------------|---------------------------------|
| Panel web  | http://localhost:3000           |
| API        | http://localhost:8080/vehicles  |

El simulador arranca automáticamente y empieza a enviar datos. En los primeros segundos puede
mostrar "sin conexión con la API" mientras esta termina de iniciar; reintenta solo.

<details>
<summary>Ejecutar sin Docker</summary>

Requisitos: .NET [9/10] SDK y Node.js 20+.

```bash
# Terminal 1 — API
dotnet run --project backend/src/Fleet.Api

# Terminal 2 — Simulador (usar el puerto que muestre la API)
dotnet run --project simulator/Fleet.Simulator -- http://localhost:[PUERTO]

# Terminal 3 — Frontend (ajustar VITE_API_BASE_URL en frontend/.env.development)
cd frontend && npm install && npm run dev
```
</details>

## 2. Arquitectura

```
┌─────────────┐  POST /gps   ┌──────────────────────┐  GET /vehicles  ┌──────────────┐
│  Simulador  │ ───────────▶ │   API (.NET)         │ ◀────────────── │  Panel React │
│  (consola)  │  cada 3-5 s  │  Validación          │  polling 5 s    │  Tabla+Mapa  │
└─────────────┘              │  Cálculo de estados  │                 └──────────────┘
                             │  Repositorio memoria │
                             └──────────────────────┘
```

```
backend/
  src/Fleet.Api/
    Domain/      → Modelo (GpsReading, VehicleStatus)
    Services/    → Lógica (cálculo de estados, distancia, validación)
    Storage/     → Repositorio (interfaz + implementación en memoria)
    Endpoints/   → Rutas HTTP
    Contracts/   → Formato de respuestas de la API
  tests/Fleet.Api.Tests/ → Pruebas unitarias (xUnit)
simulator/       → App de consola que simula los vehículos
frontend/        → SPA en React + TypeScript + Leaflet
```

**Por qué esta estructura:** separa responsabilidades en capas simples (dominio, lógica,
almacenamiento, HTTP) sin la complejidad de patrones como CQRS o MediatR, que serían excesivos
para un prototipo. El repositorio está detrás de una interfaz, así que cambiar a SQL Server o
Redis no afectaría al resto del código.

**Stack:** .NET [9/10] (Minimal API) · React + Vite + TypeScript · Leaflet · Docker.
Elegí .NET porque es mi stack principal y forma parte del stack de la empresa, y React por la
misma razón. Usé Vite en lugar de Next.js porque es una SPA de una sola pantalla sin necesidad
de renderizado en servidor.

## 3. Decisiones técnicas

| Decisión | Por qué | Costo / limitación |
|---|---|---|
| Almacenamiento en memoria (`Dictionary` + `lock`) | Cero configuración para quien revisa | Los datos se pierden al reiniciar la API |
| Máximo 100 lecturas por vehículo | Evita que la memoria crezca sin límite; el cálculo solo necesita ~2 min de historial | No hay historial completo de rutas |
| Validación manual del JSON | Mensajes 400 claros por campo y sin errores 500 ante JSON malformado o tipos incorrectos | Más código que el binding automático |
| Errores en formato ProblemDetails (RFC 7807) | Estándar de la industria para APIs REST | — |
| Estado calculado al consultar, no al guardar | "Sin señal" ocurre justamente cuando no llegan datos | Se recalcula en cada GET (aceptable a esta escala) |
| Movimiento = desplazamiento > 10 m (Haversine) | El GPS real tiene ruido; comparar coordenadas exactas daría falsos "en movimiento" | El umbral de 10 m es configurable pero fijo en código |
| Coordenadas como `double` | Las funciones trigonométricas de .NET trabajan con `double`; `decimal` es para dinero | — |
| Polling cada 5 s | Es lo que pide el enunciado y es simple de implementar y depurar | Mayor latencia y más peticiones que SSE/WebSockets |
| `CircleMarker` en el mapa | Permite colorear por estado y evita el problema conocido de íconos de Leaflet con Vite | — |
| Datos reales de la API en el mapa (no mock) | La integración funcionó en el tiempo disponible | — |
| CORS configurable por `appsettings` / variables de entorno | Funciona igual en local y en Docker; no se usa `AllowAnyOrigin` por seguridad | — |

### Interpretación de las reglas de estado

El enunciado deja un caso sin definir: un vehículo cuyo último dato llegó hace **entre 60 y 120
segundos** no cumple "En movimiento" (no hay datos en el último minuto) ni "Sin señal" (más de 2
minutos). Lo resolví así, en este orden:

1. Último dato hace **más de 120 s** → **Sin señal**.
2. Algún desplazamiento **mayor a 10 m** recibido en los **últimos 60 s** → **En movimiento**.
3. En cualquier otro caso → **Detenido** (no hubo cambios de posición en el último minuto).

[SI LES PREGUNTASTE Y RESPONDIERON, MENCIÓNALO AQUÍ.]

**Reloj de referencia:** el estado compara el `timestamp` enviado por el dispositivo contra la
hora actual del servidor. Si el reloj del dispositivo estuviera desfasado, el estado podría ser
incorrecto; en producción habría que guardar también la hora de recepción en el servidor.

### Otros comportamientos a tener en cuenta
- Si se elimina un vehículo mientras el simulador sigue enviando datos, el vehículo **reaparece**
  con la siguiente coordenada recibida (no hay registro previo obligatorio de vehículos).
- El simulador incluye un **cuarto vehículo (VH-004)** que deja de transmitir después de un minuto,
  para poder observar los tres estados en el panel.

## 4. API

| Método | Ruta | Respuestas |
|---|---|---|
| POST | `/gps` | 201 creado · 400 datos inválidos (con el campo que falló) |
| GET | `/vehicles` | 200 lista (puede ser `[]`) |
| GET | `/vehicles/{id}` | 200 · 404 vehículo no encontrado |
| DELETE | `/vehicles/{id}` | 204 eliminado · 404 vehículo no encontrado |

Ejemplo de error de validación:
```json
{
  "title": "Datos inválidos",
  "status": 400,
  "errors": { "lat": ["El campo lat debe estar entre -90 y 90."] }
}
```

Todos los escenarios se pueden probar con el archivo `backend/src/Fleet.Api/Fleet.Api.http`.

## 5. Simulador

- 4 vehículos simultáneos en Bogotá, cada uno envía una coordenada cada 3 a 5 segundos.
- VH-001 y VH-002 se mueven, VH-003 está estacionado y VH-004 pierde la señal después de 1 minuto.
- Alrededor de 10% de los envíos son inválidos a propósito, con 6 variantes que prueban cada regla
  de validación: campo faltante, latitud fuera de rango, latitud como texto, ID vacío, fecha
  inválida y JSON malformado.
- Si la API no responde, registra el error y sigue intentando, sin detenerse.

## 6. Pruebas

```bash
dotnet test
```

Cubren la lógica de cálculo de estados: sin señal, el límite exacto de 120 s, movimiento,
detención, ruido GPS menor a 10 m, el intervalo de 60 a 120 s, movimiento con la lectura previa
fuera de la ventana y lecturas desordenadas.

## 7. Pregunta de reflexión: eliminación con caché y base de datos

Al eliminar un vehículo hay que borrarlo tanto de la base de datos como de Redis; si solo se borra de la base de datos, Redis seguirá devolviéndolo como si existiera (ya me pasó en otro proyecto).

El orden importa: primero se elimina de la base de datos, que es la fuente de verdad, y después se borra en Redis. Si se hace al revés, en ese intervalo otra lectura puede ver la caché vacía, consultar la base de datos y volver a llenar Redis con un registro que ya no existe.

Si falla el borrado en Redis, conviene reintentar. Como respaldo adicional, las claves en Redis deberían tener un TTL corto para que, incluso si fallan los reintentos, el dato obsoleto no se quede ahí para siempre.

En un proyecto anterior usamos una tabla de pendientes atendida por un worker. Esa misma idea —el patrón outbox— encaja bien aquí: guardar la invalidación de caché dentro de la misma transacción de borrado del vehículo, y que un proceso en segundo plano la ejecute y reintente si Redis no responde al instante.

## 8. Reporte de IA

### ¿Qué herramientas de IA usaste?
Claude.

### ¿Para qué tareas específicas te apoyaste en la IA?
- Obtener la fórmula de Haversine para calcular la distancia entre dos coordenadas.
- Definir la estructura de carpetas y archivos del proyecto.
- Agilizar la creación de los Dockerfiles y el docker-compose.
- En el frontend: la estructura de componentes, el hook de polling y la integración del mapa
  con Leaflet.
- Estilos CSS.
- Generar los datos de prueba del simulador y los casos del archivo `.http`.
- Redactar y ordenar partes de este README.

Las decisiones de comportamiento las revisé y validé yo: la interpretación del intervalo de 60 a
120 segundos, el limite de 10 metros para el ruido GPS y los códigos HTTP de cada escenario. Probé
cada endpoint con el archivo `.http`, ejecuté las pruebas unitarias y verifiqué en el panel que
los vehículos pasaran por los tres estados.

### ¿Qué error de la IA encontraste y cómo lo corregiste?
En el validador, el método `ReadTimestamp` que me entregó no compilaba:

`CS0165: Uso de la variable local no asignada 'timestamp'`

La variable `timestamp` se declaraba dentro de una condición con `&&` y el resultado se guardaba en
una variable intermedia (`isValidDate`). Si la primera parte de la condición era falsa, el
`TryParseExact` nunca se ejecutaba, así que el compilador no podía asegurar que `timestamp` tuviera
un valor al momento de devolverla.

Lo corregí moviendo toda la condición directamente dentro del `if` y devolviendo `timestamp` dentro
de ese bloque. Ahí el compilador sí sabe que ambas condiciones se cumplieron y que la variable fue
asignada.

## 9. Limitaciones y mejoras futuras

- **Persistencia:** reemplazar el repositorio en memoria por una base de datos (SQL Server o una
  de series de tiempo) para no perder datos al reiniciar.
- **Escala:** con miles de dispositivos, recibir las coordenadas por una cola de mensajes
  (Kafka, RabbitMQ o MQTT) en lugar de HTTP directo.
- **Tiempo real:** reemplazar el polling por Server-Sent Events para enviar cambios solo cuando
  ocurren.
- **Pruebas:** agregar pruebas del validador y pruebas de integración de los endpoints.
- **Hora de recepción:** guardar también la hora del servidor al recibir cada coordenada.