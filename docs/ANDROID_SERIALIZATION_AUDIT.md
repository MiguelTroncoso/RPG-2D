# Alpha 0.9.2 — Auditoría de serialización Android

Fecha: 2026-08-16  
Rama: `codex/alpha-0.9-prephysical-consolidation`  
Base: `9fb1f5d2380ad69afd18ac1f046c529fac16bec9`

## Incidente

La APK Alpha 0.9.1 cerraba durante la carga de `VerticalSlice` con el stack
nativo:

```text
SIGTRAP
CachedReader::OutOfBoundsError
SerializableManagedRefTransfer
ManagedObjectHostTransferRedirect<MonoBehaviour>
SerializedFile::ReadObject
LoadSceneOperation::Perform
```

La auditoría encontró una familia estructural de referencias derivadas del
runtime persistidas en `VerticalSlice.unity`: targets, componentes de combate,
runtime de misión/mundo, HUDs y arrays reconstruibles. Esos campos se
reasignaban en `Awake`, `Start` o mediante `Configure`, por lo que no eran
configuración de escena. Después de eliminar su persistencia, el YAML deja de
contener esos fileID y los componentes los reconstruyen en ejecución.

No se encontró el texto `SerializeReference`, `managedReferencesRegistry`,
`m_ManagedReferences` ni `SerializedManagedReference` en el código o en la
escena base. Por tanto, la causa no fue un atributo `[SerializeReference]`
explícito; fue la persistencia de estado/referencias runtime en componentes
`MonoBehaviour` junto con la evolución de sus layouts entre hitos.

## Componentes custom presentes en VerticalSlice

La escena reconstruida contiene 334 GameObjects y 230 `MonoBehaviour` custom.
La siguiente matriz cubre todos los tipos custom presentes; los números son
instancias después de `Alpha09WorldBuilder.Build`.

`Bootstrap.unity` contiene un `BootstrapSceneLoader` custom (1 instancia): no
tiene campos serializados; `_loadStarted` es estado runtime privado. Sus
referencias a escenas se obtienen desde `ProjectConstants`. Los componentes
Cinemachine, cámara, Canvas y EventSystem de ambas escenas son componentes
Unity authored y no contienen estado de gameplay del proyecto.

| Familia / componentes | Instancias | Configuración persistente | Estado runtime reconstruido |
| --- | ---: | --- | --- |
| `H3CinemachineFollowTarget` | 1 | offset | target del jugador |
| `H3PlayerController`, `H3PlayerInputReader`, `H3RespawnPoint` | 1 / 1 / 1 | velocidad, respawn, Input Actions, nombres | input reader, locomoción, velocidad, intención |
| `H10PlayerActionStateController` | 1 | ninguna | estado de acción |
| `H4BasicAttacker`, `H4CombatHealth`, `H4CombatFeedback` | 25 / 25 / 25 | daño, cooldown, vida, colores, duración | modelos de ataque/salud, feedback activo |
| `H4PlayerCombatController` | 1 | capas, alcance | input, atacante, salud, targets y secuencia |
| `H4BPlayerAbilityController`, `H4BAbilityHud`, `H4BAbilityFeedback`, `H4BWaveTelegraph` | 1 / 1 / 2 / 1 | calor, costes, cooldowns, capas, colores | input, combate, salud, modelos, buffers y audio |
| `MordeluzController`, `MordeluzResonanteController` | 3 / 1 | spawn, rangos, daño de onda, telegraph | target, salud, atacante, IA y reacción |
| `H11EnemyController`, `H11EnemyEventBridge`, `H11EnemyRespawnPool` | 20 / 20 / 1 | definition, loot, rangos, delay y límite | target, salud, atacante, puente, miembros y timers |
| `H5MissionRuntime`, `H5CombatEventBridge`, `H5MissionHud`, `H5NaraController`, `H5PlayerMissionController` | 1 / 4 / 1 / 1 / 1 | capacidad, kind, label, rango | modelos, runtime, Nara, jugador, input y progreso |
| `H11WorldRuntime`, `Alpha09WorldRuntime` | 1 / 1 | assets, IDs, capacidad, oro inicial, ciclo día/noche | event bus, inventario, misión, oro, crafting, mapas y reloj |
| `H11NpcController`, `H11MerchantController`, `H11PlayerInteractionController` | 14 / 1 / 1 | definitions, stock, rango, radio | runtime de mundo, input, último NPC y mensajes |
| `H11ZoneTrigger`, `Alpha09ZoneArea`, `Alpha09Checkpoint` | 19 / 14 / 6 | IDs, nombres, clima | runtime de mundo, visited y eventos |
| `H6ProgressionRuntime`, `H6ProgressionHud` | 1 / 1 | nombre de save, auto-save, label | runtime de misión/jugador, modelos, repositorio y posición pendiente |
| `Alpha09Hud`, `H11RpgHud` | 1 / 1 | textos, botones, paneles | runtimes de mundo/crafting/interacción y refresh |
| `H7PresentationRuntime`, `H7VfxPool`, `H7AudioFeedback`, `H7CameraPolish` | 1 / 1 / 1 / 1 | wiring de presentación, pool, volumen, cámara | listas, sources, clips, timers, shake y zoom |
| `H7CharacterView`, `H7NaraPresentation`, `H7WorldArtLayer` | 6 / 1 / 1 | sprites, animator, visuales y backdrop | cachés de animator, fases y resolución de jugador |
| `H7StatusHud`, `H8PauseController`, `H8PerformanceOverlay`, `H8Tooltip`, `H9SafeAreaLayout`, `H10TouchButtonFeedback` | 1 / 1 / 1 / 5 / 1 / 5 | referencias de UI y parámetros visuales | snapshots, settings, profiler, safe area y estado de interacción |
| `GameSceneMarker`, `H2GreyboxRuntime`, `GreyboxDebugGizmos` | 1 / 1 / 1 | marker y opciones de gizmos | datos editor/runtime internos |

