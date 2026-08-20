# Lumbre de Nácar — Roadmap por hitos verificables

## Alpha 1.0 — pase visual de mundo

La reconstrucción visual se ejecuta en la rama `codex/alpha-1.0-visual-world-rebuild`. El objetivo es hacer legible la demo existente sin añadir sistemas. La causa del mundo negro fue una importación `Multiple` sin slices; el Builder ahora fuerza sprites `Single` y regenera tiles/actores. Se incluyen menú, selección de cuatro clases, Bastión, bosque, bosque profundo, HUD, inventario, diálogo, minimapa y landmarks.

Salida técnica: Build/Validate dos veces con código 0, EditMode 60/60 y PlayMode 55/55. La APK Android ARM64/OpenGLES3 se generó como `Builds/Android/LumbreDeNacar-v1.0.1-Alpha.apk` (79,498,405 bytes, SHA-256 `b5c92b15724a0aba47a096131918de111d8aeea947c838edcfc0dea95c550772`). La prueba física Android queda pendiente y no se inicia un hito posterior.

> Versión: 2.4 · Estado: Alpha 0.9.2 con serialización endurecida, listo para revisión física del propietario · Fecha: 2026-08-16

Este roadmap separa la primera demo de la producción online. Cada hito tiene un resultado pequeño y un criterio de salida. H0 y el vertical slice reducido están aprobados; H1 está autorizado con Unity 6.3 LTS, Input System multiplataforma y Cinemachine.

## Regla de trabajo

Un hito no se considera terminado porque exista una escena o una clase. Debe poder demostrarse con una acción reproducible, una prueba o una medición. Si un hito falla, se corrige antes de añadir contenido.

## Primera demo offline

| Hito | Resultado | Complejidad | Dependencia |
| --- | --- | --- | --- |
| H0 — Aprobación de alcance | Vertical slice, dispositivo y criterios aceptados | Baja | Ninguna |
| H1 — Arranque técnico | Proyecto Unity fijado, estructura modular y escena vacía | Baja | H0 |
| H2 — Greybox isométrico | Plaza, sendero, cueva, grid, cámara y colisiones | Media | H1 |
| H3 — Control del jugador | Joystick Android, movimiento lógico y respawn | Media | H2 |
| H4 — Combat Prototype | Ataque básico, vida, daño, cooldown, IA y muerte | Alta | H3 |
| H4B — Habilidades y élite | Calor, defensa, área, telegraph y Mordeluz Resonante | Media | H4 |
| H5 — Misión y recompensa | NPC, misión, loot fijo, inventario y equipamiento | Media | H4B |
| H6 — Progresión y guardado | Nivel 1→2, save versionado y restauración | Media | H5 |
| H7 — Arte base y pulido | Arte original base, animaciones, VFX, audio, HUD y cámara | Media | H6 |
| H8 — Optimización, UX y preparación | Pausa, opciones, configuración local, HUD refinado y perfilado QA | Media | H7 |
| H8.1 — Arranque Android | Diagnóstico y corrección de pantalla negra; APK debug y checklist físico | Alta | H8 |
| H9 — Vertical Slice Polish | Cámara, UX móvil, HUD, menús y preparación Android | Media | H8.1 |
| H9.1 — Validación física y regresiones | Tests completos, APK, dispositivo Android, capturas y métricas | Alta | H9 |
| H9.2 — Corrección de layout Android | Safe area, viewport, HUD, joystick, prompts y spawns | Media | H9.1 |
| H10 — Control, locomoción y combate táctil | Input unificado, movimiento 8-direcciones, acciones táctiles y regresiones | Alta | H9.2 |
| H10.3 — Locomoción corporal y combate visible | Rig corporal, ataque por fases y reacción de golpe | Media | H10 |

## Alpha 0.9 — Primer ciclo RPG offline

### Alpha 0.9.2 — Hardening de carga Android

