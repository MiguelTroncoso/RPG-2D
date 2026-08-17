# Alpha 1.0 — World Design

## Estructura

El mundo de Astreva está organizado como regiones conectadas por portales. Cada
escena tiene una identidad estable, un punto de entrada y un checkpoint local.
Las zonas son deliberadamente mayores que una pantalla para que cámara,
colisiones y navegación se validen en un recorrido real.

| Región | Escena | Función |
| --- | --- | --- |
| Bastión | `World_Bastion` | Inicio, comerciantes y tutorial de recorrido |
| Bosque | `World_Forest` | Caza y recursos básicos |
| Bosque profundo | `World_DeepForest` | Enemigos avanzados y misiones laterales |
| Camino | `World_Road` | Conector y patrullas |
| Pantano | `World_Swamp` | Recursos y criaturas venenosas |
| Minas | `World_Mines` | Materiales, gólems y acceso subterráneo |
| Cuevas | `World_Caves` | Combate cerrado y recompensas |
| Cementerio | `World_Cemetery` | Enemigos de riesgo y acceso a mazmorra |
| Puerto | `World_Port` | Comercio y salida marítima |
| Ciudad principal | `World_MainCity` | Servicios y misiones |
| Fortaleza | `World_Fortress` | Zona militar y preparación de jefes |
| Arena | `World_Arena` | Espacio de combate controlado |
| Profundidades Resonantes | `Dungeon_ResonantDepths` | Mazmorra de resonancia |
| Cripta Olvidada | `Dungeon_ForgottenCrypt` | Mazmorra de enemigos no muertos |
| Templo de Nácar | `Dungeon_NacreTemple` | Cierre de la ruta Alpha |

## Contrato de escena

Cada escena Alpha contiene un Grid isométrico con Tilemaps de suelo y
obstáculos, colliders compuestos, spawn/checkpoint, composición de mundo, HUD,
event system, NPC, enemigos, recursos y portales según la especificación de la
zona. `AlphaOneWorldSceneBuilder` es idempotente y vuelve a crear la escena a
partir de configuración.

## Navegación y cámara

El jugador se mueve mediante intención, Rigidbody2D y colisiones del tilemap.
Cinemachine sigue al jugador y limita la vista al área de la escena. Los
portales actualizan la sesión y cargan la siguiente escena; el checkpoint
selecciona el punto de entrada sin persistir objetos runtime en YAML.

## Dirección visual

El arte base usa piedra, cobre, brasas, perla, vegetación y cristales como
familia cromática. Los tiles y props se generan como sprites pixel-fantasy
originales con filtro point; los actores usan siluetas y colores de clase para
mantener legibilidad en Android. Es una base coherente de Alpha, no el arte
final de producción.
