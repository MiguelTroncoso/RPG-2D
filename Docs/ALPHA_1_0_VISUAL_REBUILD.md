# Alpha 1.0 — Visual Rebuild / World Presentation Pass

Estado: implementación visual completada en la rama `codex/alpha-1.0-visual-world-rebuild`.

## Objetivo

Convertir la reconstrucción offline de Alpha 1.0 en una demo visualmente jugable sin cambiar las reglas H3–H13, sin networking y sin modificar `main`.

## Correcciones y presentación

- Se corrigió la causa del mundo negro: los PNG procedurales se estaban importando como `Multiple` sin slices. El generador ahora fuerza `SpriteImportMode.Single`, reimporta el arte y asigna sprites reales a todos los Tile assets.
- `World_Bastion` conserva su grid y colisiones, pero añade plaza, fuego central, herrería, tienda, posada, guardia, enfermería, cercas, faroles, cajas, barriles, cristales y carteles.
- `World_Forest` y `World_DeepForest` tienen composición procedural diferenciada con caminos, vegetación, rocas, ruinas, cristales y mayor densidad en la zona profunda.
- Las clases Guardian, Ranger, Arcanist y Stalker tienen previews visuales distintos y el jugador mantiene su clase elegida mediante `AlphaOneClassVisual`.
- NPC y bosses usan SpriteRenderers diferenciados; NPC, bosses y landmarks relevantes incluyen nombres de mundo legibles.
- Menú principal y selección de personaje incorporan fondo, previews e identidad visual procedural original.
- HUD: barras de salud/calor/XP, minimapa, botones táctiles con iconos, inventario con slots/rareza/iconos, equipo resumido y diálogo con retrato.
- El arte de UI se genera en runtime y no se serializa en escenas ni saves. Las escenas solo persisten configuración.

## Validación

- `AlphaOneBuilder.Build` + `Validate`: código 0.
- Segundo `Build` + `Validate`: código 0; sin Missing Scripts ni duplicaciones detectadas por `AndroidSerializationGuard`.
- EditMode: 60/60 pasados, 0 fallidos, 0 ignorados. XML: `/tmp/lumbre-alpha1-visual-editmode-final.xml`.
- PlayMode: 55/55 pasados, 0 fallidos, 0 ignorados. XML: `/tmp/lumbre-alpha1-visual-playmode-final.xml`.
- Pruebas nuevas: importación Single de tiles, sprites reales, previews de clases, HUD/minimapa y actores visibles.

## Android

La APK de revisión se generó con ARM64, OpenGLES3, landscape, Development Build, Allow Debugging y Clean Build Cache en:

`Builds/Android/LumbreDeNacar-v1.0.1-Alpha.apk`

Tamaño: `79,498,405` bytes. SHA-256: `b5c92b15724a0aba47a096131918de111d8aeea947c838edcfc0dea95c550772`.

No se utilizó ADB, no se instaló la APK y no se declara validación física Android en este pase. Safe area, touch y rendimiento deben comprobarse en el dispositivo del propietario.

## Límites conscientes

Esta pasada usa arte procedural original y feedback de presentación. No añade enemigos, misiones, mapas de gameplay, economía, networking, backend ni autoridad nueva. Las animaciones avanzadas y el arte final de producción quedan fuera de este vertical slice.