Se aisló el estado runtime de la configuración serializada de `VerticalSlice`.
`AndroidSerializationGuard` bloquea managed references, campos runtime
persistidos, Missing Scripts y componentes duplicados antes de generar la APK.
La escena fue regenerada desde una `Library` limpia; Build/Validate es
reproducible y las regresiones pasan 56/56 EditMode y 51/51 PlayMode. La APK
`Builds/Android/LumbreDeNacar-v0.9.2-Alpha.apk` queda lista para prueba física;
no se inicia Alpha 1.0.

**Objetivo:** convertir el vertical slice en un pequeño ciclo RPG local,
configurable y auditable sin introducir backend ni multiplayer.

**Entregables:** NPC reutilizables, múltiples misiones, enemigos y respawn,
zonas y checkpoints, objetos y equipamiento ampliados, loot, crafting, oro,
comercio, recompensas y persistencia local schema v3.

**Criterio de salida:** el builder crea el contenido sin duplicados, la escena
carga con 14 o más NPC/enemigos/zonas, existen 100 objetos y 100 misiones, el
jugador puede recorrer zonas, interactuar, combatir, recoger, fabricar,
equipar, comerciar y guardar localmente; EditMode y PlayMode permanecen verdes.

**Resultado técnico (2026-08-16):** Alpha09WorldBuilder completó dos ciclos
Build → Validate con `NPC=15`, `Enemy=20`, `MiniBoss=4`, `Boss=6`, `Zones=19` y
`Checkpoints=6`. EditMode pasó 56/56 y PlayMode 51/51. La APK ARM64/OpenGLES3
`Builds/Android/LumbreDeNacar-v0.9.1-Alpha.apk` tiene 78,479,625 bytes y SHA-256
`bb9f0148f535d41ea67f63ee8d2ec3a4ff62525df17bf607e284690c85af71b9`. Queda lista
para prueba física; no se usa ADB y no se inicia Alpha 1.0.

### H0 — Aprobación de alcance

**Entregables:** `GDD_DRAFT.md`, `CRITICAL_REVIEW.md`, `DECISIONS.md`, dispositivo Android de referencia y definición de “demo aprobada”.

**Criterio de salida:** aprobación explícita del vertical slice reducido. Hasta entonces no se crea Unity ni código.

### H1 — Arranque técnico

**Entregables:** proyecto Unity 6.3 LTS, escenas mínimas, assemblies o módulos, configuración Android horizontal, Input System preparado para touch/teclado/mouse/gamepad, Cinemachine, carpeta de tests y contrato inicial de `IGameSession`.

**Criterio de salida:** el proyecto abre en la LTS resuelta, importa Input System/Cinemachine sin errores, las escenas Bootstrap y VerticalSlice cargan, el proyecto compila en batchmode, existe al menos un EditMode test y la configuración Android queda documentada. No hay sistemas H2.

**Resultado:** completado. Unity 6000.3.20f1 abre el proyecto; Bootstrap y VerticalSlice contienen la integración oficial de Cinemachine; Input System 1.19.0 y Test Framework 1.6.0 se resolvieron; la compilación batchmode terminó con código 0 y los 2 EditMode tests pasaron. El proyecto queda detenido antes de H2 a la espera de una nueva aprobación.

### H2 — Greybox isométrico

**Entregables:** una escena única con tres zonas, grid lógico, cámara horizontal, celdas transitables/bloqueadas y un punto de respawn.

**Criterio de salida:** la escena contiene plaza, sendero y cueva en geometría greybox agregada; el grid lógico conecta plaza y cueva evitando obstáculos; existen colisiones 2D; Cinemachine mantiene la cámara; no hay arte final ni sistemas de H3+.

