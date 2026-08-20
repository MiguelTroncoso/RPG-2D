# Lumbre de Nácar — Arquitectura inicial

## Presentación Alpha 1.0

`AlphaOneArtBuilder` es la fuente determinista del arte procedural de tiles, props y actores. El runtime UI usa `AlphaOneUiArt` únicamente para crear sprites pequeños no persistentes del menú, selección, HUD, inventario y diálogo. Las reglas H3–H13, los saves y los contratos offline→online no dependen de estas texturas. `AndroidSerializationGuard` continúa bloqueando estado runtime, managed references, Missing Scripts y duplicados en escenas.

## Principio

El proyecto comienza offline para iterar rápido, pero la presentación nunca decide por sí sola un resultado persistente. Las reglas se mantienen en assemblies sin `UnityEngine` y la sesión es una frontera reemplazable.

## Invariante de serialización Android

Las escenas solo persisten configuración authored: assets, IDs, parámetros,
layers, transforms de respawn y wiring estable de presentación. Targets,
componentes runtime, modelos, buses de eventos, timers, caches, buffers,
arrays de entidades y estados de acción se reconstruyen en `Awake`, `OnEnable`,
`Start` o mediante los runtimes de escena. `AndroidSerializationGuard` aplica
esta regla antes de `Build` y `Validate` del mundo Alpha 0.9.2.

## Capas

| Capa | Assembly | Responsabilidad | Dependencias permitidas |
| --- | --- | --- | --- |
| Dominio | `Game.Domain` | Estado y tipos conceptuales puros | BCL mínima |
| Aplicación | `Game.Application` | `IGameSession`, comandos, eventos y resultados | `Game.Domain` |
| Cliente | `Game.Client` | MonoBehaviours, escenas, input, UI, movimiento, presentación y composición offline | Unity, `Game.Application`, `Game.Domain`, `Game.Infrastructure.Local` |
| Infraestructura local | `Game.Infrastructure.Local` | Sesión local y persistencia JSON del slice | `Game.Application`, `Game.Domain` |
| Tests | `Game.Tests.*` | Pruebas de contratos y ejecución | assemblies bajo prueba + Test Framework |

## Flujo de sesión

```mermaid
flowchart LR
    Input[Input System] --> Intent[Intento del cliente]
    Intent --> Session[IGameSession]
    Session --> Local[LocalGameSession H1]
    Session -. mismo contrato futuro .-> Remote[RemoteGameSession]
    Local --> State[Estado de sesión]
    Remote --> Server[Servidor autoritativo]
    State --> Presentation[Presentación Unity/Cinemachine/UI]
```

En H3/H4B/H5/H6 el flujo queda así: dispositivo → `H3PlayerInputReader` → `MovementIntent` → `H3PlayerController` → `Rigidbody2D`/colisiones → Cinemachine. El ataque sigue un flujo separado: botón/teclado → `H4PlayerCombatController` → `IAttacker` → `ITargetable`/`IDamageable` → `IHealth` → feedback. Las habilidades siguen: input → `H4BPlayerAbilityController` → modelos puros de Calor/defensa/área → adaptador de objetivos/feedback. La onda sigue: IA común → `ResonantWaveAttackModel` → telegraph → resolución de daño. La misión sigue: muerte de combate → `H5CombatEventBridge` → `DomainEventBus` → `H5MissionModel` → inventario/equipamiento → HUD. La progresión sigue: evento de derrota/recompensa → `H6ProgressionModel` → XP/nivel → `ExperienceGainedEvent`/`LevelUpEvent` → HUD y `ISaveRepository`. El dominio no conoce Unity ni el dispositivo de entrada.

## Alpha 0.9.1: contenido escalable offline

`Alpha09WorldRuntime` compone el estado local de zona, clima, hora,
checkpoints, mapas desbloqueados, recetas fabricadas y nombres de zona. `CraftingModel` y los modelos
existentes de misión, inventario, loot y oro permanecen en `Game.Domain`; los
ScriptableObjects de `Game.Client.Config` son datos editables y no autoridad de
reglas. Los eventos `EscortCompletedEvent`, `ItemDeliveredEvent` y
`CraftCompletedEvent` amplían la misma frontera de dominio.

