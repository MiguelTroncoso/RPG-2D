# Lumbre de Nácar — Alpha 1.0

## Alcance

Alpha 1.0 reconstruye el juego offline como una experiencia RPG isométrica
continua. El objetivo de esta rama es que el jugador pueda iniciar una partida,
seleccionar una clase, recorrer regiones conectadas, hablar con NPC, aceptar y
completar misiones, combatir, recoger recompensas, usar inventario/equipo,
comerciar, fabricar y continuar desde un guardado local.

Rama: `codex/alpha-1.0-production-rebuild`  
Versión: `v1.0.0 Alpha`  
Unity: `6000.3.20f1`

## Contenido generado

| Área | Cantidad |
| --- | ---: |
| Escenas de menú/selección | 2 |
| Escenas de mundo y mazmorra | 15 |
| Objetos ScriptableObject | 150 |
| Misiones principales | 30 |
| Misiones secundarias | 40 |
| Misiones repetibles | 20 |
| NPC | 30 |
| Enemigos y jefes | 33 |
| Tablas de loot | 33 |
| Recetas | 30 |
| Prefabs reutilizables | 11 |

## Sistemas visibles

- Menú principal, continuar/nueva partida y selección de Guardian, Ranger,
  Arcanist o Stalker.
- Bastión, bosque, camino, pantano, minas, cuevas, cementerio, puerto, ciudad,
  fortaleza, arena y mazmorras conectados mediante portales.
- Combate y habilidades existentes H3–H10, enemigos con estadísticas y tablas
  de loot configurables, jefes y barra de jefe.
- Diálogo por proximidad, marcadores de misión, objetivos de hablar, derrotar,
  recoger y visitar.
- Inventario de 24 espacios, seis ranuras de equipamiento, oro, compra/venta,
  crafting y guardado JSON local.
- HUD de estado, misión, jefe, inventario, mapa, joystick y acciones táctiles
  preparado para landscape y safe area.

## Validación

`AlphaOneBuilder.Build` y `AlphaOneBuilder.Validate` pasaron con código 0.
EditMode terminó en 58/58 y PlayMode en 53/53, sin fallos ni pruebas
ignoradas. El pipeline generó una APK ARM64/OpenGLES3 de desarrollo de
79,387,101 bytes con SHA-256
`ae40fcd794a9e5270f19dfef18de24573d4216676c22d537dd8aba03f8941891`.

No se realizó instalación ni validación física Android en esta entrega. Los
warnings no bloqueantes de licencia y `build-server` quedaron registrados en
los logs de Unity, pero no afectaron el XML ni el código de salida de las
pruebas.

## Seguridad y serialización

Las escenas persisten configuración. Los estados de runtime se reconstruyen en
`Awake`, `OnEnable` o `Start` y el estado de partida se guarda como DTO JSON
local. `AndroidSerializationGuard` se ejecuta desde el builder y valida
managed references, Missing Scripts, duplicados y campos runtime prohibidos.

## Decisión

La rama queda lista para revisión técnica y prueba física. No se modifica
`main`, no se sube la APK y no se presenta esta entrega como una prueba Android
física aprobada.