**Resultado:** completado. `GreyboxLayout`, `WalkabilityGrid` y `GridPathfinder` viven en `Game.Domain`; `VerticalSlice.unity` usa tres meshes de zona, cuatro límites, seis colliders de celdas bloqueadas y una línea de preview de navegación. La compilación batchmode terminó con código 0 y los 4 EditMode tests pasaron. La medición de FPS/temperatura real queda para H9.

### H3 — Control del jugador

**Entregables:** Layers oficiales, Gizmos de depuración, joystick virtual Android, teclado para QA, movimiento basado en intención, colisiones 2D, seguimiento con Cinemachine y respawn local.

**Criterio de salida:** el avatar puede recorrer la ruta plaza → sendero → cueva y regresar a la plaza sin atravesar obstáculos ni quedar atrapado; el teclado se mantiene como entrada de QA y el joystick usa el mismo contrato de intención.

**Resultado:** completado. `MovementIntent` permanece en `Game.Domain`; el cliente adapta joystick/teclado a esa intención y `H3PlayerController` aplica el desplazamiento mediante `Rigidbody2D`. La escena contiene las Layers `WorldGround`, `WorldObstacle`, `Player`, `PlayerRespawn`, `NavigationDebug` y `PlayerUI`, además de Gizmos para grid, obstáculos, ruta BFS y respawn. La prueba PlayMode inyecta un gamepad virtual, recorre plaza → cueva → plaza y pasó; los 7 tests EditMode también pasaron.

### H4 — Combat Prototype

**Entregables:** Mordeluz, interfaces `IDamageable`, `IAttacker`, `ITargetable` e `IHealth`, ataque básico, vida, daño, cooldown, IA `Idle → Detect → Follow → Attack → Return`, muerte y feedback visual/sonoro provisional.

**Criterio de salida:** Mordeluz detecta al jugador, lo sigue dentro de su leash, ataca con cooldown, recibe daño, muere y deja de atacar; el jugador puede derrotarlo con ataques básicos y las pruebas automáticas permanecen en verde.

**Resultado:** completado. Los modelos de salud, daño, ataque y máquina de estados viven en `Game.Domain/Combat`; los adaptadores Unity viven en `Game.Client/Combat`. `VerticalSlice.unity` contiene un único Mordeluz y un botón móvil `ATK`. EditMode pasó 10/10; PlayMode pasó 2/2, incluyendo regresión del recorrido H3 y combate completo. No se añadieron habilidades adicionales ni sistemas de progresión.

### H4B — Habilidades y variante élite

**Entregables:** recurso Calor, defensa breve con reducción de daño, golpe de área con coste/radio/cooldown, `MordeluzResonanteController` reutilizando la base común, onda con anticipación visual y zona de peligro, feedback provisional y pruebas EditMode/PlayMode.

**Criterio de salida:** el jugador puede activar defensa y área respetando recurso, duración y cooldown; puede derrotar tres Mordeluz comunes y vencer al Resonante después de leer y sobrevivir a su telegraph; las reglas permanecen fuera de `MonoBehaviour` y todos los tests pasan.

**Resultado:** completado. `HeatResourceModel`, `DefenseAbilityModel`, `AreaAttackAbilityModel` y `ResonantWaveAttackModel` reciben `ICombatTimeSource`; `MordeluzResonanteController` reutiliza la máquina de estados, movimiento, colisiones y muerte de `MordeluzController`. EditMode pasó 14/14 y PlayMode 3/3. No se añadieron NPC, misión, inventario, loot, progresión, guardado, economía, networking ni arte final.

### H5 — Misión y recompensa

**Entregables:** Nara Velaquieta con interacción por proximidad; misión de derrotar tres Mordeluz y un Mordeluz Resonante; estados `Available → Active → ReadyToTurnIn → Completed`; progreso por eventos de dominio; recompensa fija; inventario de seis espacios; una ranura de equipamiento; HUD provisional y pruebas EditMode/PlayMode.