El builder genera contenido determinista y conserva IDs append-only para no
invalidar partidas existentes. Las entidades de escena se configuran mediante
controladores reutilizables (`H11NpcController`, `H11EnemyController`,
`H11ZoneTrigger`, `Alpha09Checkpoint`) y el HUD solo consume snapshots. Esta
composición permite sustituir la fuente local por un servidor autoritativo en
una fase posterior sin reescribir los modelos de crafting, loot, misión,
inventario o economía.

Las misiones conservan categoría, repetición y prerrequisito como datos del
dominio: las 20 principales se encadenan por `prerequisiteMissionId`, mientras
las secundarias y repetibles no duplican lógica de aceptación. Los diálogos de
NPC se serializan como saludo, misión activa y entrega; `H11NpcController`
selecciona el texto según el snapshot de `MissionLogModel`. La variedad de
enemigos se expresa mediante estadísticas, patrón de patrulla, habilidad,
defensa y zona en sus ScriptableObjects, reutilizando el controlador H11.

La UI de operaciones es secundaria: el mundo conserva solo un botón de acceso
y el inventario/comercio/uso/equipamiento/crafting se abren en un panel hijo.
Esto reduce solapamiento visual sin convertir la UI en autoridad de reglas.

## Capas oficiales de escena

| Layer | Uso | Regla H3 |
| --- | --- | --- |
| `WorldGround` (8) | Meshes de plaza, sendero y cueva | Solo representación del suelo greybox |
| `WorldObstacle` (9) | Límites y celdas bloqueadas | Colisiona con `Player` |
| `Player` (10) | Avatar y visual | Única entidad móvil de H3 |
| `PlayerRespawn` (11) | Punto de retorno | No participa como obstáculo |
| `NavigationDebug` (12) | Preview y herramientas de navegación | Editor/debug, no gameplay |
| `PlayerUI` (13) | Canvas y joystick móvil | Presentación, no reglas de mundo |
| `Enemy` (14) | Mordeluz y sus visuales | Objetivo de combate; no bloquea físicamente al jugador |

Las capas se declaran en `Game.Domain/Constants/ProjectLayers.cs` y se aplican al construir la escena. `GreyboxDebugGizmos` dibuja información de depuración sin añadir objetos de navegación al runtime. `Enemy` ignora la colisión física con `Player` para que una criatura no bloquee la navegación; el alcance y el estado de IA siguen validando el combate.

## Migración offline → online

1. Mantener las reglas puras y versionar comandos/eventos.
2. Convertir `LocalGameSession` en un adaptador de pruebas, no en la fuente definitiva de economía.
3. Añadir una `RemoteGameSession` que envíe intenciones y reciba snapshots/eventos autorizados.
4. Recalcular en servidor movimiento válido, daño, XP, oro, botín, misión e inventario.
5. Hacer que el cliente interpole y presente estado recibido; nunca aceptar del cliente el resultado final de una recompensa.
6. Migrar el guardado local solo como importación explícita y revisable, nunca como autoridad automática.

## Decisiones que evitan deuda temprana

- Sin Singleton global de gameplay.
- Sin referencias de `UnityEngine` en dominio/aplicación.
- Sin `Resources` ni Addressables durante H1.
- Sin IDs generados por posición de escena para entidades persistentes.
- Sin API de tienda, VIP o economía en el cliente.
- Sin implementar una abstracción de red antes de tener un slice offline medible.
- El reloj de combate se inyecta mediante `ICombatTimeSource`; el cliente usa `UnityCombatTimeSource` y los tests controlan el tiempo manualmente.
- El progreso de H5 usa eventos de dominio y IDs estables de entidad; la recompensa se valida dentro del modelo de misión, no desde el HUD ni el botón de interacción.
- El runtime cliente compone temporalmente `JsonFileSaveRepository` desde `Game.Infrastructure.Local`; el contrato visible para la aplicación es `ISaveRepository`, por lo que un adaptador remoto puede sustituirlo sin serializar `MonoBehaviour` ni mover reglas al cliente.
- Los DTOs de `Game.Domain.Persistence` contienen solo datos primitivos, listas e IDs estables. La conversión a JSON y el acceso a `Application.persistentDataPath` quedan fuera del dominio.

## Presentación H7

H7 añade una capa de presentación dentro de `Game.Client/Presentation` sin convertirla en autoridad de juego:

- `H7CharacterView` traduce movimiento, ataques, daño, muerte, habilidades y estados de IA a clips Animator.
- `H7PresentationRuntime` escucha resultados de combate, eventos de misión, recompensa, equipamiento y nivel para disparar feedback.
- `H7VfxPool` prewarmiza efectos y limita la cantidad activa; `H7AudioFeedback` mantiene fuentes de one-shot y ambientes por zona.
- `H7StatusHud` solo lee salud, Calor, XP, misión, inventario y equipamiento; `H7NaraPresentation` solo presenta proximidad y estado de misión.
- `H7CameraPolish` opera sobre la cámara Cinemachine oficial con offsets temporales; no cambia el target ni la simulación.
- `H7PresentationBuilder` mantiene el scene graph de H3–H6 y permite reconstruir la presentación de forma idempotente.

El arte base se importa como SpriteRenderer, pero el grid lógico, los colliders, la navegación, el respawn y las capas oficiales siguen siendo los contratos de gameplay. La presentación puede reemplazarse por una futura capa de arte final o por una vista remota sin mover modelos puros ni DTOs.

## Optimización y UX H8

H8 amplía únicamente la presentación y las herramientas de validación:

- `H8LocalSettings` guarda preferencias de música, FX, vibración, calidad y diagnósticos en `PlayerPrefs`; no comparte claves ni formato con el save de partida de H6.
- `H8PauseController` compone pausa, opciones y salida sobre el Canvas de `PlayerUI`; modificar el tiempo global solo es una preocupación de presentación y se restaura al destruir el controlador.
- `H8PerformanceOverlay` lee contadores de Unity con `ProfilerRecorder` y solo muestra datos cuando QA activa FPS o debug. No concede estado ni modifica simulación.
- `H8Tooltip` comparte un único panel de ayuda contextual para evitar una colección de ventanas y Canvas adicionales.
- `H8OptimizationBuilder` mantiene la escena idempotente, limita configuración visual y no toca `Game.Domain`, `Game.Application`, los modelos de combate, misión, progresión o persistencia.

La frontera sigue siendo: dominio/aplicación deciden estado; infraestructura local lo persiste; cliente y presentación presentan. H8 no introduce autoridad paralela, red, Addressables ni una abstracción de configuración dentro del dominio.

## Pulido de vertical slice H9

H9 mantiene la misma frontera y solo refina la presentación existente:

- `H9SafeAreaLayout` contiene la raíz de `PlayerUI` dentro de `Screen.safeArea`; controles, HUD y menús continúan siendo consumidores de los mismos contratos H3–H8.
- `H9VerticalSlicePolishBuilder` es idempotente y modifica únicamente jerarquía/layout UI, parámetros de Cinemachine, collider de límites visuales y versión de presentación.
- El builder sincroniza el offset de composición tanto en `CinemachineFollow` como en `H3CinemachineFollowTarget`, evitando que el binding de H3 sobrescriba la configuración H9 durante `Awake`.
- `H7CameraPolish` conserva el target oficial y aplica composición, amortiguación y zoom sin decidir movimiento ni colisiones.
- `H7StatusHud` y `H5MissionHud` siguen leyendo estado de combate, misión, inventario y progresión; el segundo solo muestra prompts contextuales y nunca ejecuta reglas.
- La preparación Android usa `PlayerSettings`/BuildPipeline y una captura física solo se considera válida cuando proviene de un dispositivo conectado, no de una simulación del editor.

No se añaden sistemas de servidor, networking, economía, drops, misiones, habilidades ni nuevos actores. La migración offline → online definida arriba permanece intacta.

## Control del jugador y combate táctil H10

H10 conserva la separación de capas y añade solo adaptadores del cliente:

- `H3PlayerInputReader` es la única puerta de entrada para movimiento y acciones. `InputAction.started` captura una pulsación en un latch común; joystick virtual, teclado, mouse y gamepad siguen el mismo `InputActionMap`.
- `MovementIntent`, `PlayerLocomotionModel` y `LocomotionVelocity` viven fuera de Unity. La capa cliente convierte la intención lógica a la base isométrica, aplica el movimiento mediante `Rigidbody2D` y conserva la dirección de mirada para la presentación/ataque.
- `PlayerActionStateModel` y `H10PlayerActionStateController` son una frontera de compatibilidad para `Idle`, `Moving`, `Attacking`, `Defending`, `AreaAttack`, `Interacting`, `Paused` y `Dead`. No contienen daño, cooldown, Calor, misión ni progresión.
- `H4PlayerCombatController`, `H4BPlayerAbilityController` y `H5PlayerMissionController` consumen esa frontera sin mover sus reglas puras. El feedback táctil (`H10TouchButtonFeedback`) solo presenta pulsación; no ejecuta gameplay.
- Al perder foco, el lector limpia los latches y reinicia únicamente dispositivos virtuales `OnScreen`, evitando acciones pegadas después de suspender Android.

