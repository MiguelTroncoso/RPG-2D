# H11 — Mundo vivo

## Alcance

H11 transforma el vertical slice en un mundo local jugable sin introducir
networking. La escena contiene seis NPC reutilizando `H11NpcController`:
Nara Velaquieta, herrero, comerciante, sanadora, guardia y explorador. Todos
usan interacción por proximidad, nombre, diálogo y referencias de misiones.

El registro de misiones vive en `Game.Domain/World` y soporta múltiples
misiones activas con objetivos de hablar, derrotar enemigos, recoger objetos y
visitar zonas. El progreso llega mediante `DomainEventBus` y la entrega es
idempotente.

## Enemigos y mundo

Las definiciones editables de Lobo, Gólem y Guardián de las minas se encuentran
en `Assets/Game/Config/Sprint2/Assets`. Cada una declara vida, daño, velocidad,
detección, rango, cooldown, experiencia y tabla de loot. Mordeluz y Mordeluz
Resonante siguen siendo los prototipos H4/H4B existentes.

`H11EnemyRespawnPool` mantiene un conjunto configurable de enemigos y un
tiempo de respawn por pool. Las zonas Bastión, Bosque, Camino, Minas y Entrada
de cueva se representan con triggers y publican `ZoneVisitedEvent`.

## Validación

`Sprint2WorldBuilder.Build` y `Validate` se ejecutaron dos veces sin duplicar
NPC, enemigos, zonas, pool de respawn ni HUD. El builder deja la escena lista
para ampliar contenido sin duplicar lógica de interacción.

El arte y los nombres de escena son todavía provisionales. La validación física
del APK confirma arranque estable en el dispositivo de referencia; la
comprobación manual de cada flujo táctil queda como trabajo de revisión.