**Criterio de salida:** el jugador acepta la misión con Nara, derrota los tres Mordeluz y el Resonante, vuelve dentro del rango, recibe exactamente una recompensa, la ve en el inventario de seis espacios y la equipa en la ranura de reliquia. Una segunda interacción no duplica el objeto.

**Resultado:** completado. `DomainEventBus`, `H5MissionModel`, `InventoryModel` y `EquipmentModel` mantienen las reglas fuera de `MonoBehaviour`; los puentes de combate publican derrotas y la UI solo presenta el estado. La escena contiene Nara, botones `HABLAR`/`EQUIP`, HUD provisional y recompensa fija `Fragmento de Resonancia`. EditMode pasó 17/17 y PlayMode 4/4, incluyendo las regresiones H3, H4 y H4B. No se añadieron XP, niveles, guardado, crafting, tienda, economía, drops aleatorios, networking ni arte final.

### H6 — Progresión y guardado

**Entregables:** XP en dominio puro; nivel inicial 1 y máximo 2; XP por tres fuentes; eventos de XP y subida de nivel; HUD provisional; `ISaveRepository`; repositorio JSON versionado en `Game.Infrastructure.Local`; escritura temporal con reemplazo; carga automática, fallback para archivo inexistente/corrupto/incompatible, reset QA y restauración de misión, progreso, XP, nivel, inventario, equipamiento y posición segura.

**Criterio de salida:** completar el recorrido normal concede exactamente 100 XP y alcanza nivel 2; guardar, recargar la escena y restaurar recupera misión, progreso, XP, nivel, inventario, equipamiento y posición; enemigos reaparecidos no generan XP/progreso/recompensa duplicados.

**Resultado:** completado. `ExperienceModel` y `H6ProgressionModel` permanecen en `Game.Domain`; los DTOs no contienen referencias Unity; `ISaveRepository` vive en `Game.Application` y `JsonFileSaveRepository` en `Game.Infrastructure.Local`. La escena incorpora runtime y HUD provisional de nivel/XP. EditMode pasó 23/23 y PlayMode 5/5, incluyendo H3, H4, H4B, H5 y recarga real de H6. No se añadieron tienda, economía, monedas, crafting, profesiones, más niveles, nube, cuentas, networking, multiplayer ni arte final.

### H7 — Arte base, animaciones, audio y pulido

**Entregables:** arte base original del avatar, Nara, Mordeluz, Mordeluz Resonante y mundo; controladores Animator; animaciones de reposo, movimiento, ataque, daño, muerte, defensa, área y telegraph; VFX con pool; feedback de audio procedural, ambientes por zona, HUD provisional de vida/Calor/XP/misión/inventario/equipamiento; indicadores de Nara; cámara Cinemachine con shake y zoom de subida de nivel.

**Criterio de salida:** el recorrido completo usa el arte base sin Quads de greybox visibles; cada entidad tiene una silueta y estados animados legibles; ataque, daño, muerte, defensa, área, recompensa, equipamiento, nivel y telegraph producen feedback visual/sonoro; el pool respeta un presupuesto fijo; el HUD se lee en horizontal; el recorrido no cambia sus reglas de H3–H6.

**Resultado:** completado. `H7PresentationBuilder` reconstruye la presentación de forma idempotente, importa assets originales con transparencia y compresión móvil, configura seis controladores Animator, sustituye los visuales greybox, oculta solo la geometría de presentación anterior, mantiene colliders/grid/nav y agrega `H7PresentationRuntime`, `H7VfxPool`, audio por zonas, HUD y pulido de cámara. EditMode pasó 23/23 y PlayMode 6/6, incluyendo la regresión H3–H6 y la recarga de persistencia con la capa H7 presente. No se añadieron sistemas de gameplay, economía, VIP, networking ni arte final de producción.

### H8 — Optimización, UX y preparación del vertical slice