Las referencias a UI, arte, assets, capas, transforms de respawn y parámetros de
tuning son configuración authored. Los campos runtime de la matriz anterior
se mantienen privados/no serializados y se resuelven por componente, tag o
runtime de escena.

## Campos runtime corregidos

Se corrigieron en una sola pasada los siguientes campos; el guard mantiene la
lista explícita para evitar regresiones:

```text
H3CinemachineFollowTarget.target
H3PlayerController.inputReader
H4PlayerCombatController.inputReader, attacker, health
H4BPlayerAbilityController.inputReader, combatController, health, feedback
MordeluzController.target, health, attacker
H11EnemyController.target, health, attacker
H11EnemyEventBridge.enemy, worldRuntime
H11EnemyRespawnPool.members
H5CombatEventBridge.runtime
H5MissionHud.runtime, nara, player, inputReader
H5NaraController.runtime
H5PlayerMissionController.inputReader, runtime, nara
H11NpcController.worldRuntime
H11PlayerInteractionController.inputReader
H6ProgressionRuntime.missionRuntime, playerController
H7AudioFeedback.player
H11RpgHud.worldRuntime, interactionController, alphaRuntime
Alpha09Hud.runtime
Alpha09Checkpoint.runtime
Alpha09ZoneArea.runtime
Alpha09WorldRuntime.worldRuntime
H11WorldRuntime.legacyMissionRuntime
H11ZoneTrigger.worldRuntime
```

`H11EnemyRespawnPool` reconstruye sus miembros con
`FindObjectsByType<H11EnemyController>`; las demás referencias usan
`GetComponent`, tag o `FindFirstObjectByType` en su ciclo de inicialización.

## Serialization Guard

`Assets/Editor/AndroidSerializationGuard.cs` se integra en
`Alpha09WorldBuilder.Build` y `Alpha09WorldBuilder.Validate`. Falla si detecta:

- managed references o marcadores de managed references en el YAML;
- campos runtime de la lista explícita que vuelven a ser serializables;
- Missing Scripts o referencias a componentes desaparecidos;
- componentes custom duplicados en un mismo GameObject;
- propiedades `SerializedPropertyType.ManagedReference` no visibles en el YAML.

Resultado final del guard:

```text
gameObjects=334
monoBehaviours=230
runtimeFields=41
managedReferences=0
missingScripts=0
duplicateComponents=0
```

## Reproducibilidad

Se eliminó `Library/` y `Temp/` con Unity cerrado y se permitió la reimportación
completa en Unity `6000.3.20f1`. Se ejecutaron dos ciclos `Build → Validate` y
un `Validate` adicional después de cerrar y volver a abrir Unity. Los tres
validadores pasaron. El SHA-256 de `VerticalSlice.unity` antes y después del
último `Validate` fue idéntico:

```text
d1d9592960bdd44a0926da2eb0d208c2530a949dcf2c3d1a12378a2a5aadccb1
```

No se realizó prueba física ni se usó ADB en esta entrega.
