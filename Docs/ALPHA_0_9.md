# Lumbre de Nácar — Alpha 0.9

Alpha 0.9 convierte Sprint 2 en un pequeño ciclo RPG offline, manteniendo la
frontera de dominio y aplicación preparada para una futura sesión autoritativa.

## Incluido

- 15 NPC con interacción reutilizable, roles, diálogo e IDs de misión.
- 100 misiones configurables de tipo principal, secundaria y repetible, con
  objetivos de hablar, derrotar, recoger, visitar, escoltar, entregar y vencer
  jefes.
- 14 enemigos escalables, loot configurable, respawn y 14 zonas jugables con
  clima, día/noche, mapas desbloqueados y 6 checkpoints.
- 100 objetos, rarezas, stacks, slots de equipamiento ampliados, 6 recetas,
  oro, comerciante, recompensas y persistencia local schema v3.
- HUD provisional de estado del mundo y fabricación, sin reemplazar el HUD de
  combate y presentación H3–H10.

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
Builds/Android/LumbreDeNacar-v0.9.0-Alpha.apk
```

Esta entrega no declara validación física Android. ADB, logcat, touch injection
y Profiler quedan para la revisión manual del propietario.

## Fuera de alcance

No se implementan backend, login, networking, multiplayer, mercado entre
jugadores, chat, clanes, arte final ni un nuevo hito posterior.