**Entregables:** optimización de sprites, Canvas, Animator, VFX y audio; HUD de estado legible; pausa y opciones; configuración local separada del save de partida; tooltips; overlay de FPS/frame time/memoria/GC/draw calls/CPU-GPU disponible para QA; builder idempotente y build Android de desarrollo reproducible.

**Criterio de salida:** el vertical slice conserva las reglas H3–H7, el jugador puede pausar, continuar, cambiar opciones, volver al juego y salir; música, FX, vibración, FPS, debug y calidad se guardan como configuración local; el HUD y los tooltips están configurados; el builder y las suites EditMode/PlayMode terminan en verde; no quedan errores críticos del proyecto. El build Android se genera correctamente. Las métricas de FPS sostenidos, temperatura y batería en un teléfono físico quedan explícitamente para H9 porque no había dispositivo conectado durante H8.

**Resultado:** completado. `H8OptimizationBuilder` aplica configuración de Canvas, texturas, Animator, VSync y presentación; `H8PauseController` ofrece pausa, opciones, versión visible, calidad y salida; `H8LocalSettings` persiste preferencias con `PlayerPrefs` sin tocar el save de H6; `H8PerformanceOverlay` expone métricas de QA mediante `ProfilerRecorder`; `H8Tooltip` añade ayuda contextual. El builder se ejecutó dos veces de forma idempotente, EditMode pasó 23/23, PlayMode pasó 7/7 y el APK de desarrollo Android se generó en `/tmp/lumbre-h8-android.apk`. No se añadieron sistemas de gameplay ni backend.

### H8.1 — Diagnóstico y corrección de pantalla negra Android

**Entregables:** causa raíz reproducible, loader Bootstrap → VerticalSlice, validación de Build Settings, trazas de arranque, fallback de cámara, settings/overlay no bloqueantes, APK debug ARM64/OpenGLES3 y checklist de hardware.

**Criterio de salida:** el APK debe mostrar VerticalSlice, jugador, cámara, HUD y controles después del splash en cinco arranques físicos: instalación limpia, segundo arranque, con save, después de minimizar y después de forzar cierre. La corrección no debe introducir gameplay nuevo.

**Resultado parcial:** la causa raíz quedó confirmada y corregida: Bootstrap era la escena 0 sin ningún cargador runtime. Builder, EditMode 23/23, PlayMode 8/8 y el APK `/tmp/lumbre-h8-1-black-screen-debug.apk` están verificados. No hay dispositivo ADB conectado, por lo que la instalación, logcat y los cinco arranques físicos siguen pendientes como puerta de aceptación Android de H9.

### H9 — Vertical Slice Polish

**Entregables:** cámara Cinemachine pulida con límites, safe area de `PlayerUI`, controles móviles reespaciados, HUD compacto, menús adaptables, feedback de selección y builder idempotente. La prueba física debe aportar las capturas Android y las métricas de FPS/memoria del dispositivo de referencia.

**Criterio de salida:** el slice conserva las reglas H3–H8, el avatar completa el recorrido sin zonas negras, la UI respeta safe area en relaciones horizontales objetivo, cámara/controles/HUD/menús pasan sus pruebas y el APK Android compila. La aceptación física de FPS, memoria, temperatura y batería requiere hardware conectado; no se declara cerrada sin esa evidencia.

**Resultado:** pulido de presentación implementado en v0.8.1 Alpha. El builder y `Validate` pasaron dos ejecuciones cada uno; EditMode pasó 23/23 y PlayMode 9/9. El APK ARM64/OpenGLES3 se generó correctamente y posteriormente fue instalado manualmente para la validación física documental.

### H9.1 — Validación física, regresiones y cierre condicionado

**Entregables:** XML verificables de EditMode/PlayMode, dos ciclos Build/Validate, APK ARM64/OpenGLES3, instalación limpia, arranques, recorrido, capturas Android y métricas preliminares.

**Criterio de salida:** todas las suites pasan, el APK instala y arranca en un teléfono físico, la UI respeta safe area, no hay zonas negras graves, los controles son utilizables y se registran capturas/métricas reales.

