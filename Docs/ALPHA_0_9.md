# Lumbre de Nácar — Alpha 0.9.1

Alpha 0.9.1 consolida Sprint 2 en un pequeño ciclo RPG offline, manteniendo la
frontera de dominio y aplicación preparada para una futura sesión autoritativa.

## Incluido

- 15 NPC con interacción reutilizable, roles, diálogo e IDs de misión.
- 100 misiones configurables de tipo principal, secundaria y repetible, con
  objetivos de hablar, derrotar, recoger, visitar, escoltar, entregar y vencer
  jefes.
- 20 enemigos escalables (incluidos 4 mini jefes y 6 jefes), loot configurable,
  respawn y 19 zonas jugables con clima, día/noche, mapas desbloqueados y 6
  checkpoints.
- 100 objetos, rarezas, stacks, slots de equipamiento ampliados, 6 recetas,
  oro, comerciante, recompensas y persistencia local schema v3.
- HUD provisional de estado del mundo y fabricación, con operaciones secundarias
  para inventario, uso, comercio, equipamiento y crafting sin cubrir el mundo.
- Campaña local de cinco actos: 20 misiones principales encadenadas, 20
  secundarias y 10 repetibles con diálogos de saludo, misión activa y entrega.

## Arquitectura

Las reglas de crafting, misión, inventario, loot, oro y persistencia permanecen
en `Game.Domain`. `Alpha09WorldRuntime` compone esos modelos en la escena local;
los ScriptableObjects bajo `Assets/Game/Config/Alpha09` son datos editables.
Los eventos de escolta, entrega y fabricación reutilizan el `DomainEventBus`.

El builder determinista es idempotente:

```text
Lumbre.Game.Editor.Alpha09WorldBuilder.Build
Lumbre.Game.Editor.Alpha09WorldBuilder.Validate
Lumbre.Game.Editor.Alpha09WorldBuilder.BuildAndroidDevelopment
```

## Validación

La validación local usa Unity 6000.3.20f1, ARM64, OpenGLES3, landscape,
Development Build, Allow Debugging y Clean Build Cache. La APK queda en:

```text
Builds/Android/LumbreDeNacar-v0.9.1-Alpha.apk
```

Último build local: 78,479,625 bytes; SHA-256
`bb9f0148f535d41ea67f63ee8d2ec3a4ff62525df17bf607e284690c85af71b`.

Esta entrega no declara validación física Android. ADB, logcat, touch injection
y Profiler quedan para la revisión manual del propietario; el APK solo queda
listo para esa prueba.

## Fuera de alcance

No se implementan backend, login, networking, multiplayer, mercado entre
jugadores, chat, clanes, arte final ni un nuevo hito posterior.
