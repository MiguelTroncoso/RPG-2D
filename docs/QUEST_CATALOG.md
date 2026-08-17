# Alpha 1.0 — Quest Catalog

## Distribución

| Tipo | Cantidad | Uso |
| --- | ---: | --- |
| Principales | 30 | Ruta de campaña y avance entre regiones |
| Secundarias | 40 | Exploración, combate y recolección |
| Repetibles | 20 | Actividades de retorno y recursos |
| Total | 90 | Catálogo local de Alpha |

## Objetivos

Las definiciones reutilizan objetivos de hablar con un NPC, derrotar enemigos,
recoger objetos y visitar zonas. El progreso se consume mediante el registro de
misiones y eventos de dominio; no se actualiza desde el texto del HUD.

Las misiones principales conservan IDs y prerrequisitos para que la campaña
pueda crecer sin renombrar datos existentes. Nara mantiene el rol de entrada
del jugador, mientras los demás NPC reutilizan el mismo contrato de diálogo y
entrega.

## Recompensas

Las recompensas de Alpha pueden incluir XP, oro y objetos configurados. La
entrega se valida contra el estado de misión y el inventario, y el guardado
local se actualiza después de una operación exitosa.

## Límite de Alpha

La cantidad de definiciones está cubierta por builder y tests; la profundidad
narrativa, la escritura final y las cadenas complejas de decisiones quedan para
una iteración de contenido posterior.