**Resultado histórico:** inicialmente BLOQUEADO por falta de dispositivo ADB. El estado se actualiza con la evidencia manual incorporada en H9.2; el perfilado ADB, logcat y Unity Profiler permanece pendiente.

### H9.2 — Corrección de layout Android

**Entregables:** controles superiores dentro de safe area, viewport completo sin franja inferior, HUD inicializado de forma determinista, joystick visual reducido sin perder área táctil, paneles compactos, prompts táctiles y validación de spawns.

**Criterio de salida:** Build/Validate es idempotente; la matriz 1920×1080, 2400×1080, 2340×1080, 2560×1080 y 1280×720 conserva cámara y UI dentro de los límites; EditMode y PlayMode pasan; el APK ARM64/OpenGLES3 compila; la validación visual física queda documentada.

**Resultado:** correcciones implementadas y verificadas automáticamente con dos ciclos Build → Validate, EditMode 23/23, PlayMode 11/11 y APK ARM64/OpenGLES3 generado en `Builds/Android/LumbreDeNacar-v0.8.1-H9.2.apk`. El APK fue instalado manualmente y seis capturas físicas confirman safe area, HUD, cámara y controles. H9 queda **APROBADO CON OBSERVACIONES**; ADB, logcat y Unity Profiler siguen pendientes. No se cambia gameplay, versión ni se inicia H10.

### H10 — Control del jugador, locomoción y combate táctil

**Entregables:** locomoción 8-direcciones basada en intención; aceleración, desaceleración, dead zone, respuesta analógica y normalización diagonal en dominio; dirección estable; ATK/DEF/AOE/interacción/equipamiento conectados a touch, teclado y gamepad; frontera de estado para pausa/muerte; builder idempotente; pruebas EditMode/PlayMode; APK Android reproducible y documentación de validación.

**Criterio de salida:** el jugador se desplaza en las cuatro direcciones y diagonales sin superar la velocidad máxima, se detiene de forma predecible, conserva la dirección de mirada, respeta colisiones y puede volver al respawn; una pulsación táctil produce una sola acción; ATK causa daño, DEF reduce daño durante su ventana, AOE respeta Calor/radio/cooldown, pausa bloquea acciones y reanudar las restaura; Bootstrap, safe area, interacción, equipamiento y regresiones H3–H9 permanecen en verde.

**Resultado técnico:** `H10PlayerControlBuilder` se ejecutó de forma idempotente y `Validate` terminó con código 0. EditMode pasó 27/27 y PlayMode 35/35. El APK `Builds/Android/LumbreDeNacar-v0.8.1-H10.apk` se generó con ARM64/OpenGLES3 y Development/Debug/Profiler. La validación física Android, instalación, logcat, Profiler y métricas de hardware siguen pendientes; H10 queda **IMPLEMENTADO CON OBSERVACIONES**. Se mantiene v0.8.1 Alpha y no se inicia H11.

### H10.3 — Locomoción corporal y combate visible

**Entregables:** rig corporal 2D de siete piezas; locomoción ligada a distancia; ataque visible por fases con impacto único; reacción visible del Mordeluz; builder idempotente; suites EditMode/PlayMode y APK ARM64 de desarrollo.

**Criterio de salida técnico:** el cuerpo diferencia idle y walk sin deslizamiento visual; el ataque recorre sus fases y aplica daño solo en el impacto; Mordeluz entra en stagger y recibe knockback acotado; Build → Validate converge en dos ciclos; las regresiones permanecen en verde; el APK se genera con la configuración Android solicitada.

