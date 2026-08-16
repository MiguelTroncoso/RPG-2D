# H10 — Validación final de gameplay polish

## Estado

**H10 FINALIZADO CON OBSERVACIONES.** El hito queda cerrado; no se inicia H11 y
no se reabre H10 salvo bugs críticos.

## Alcance validado

Se aplicó una única iteración de polish sobre locomoción, combate, cámara, HUD,
audio, feedback y allocations evitables. No se añadieron enemigos, mapas,
habilidades, misiones, economía, networking ni otros sistemas.

## Build y pruebas

- Unity: `6000.3.20f1`.
- Builder: `H103BodyCombatBuilder.Build` y `Validate`, dos ciclos completos,
  todos con código de salida 0 y sin duplicaciones.
- EditMode: 46/46 pasados, 0 fallidos, 0 ignorados, código 0.
- PlayMode: 46/46 pasados, 0 fallidos, 0 ignorados, código 0.
- APK: `Builds/Android/LumbreDeNacar-v0.8.1-H10.3.apk`.
- Configuración: ARM64, OpenGLES3, landscape, Development Build, Allow
  Debugging y Clean Build Cache.
- Tamaño exacto: `77,871,057` bytes.
- SHA-256:
  `9f42b39b348fef6f8c5381d74230126c3b78c1d28a302213628e32d7f852f2e3`.

## Validación física

- Fabricante/modelo: Xiaomi Redmi `24090RA29G` / malachite.
- Android: 16 (`OS3.0.304.0.WOOMIXM`).
- Resolución reportada: `1220x2712`, validación landscape `2712x1220`.
- Densidad: 520 dpi.
- Serial ADB: `Y5T4N7FQIJFQ6PVG`.
- Paquete: `com.LumbredeNacarStudio.LumbredeNcar`.

La APK se instaló manualmente con ADB y se ejecutó dos veces. En ambos arranques
se observó la secuencia Bootstrap → VerticalSlice; el jugador, la cámara y el
HUD quedaron inicializados. El proceso permaneció activo durante la
observación y el logcat no registró `FATAL EXCEPTION`, `SIGSEGV`, `ANR in`,
`OutOfBoundsError` ni excepción Unity del proceso. La captura física de
referencia está en [`gameplay.png`](screenshots/gameplay.png).

La captura confirma que la escena llena el área visible, el HUD respeta la
safe area, los botones PAUSA/ATK/DEF/AOE/EQUIP/HABLAR quedan dentro de pantalla
y no se observan elementos duplicados ni zonas negras graves.

## Observación de controles

Android 16 rechazó la prueba automatizada de `adb shell input tap` con
`SecurityException: Injecting input events requires ... INJECT_EVENTS`. Por
ello no se declara que ATK, DEF y AOE hayan sido accionados físicamente por
ADB. Su comportamiento lógico queda cubierto por PlayMode; la comprobación de
sensación táctil debe hacerse manualmente en el teléfono.

## Evidencia local reproducible

- Build: `/tmp/h10-final-polish-android-build.log`.
- Validate ciclo 1: `/tmp/h10-final-polish-validate5.log`.
- Validate ciclo 2: `/tmp/h10-final-polish-validate6.log`.
- EditMode: `/tmp/h10-final-polish-editmode-final.xml`.
- PlayMode: `/tmp/h10-final-polish-playmode-final.xml`.
- Logcat primer arranque: `/tmp/h10-final-polish-android-logcat-after.log`.
- Logcat segundo arranque: `/tmp/h10-final-polish-android-second-launch.log`.

Los logs completos permanecen fuera del repositorio para no subir caches,
artefactos temporales ni información del dispositivo. El APK también permanece
ignorado por Git.