La causa raíz de H10 fue el muestreo directo de `WasPressedThisFrame` en varios controladores, que podía perder la transición entregada por `OnScreenButton` en el siguiente update y no compartía la política de pausa/foco. El latch por acción y la puerta de estado corrigen ese borde sin introducir una autoridad paralela. La simulación sigue local/offline; una futura sesión autoritativa podrá validar las mismas intenciones y resultados en servidor.

## Sprint 2 — mundo, inventario y economía

H11–H13 mantienen la misma frontera. `Game.Domain/World` contiene el registro
de misiones y sus objetivos; `Game.Domain/Inventory` contiene stacks y slots;
`Game.Domain/Loot` resuelve tablas deterministas; y
`Game.Domain/Economy` contiene el monedero y sus operaciones. Los ScriptableObjects
de `Assets/Game/Config/Sprint2` son configuración, no autoridad: se convierten a
modelos puros al inicializar `H11WorldRuntime`.

Los NPC (`H11NpcController`) comparten interacción por proximidad y publican
eventos. `H11EnemyController` adapta estadísticas configurables a la base de
combate H4; `H11EnemyRespawnPool` controla el ciclo de reaparición. El HUD H11
solo llama casos de uso del runtime para comprar, vender o equipar y muestra
snapshots de misión, inventario y oro.

La persistencia amplía los DTOs de `SaveGameData` a schema v2 con migración en
memoria para v1. El repositorio JSON sigue siendo local y reemplazable por una
sesión remota futura. XP de las recompensas H11 vuelve a entrar por
`H6ProgressionModel`, evitando una segunda autoridad de progresión.

La escena no debe contener scripts serializados como `MonoScript` embebidos ni
referencias locales sin GUID. Esta regla quedó reforzada durante Sprint 2:
`H11EnemyEventBridge` se mantiene como archivo independiente con GUID externo,
porque el formato embebido provocó el crash nativo
`CachedReader::OutOfBoundsError` al cargar `VerticalSlice` en Android. Los
builders deben auditar esta condición junto con IDs locales sin resolver antes
de generar un APK.

## Riesgos pendientes

La interfaz de sesión no define aún serialización, autenticación, reconciliación, tick rate ni transporte. Es intencional: esas decisiones pertenecen al spike online posterior a la demo y no deben simularse en H9. Los modelos de combate, habilidades, misión, inventario y progresión son puros y el cliente solo los adapta; una futura sesión autoritativa deberá recalcular Calor, cooldown, duración, daño, salud, muerte, progreso, XP, nivel, entrega y equipamiento en servidor. El save local y las preferencias H8 quedan como formatos locales de transición controlada, no como autoridad online.

## Alpha 1.0 — composición de producción offline

`AlphaOneWorldCompositionRoot` es el punto de composición de cada escena. Carga
el catálogo de configuración, inicializa `AlphaOneSessionRuntime` y conecta los
adaptadores de jugador, NPC, interacción, HUD, portales, checkpoints y
recompensas. Los modelos de dominio H3–H13 no reciben referencias a Unity.

Los builders son herramientas Editor, no dependencias runtime: generan arte,
ScriptableObjects, escenas y prefabs de forma determinista. El runtime guarda
IDs, cantidades y nombres de escena en JSON local; no serializa snapshots de
Rigidbody, timers, targets, caches ni controladores dentro de las escenas.
`AndroidSerializationGuard` inspecciona los componentes Alpha 1.0 además de
las capas anteriores y bloquea managed references runtime, Missing Scripts y
duplicados.

La transición de zona es una intención local (`AlphaOnePortal`) que actualiza
la sesión y carga una escena configurada. El mismo contrato puede sustituirse
por un comando remoto en una fase online: autoridad de movimiento, combate,
loot, misiones, XP, oro e inventario no se mueve al HUD ni a los prefabs.

La cámara es Cinemachine y la presentación consume estado; `AlphaOneClassVisual`
elige una vista de Guardian, Ranger, Arcanist o Stalker sin convertir sprites
en autoridad de clase. Esta separación permite reemplazar el arte procedural
por arte final sin reescribir reglas ni save.