**Resultado técnico actualizado (2026-08-15):** Unity 6000.3.20f1 compiló sin errores del proyecto. Dos ciclos finales Build → Validate terminaron con código 0 y sin duplicaciones. EditMode pasó 46/46 y PlayMode 46/46. La causa raíz quedó demostrada en el campo serializado `facingFlipThreshold` de `H103BodyRigView`, junto con una `Library` obsoleta que conservaba TypeDB duplicado; el campo se volvió constante y la caché se regeneró. El APK `Builds/Android/LumbreDeNacar-v0.8.1-H10.3.apk` tiene 77,867,305 bytes y SHA-256 `aaecff7b13a4d8e0b4cc74d7b79b05a0665a19573ee22ed164ffd88046bbd6a0`; usa ARM64, OpenGLES3, landscape, Development Build y Allow Debugging. Tres arranques físicos y cinco minutos de estabilidad fueron correctos. La inyección ADB de toques fue bloqueada por Android 16, por lo que ATK/DEF/AOE quedan pendientes de comprobación manual.

**Estado:** **CANDIDATO A APROBACIÓN CON OBSERVACIONES**, no aprobado todavía. El crash de arranque está corregido y demostrado en hardware; la comprobación manual de ATK/DEF/AOE y la revisión técnica siguen pendientes. No se inicia H11 y se mantiene v0.8.1 Alpha.

### Cierre H10 — Gameplay polish final

**Objetivo:** cerrar H10 con una única iteración de sensación y estabilidad sin
crear H10.4 ni añadir sistemas nuevos.

**Resultado:** completado. La locomoción conserva aceleración y desaceleración
progresivas, el cuerpo diferencia idle/walk, el ataque tiene anticipación,
swing, impacto y reacción enemiga legibles, y la cámara/HUD/audio/feedback
reciben ajustes puntuales. Se eliminaron allocations evitables del ataque, del
feedback de habilidades y del HUD sin cambiar contratos de dominio ni reglas
de gameplay. La arquitectura queda lista para futuras extensiones de H11 sin
implementarlas.

**Validación:** dos ciclos `H103BodyCombatBuilder.Build` → `Validate` con código
0; EditMode 46/46; PlayMode 46/46; APK ARM64/OpenGLES3 de desarrollo generado
con caché limpio; instalación y dos arranques físicos correctos en Redmi
24090RA29G con Android 16. El proceso llegó a `VerticalSlice`, mantuvo jugador,
cámara y HUD activos y no registró crash nativo. La captura física confirma
safe area, HUD y controles visibles. `adb shell input tap` fue rechazado por
`INJECT_EVENTS`, así que ATK/DEF/AOE requieren comprobación manual y quedan
como observación de validación, no como fallo del código.

**Estado:** **H10 FINALIZADO CON OBSERVACIONES.** H10 queda bloqueado para nuevo
trabajo salvo bugs críticos. H11 no se inicia y se mantiene `v0.8.1 Alpha`.

## Sprint 2 — Mundo, inventario y economía

### H11 — Mundo vivo

**Entregables:** seis NPC reutilizables, múltiples misiones activas con cuatro
tipos de objetivo, Lobo/Gólem/Guardián de las minas, pool de respawn configurable
y cinco zonas nuevas.

**Resultado técnico:** implementado en `Game.Domain`, `Game.Client` y
`Assets/Game/Config/Sprint2`. `Sprint2WorldBuilder.Build` → `Validate` pasó dos
ciclos sin duplicaciones. EditMode pasó 52/52 y PlayMode 48/48. La presentación
es provisional y falta revisar en hardware cada interacción táctil.

### H12 — Inventario RPG

**Entregables:** objetos ScriptableObject, categorías, rarezas, stacks,
descripciones, loot configurable, 24 espacios y seis slots de equipamiento.

**Resultado técnico:** implementado con migración de `SaveGameData` v1 → v2.
La escena muestra inventario, rareza, descripción y equipa objetos mediante el
HUD. No se añaden crafting ni sistemas online.

### H13 — Economía

**Entregables:** oro, HUD de saldo, comerciante, compra/venta, recompensas de
misión en XP/oro/objeto y persistencia local compatible.

