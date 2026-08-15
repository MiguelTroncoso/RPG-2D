# H10.3 — Validación física Android

## Estado

**Candidato a aprobación con observaciones; no aprobado todavía.** H10.3 no
inicia H11 y mantiene `v0.8.1 Alpha`.

## Entorno

- Fecha: 2026-08-15
- Rama: `claude/h10-3-body-animation-combat-80s54o`
- Unity: `6000.3.20f1`
- APK: `Builds/Android/LumbreDeNacar-v0.8.1-H10.3.apk`
- Configuración: ARM64, OpenGLES3, landscape, Development Build, Allow
  Debugging, caché de Unity reconstruida antes del build.
- Tamaño: `77,867,305 bytes`
- SHA-256: `aaecff7b13a4d8e0b4cc74d7b79b05a0665a19573ee22ed164ffd88046bbd6a0`

## Dispositivo

- Fabricante: Xiaomi
- Modelo: Redmi `24090RA29G` / malachite
- Android: 16
- Build: `OS3.0.304.0.WOOMIXM`
- Resolución: `1220x2712` en portrait; validación de la aplicación en
  landscape `2712x1220`
- Densidad: 520 dpi
- Relación landscape: `2.223:1`
- ADB: `Y5T4N7FQIJFQ6PVG`
- Paquete: `com.LumbredeNacarStudio.LumbredeNcar`

## Procedimiento y resultados

1. Se instaló la APK final con `adb install -r`.
2. Se inició la actividad Unity mediante ADB.
3. Se capturó el logcat completo de cada arranque.
4. Se repitió el arranque tres veces.
5. Se dejó la aplicación en ejecución durante cinco minutos con 10 muestras
   de 30 segundos.
6. Se intentó el ciclo de llevar la aplicación al inicio y devolverla mediante
   `am start`; el PID se mantuvo activo y no aparecieron errores fatales.

Los tres arranques llegaron a `VerticalSlice` y registraron jugador, cámara y
HUD inicializados. El monitor de cinco minutos mantuvo el proceso activo. El
detalle de la causa raíz y los marcadores de logcat está en
[`logs/logcat-summary.txt`](logs/logcat-summary.txt).

## Validación visual

Las capturas físicas se guardan en `screenshots/`:

- [`startup.png`](screenshots/startup.png): primer arranque y gameplay visible.
- [`gameplay.png`](screenshots/gameplay.png): segundo arranque.
- [`stability.png`](screenshots/stability.png): tercer arranque/estabilidad.

La evidencia confirma:

- escena completa sin zonas negras injustificadas;
- plaza, sendero y cueva visibles;
- jugador y enemigos dentro del encuadre;
- HUD, pausa, joystick y botones ATK/DEF/AOE dentro de la pantalla;
- controles y textos dentro de la safe area;
- sin elementos duplicados visibles.

No se incluyeron notificaciones privadas, correos, números de teléfono ni
identificadores personales en las capturas.

## Acciones táctiles

La inyección de toques por ADB fue rechazada por Android 16 con
`SecurityException` por falta de `INJECT_EVENTS`. Por ello esta validación no
declara como ejecutadas físicamente por automatización las acciones ATK, DEF y
AOE. Su lógica permanece cubierta por PlayMode; falta la comprobación manual de
la sensación táctil en el dispositivo.

## Pruebas Unity

- EditMode: `46/46` pasados, `0` fallidos, `0` ignorados, código 0.
  XML: `/tmp/h10-final-clean-editmode.xml`.
- PlayMode: `46/46` pasados, `0` fallidos, `0` ignorados, código 0.
  XML: `/tmp/h10-final-clean-playmode.xml`.
- `H103BodyCombatBuilder.Build` + `Validate`: dos ciclos completos, código 0,
  sin duplicaciones; `Validate` confirmó 7 partes del rig e impacto de 0.24 s.

Los XML son válidos y completos. El entorno de Unity todavía imprime un aviso
no fatal sobre el ejecutable `build-server` y el SDK .NET al cerrar el runner;
no altera el resultado de las suites, que finalizaron en verde.

## Causa raíz y corrección

El campo `facingFlipThreshold` de `H103BodyRigView` se estaba serializando en
la escena. La matriz de aislamiento demostró que quitar solo ese campo hacía
desaparecer el crash nativo durante la carga de `VerticalSlice`. Se convirtió
en una constante de código y se mantuvieron como runtime-only las referencias
del rig. También se regeneró la `Library` obsoleta, que contenía TypeDB
duplicado de la clase H10.3. No se añadieron funcionalidades ni se cambiaron
reglas de gameplay.

## Decisión

**CANDIDATO A APROBACIÓN CON OBSERVACIONES.** El crash de arranque está
corregido y demostrado en hardware. Queda pendiente la validación manual de
ATK/DEF/AOE porque el dispositivo impide la inyección de toques por ADB. H11 no
se inicia.