**Resultado técnico:** implementado con `GoldWalletModel`, eventos de dominio y
la integración existente de H6. La economía es local y de demostración; no
incluye mercado entre jugadores, monetización ni backend.

### Validación Sprint 2

La validación local final registra EditMode 52/52, PlayMode 48/48, dos ciclos
del builder y un APK Android ARM64/OpenGLES3. El APK final tiene 78,453,853 bytes
y SHA-256 `6d3a47d9b505a318c2ec26d28f95fbf59db5241268d996605286043ea8e0c28b`.
El Redmi `24090RA29G`, Android 16, instala y arranca el APK sin crash; el
logcat confirma Bootstrap, VerticalSlice, jugador, cámara y HUD. La revisión
física completa de NPC, misiones, loot, inventario, comerciante y guardado queda
como observación antes de declarar el sprint aprobado.

La causa raíz del crash anterior fue un `MonoScript` embebido de
`H11EnemyEventBridge` en `VerticalSlice.unity`, con referencias locales sin GUID.
El puente ahora vive en un archivo independiente y la auditoría final de la
escena no detecta scripts embebidos ni IDs locales sin resolver.

## Puerta posterior a la demo

Solo después de H10 se decide si vale la pena invertir en online. La primera prueba online deberá ser un spike separado y pequeño:

1. Contratos de comando/evento y `RemoteSession`.
2. Servidor autoritativo con una escena y pocos jugadores.
3. Movimiento validado y snapshots.
4. Combate contra un enemigo.
5. Persistencia de una recompensa fija.
6. Reconexión, rate limits y auditoría mínima.

No se construyen clanes, mercado, monetización, temporadas ni web antes de que este spike pruebe que la autoridad y la persistencia funcionan.

## Producción posterior, aún no aprobada

- **Slice online:** cuentas de prueba, movimiento, combate y persistencia con pocos jugadores.
- **MVP online:** una ciudad, una zona PvE, una mazmorra corta, cinco criaturas y cinco misiones.
- **Beta Android:** seguridad, compatibilidad, soporte, telemetría consentida, actualización y pruebas de carga.
- **Portal oficial:** estado, noticias, guías, biblioteca/wiki y mapa interactivo.
- **Lanzamiento gradual:** AAB firmado fuera del repositorio, pruebas cerradas/abiertas, operación y rollback.

Cada etapa posterior requiere una nueva revisión de alcance. No es un compromiso de construir todos los sistemas de la visión inicial.

## Prioridad de recorte

1. Control y cámara.
2. Combate y feedback.
3. Misión, recompensa y guardado.
4. Legibilidad móvil y rendimiento.
5. Arte y audio.
6. Cualquier sistema adicional.

## Alpha 1.0 — reconstrucción completa offline

**Rama:** `codex/alpha-1.0-production-rebuild`

**Objetivo:** convertir el conjunto H3–H13 en un recorrido offline continuo y
reproducible, con presentación original base y contenido suficiente para una
revisión de Alpha.

**Resultado verificable:** 17 escenas construidas, 150 objetos, 90 misiones,
30 NPC, 33 definiciones de enemigos/jefes, 33 tablas de loot, 30 recetas y 11
prefabs reutilizables. Las escenas incluyen menú, selección, bastión, bosque,
camino, pantano, minas, cuevas, cementerio, puerto, ciudad, fortaleza, arena y
dos mazmorras adicionales.

**Validación:** `AlphaOneBuilder.Build` y `Validate` completados; EditMode
58/58 y PlayMode 53/53. APK ARM64/OpenGLES3 de desarrollo generada con
79,387,101 bytes y SHA-256
`ae40fcd794a9e5270f19dfef18de24573d4216676c22d537dd8aba03f8941891`.

**Estado:** listo para revisión técnica y prueba física. No se declara
validación Android física, no se inicia networking y no se altera `main`.
