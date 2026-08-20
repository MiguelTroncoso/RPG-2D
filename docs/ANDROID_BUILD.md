# Lumbre de Nácar — Android y build del vertical slice

## Alpha 1.0.1 — visual rebuild

La salida de revisión es `Builds/Android/LumbreDeNacar-v1.0.1-Alpha.apk` (79,498,405 bytes, SHA-256 `b5c92b15724a0aba47a096131918de111d8aeea947c838edcfc0dea95c550772`). `AlphaOneBuilder.BuildAndroidDevelopment` configura ARM64, OpenGLES3, landscape, Development Build, Allow Debugging y Clean Build Cache, ejecutando Build/Validate antes de empaquetar. No se utilizó ADB ni se declara prueba física en este pase; el propietario debe validar safe area, touch, arranque y rendimiento en su teléfono.

## Alpha 0.9.2 — build endurecido contra serialización

`Alpha09WorldBuilder.BuildAndroidDevelopment` ejecuta el guard de serialización
antes de empaquetar y genera la APK en:

```text
Builds/Android/LumbreDeNacar-v0.9.2-Alpha.apk
```

Configuración verificada: ARM64, OpenGLES3, Development Build, Allow Debugging
y Clean Build Cache. Artefacto: 78,471,657 bytes; SHA-256
`a200c3cd128c79f060be0e0f26cf4620257dd22fc6dac9b52dd53ea11c155530`.

La escena pasa `AndroidSerializationGuard` antes del build. Esta entrega no usa
ADB, no instala la APK y no sustituye la prueba física del propietario.

## Alpha 0.9.1

El builder genera la APK de revisión local con ARM64, OpenGLES3, landscape,
Development Build, Allow Debugging y Clean Build Cache:

```text
Builds/Android/LumbreDeNacar-v0.9.1-Alpha.apk
```

Build local de consolidación: 78,479,625 bytes; SHA-256
`bb9f0148f535d41ea67f63ee8d2ec3a4ff62525df17bf607e284690c85af71b9`.

La APK no se versiona en Git. Esta etapa no ejecuta ADB ni declara estabilidad
física Android; la instalación y comprobación táctil quedan a cargo del
propietario.

## Requisitos locales

- Unity 6.3 LTS instalado desde Unity Hub.
- Android Build Support, Android SDK & NDK Tools, OpenJDK y CMake instalados desde el mismo editor.
- Un dispositivo Android con depuración USB para la validación posterior.
- No guardar keystores, contraseñas ni certificados dentro del repositorio.

## Configuración aplicada en H3

- Orientación por defecto: `LandscapeLeft`.
- Rotación vertical desactivada.
- Input System activo (`activeInputHandler: 1`).
- Resolución de referencia de desarrollo: 1920×1080; la UI final deberá probar relaciones de aspecto menores.
- Joystick virtual basado en `OnScreenStick`, con `EventSystem` e `InputSystemUIInputModule`.
- Botón de ataque `ATK` basado en `OnScreenButton`, enlazado a `<Gamepad>/buttonSouth`.
- Botón `HABLAR` de H5 enlazado a `<Gamepad>/buttonNorth`; teclado de QA `F`.
- Botón `EQUIP` de H5 enlazado a `<Gamepad>/leftShoulder`; teclado de QA `G`.
- La UI móvil usa la Layer `PlayerUI`; el avatar usa la misma acción `Move` que el teclado y el gamepad.
- H7 importa sprites base sin mipmaps, limita las texturas a 2048 px y usa compresión de alta calidad compatible; el arte final y los atlas se decidirán después de medir.
- H7 mantiene un pool de 18 VFX prewarmados y 24 activos como máximo, tres fuentes ambientales y un solo backdrop de mundo.
- H7 no incorpora postprocesado ni iluminación dinámica; la cámara Cinemachine solo añade shake y zoom temporales.
- H8 mantiene el Canvas con canales adicionales desactivados, texturas sin mipmaps/readable, Animator con culling, VSync desactivado y objetivo de 60 FPS.
- H8 ofrece pausa, opciones y configuración local de música, FX, vibración, calidad, FPS y debug. Estas preferencias no modifican el save de partida H6.
- H8 incorpora un overlay de QA con FPS, frame time, memoria, GC y draw calls; permanece oculto salvo que se active desde opciones.
- H9 añade una raíz de safe area para `PlayerUI`, reespacia joystick/botones, compacta HUD/menús y configura la cámara Cinemachine con límites de presentación.
- H9 conserva landscape como orientación de la demo; no añade una ruta portrait ni cambia la simulación de gameplay.
- Backend, firma, iconos y permisos de producción quedan fuera de H1.

## Abrir y ejecutar

1. Abrir `/Users/migueltroncoso/Documents/Juego 2D` con Unity 6000.3.20f1.
2. Abrir `Assets/Game/Scenes/Bootstrap.unity`.
3. Ejecutar Play para validar que el proyecto carga la escena, la cámara oficial y el joystick sin errores.
4. Repetir con `Assets/Game/Scenes/VerticalSlice.unity`.

## Build de prueba

En Unity 6 usar **File → Build Profiles**, seleccionar Android, añadir las dos escenas desde Build Settings/Scene List y crear un APK de desarrollo para un dispositivo local. H1 solo exige documentar y dejar lista esta ruta; no se distribuye un APK ni se configura firma de tienda.

Antes de aceptar un build Android se debe comprobar:

- la aplicación arranca en landscape;
- no aparecen errores de paquete o shader;
- las dos escenas de H1 cargan;
- el joystick desplaza el avatar desde la plaza hasta la cueva y de regreso;
- el botón `ATK` permite derrotar a Mordeluz respetando el cooldown;
- Nara permite aceptar y entregar la misión dentro del rango de proximidad;
- la recompensa fija aparece en seis espacios y puede equiparse en la ranura de reliquia;
- el HUD de vida, Calor, XP, misión, inventario y reliquia conserva legibilidad en el teléfono de referencia;
- los sprites, animaciones, VFX y audio de H7 no producen errores de shader ni spikes visibles durante el recorrido;
- no se atraviesan los obstáculos ni los límites del greybox;
- la salida no incluye credenciales ni material de firma;
- el dispositivo y su versión Android quedan registrados en la prueba.

La automatización de builds reproducibles y la firma AAB pertenecen a H10, después de validar el vertical slice.

## Build Android H8

El módulo Android está instalado en Unity 6000.3.20f1. H8 expone un builder reproducible para comprobar compilación y empaquetado:

```bash
"/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit \
  -projectPath "/Users/migueltroncoso/Documents/Juego 2D" \
  -executeMethod Lumbre.Game.Editor.H8OptimizationBuilder.BuildAndroidDevelopment \
  -logFile /tmp/lumbre-h8-android-build.log
```

La ejecución H8 generó `/tmp/lumbre-h8-android.apk` sin errores de compilación del proyecto. No había un teléfono conectado: `adb devices` solo mostró el encabezado de la lista. El APK confirma el paquete y la compilación; no confirma todavía el arranque ni las métricas en hardware.

## Build de diagnóstico H8.1 — pantalla negra

H8.1 configura temporalmente un APK Development ARM64 con Script Debugging, Autoconnect Profiler, símbolos y OpenGLES3 como primera API gráfica. El builder restaura la configuración de proyecto después del build:

```bash
"/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit \
  -projectPath "/Users/migueltroncoso/Documents/Juego 2D" \
  -executeMethod Lumbre.Game.Editor.H8OptimizationBuilder.BuildAndroidBlackScreenDebug \
  -logFile /tmp/lumbre-h8-1-android-build.log
```

Salida verificada: `/tmp/lumbre-h8-1-black-screen-debug.apk` (82 MB, build Android exitoso). El APK no se versiona por `.gitignore`.

Con un dispositivo conectado, usar el ADB incluido con Unity:

```bash
ADB="/Applications/Unity/Hub/Editor/6000.3.20f1/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb"
"$ADB" devices -l
"$ADB" install -r /tmp/lumbre-h8-1-black-screen-debug.apk
"$ADB" logcat -c
"$ADB" shell am force-stop com.LumbredeNacarStudio.LumbredeNcar
"$ADB" shell monkey -p com.LumbredeNacarStudio.LumbredeNcar 1
"$ADB" logcat -v time -s Unity ActivityManager AndroidRuntime libc DEBUG
```

El package id del APK debug es `com.LumbredeNacarStudio.LumbredeNcar`; debe confirmarse si se modifica la configuración Android antes de instalar. Guardar el logcat limpio y filtrado fuera del repositorio si contiene datos del dispositivo. H8.1 exige cinco arranques físicos y no se considera cerrado mientras `adb devices -l` esté vacío.

## Build Android H9

El builder H9 prepara la escena existente sin reconstruir gameplay y genera un APK ARM64 de desarrollo:

```bash
"/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit \
  -projectPath "/Users/migueltroncoso/Documents/Juego 2D" \
  -executeMethod Lumbre.Game.Editor.H9VerticalSlicePolishBuilder.BuildAndroidDevelopment \
  -logFile /tmp/lumbre-h9-android-build.log
```

Salida esperada: `/tmp/lumbre-h9-android.apk`. El APK no se versiona por `.gitignore`. La ejecución física debe registrar capturas del arranque, recorrido, HUD/controles, pausa y safe area en el dispositivo de referencia.

## Validación pendiente de hardware H9

El entorno local no tiene un Android conectado: `adb devices -l` solo muestra el encabezado. Por tanto, no se afirma todavía un resultado físico ni se agregan capturas simuladas como si fueran de dispositivo. H9 debe registrar FPS sostenidos, frame time, memoria, draw calls, temperatura, batería y tiempos de carga en al menos un Android de gama media durante 15 minutos. Si aparecen hitches por transparencia, audio, Canvas o partículas, se corrige la presentación antes de ampliar contenido.

## H9.1 — Runner, APK y estado de validación

Para que Unity termine las suites y genere el XML, no se debe pasar `-quit` junto con `-runTests`; el Test Framework cierra el proceso cuando termina:

```bash
UNITY="/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity"
PROJECT="/Users/migueltroncoso/Documents/Juego 2D"

"$UNITY" -batchmode -projectPath "$PROJECT" \
  -runTests -testPlatform editmode \
  -testResults /tmp/lumbre-h9-editmode.xml \
  -logFile /tmp/lumbre-h9-editmode.log

"$UNITY" -batchmode -projectPath "$PROJECT" \
  -runTests -testPlatform playmode \
  -testResults /tmp/lumbre-h9-playmode.xml \
  -logFile /tmp/lumbre-h9-playmode.log
```

El resultado verificado en esta estación fue EditMode 23/23 y PlayMode 9/9. El APK H9 se generó en `/tmp/lumbre-h9-android.apk` con ARM64, OpenGLES3, Development Build, Allow Debugging y ConnectWithProfiler. El ADB incluido en Unity está en `PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb`; actualmente `adb devices -l` devuelve una lista vacía, así que H9.1 permanece bloqueado para instalación, arranques, capturas y métricas físicas.

## H9.2 — Corrección de layout y APK de validación

H9.2 mantiene landscape, ARM64, OpenGLES3, Development Build, Allow Debugging y ConnectWithProfiler. El builder conserva la configuración de Android y deja la salida intermedia en `/tmp/lumbre-h9-android.apk`; para revisión del hito se copia al destino ignorado del proyecto:

```text
Builds/Android/LumbreDeNacar-v0.8.1-H9.2.apk
```

El layout se valida en 1920×1080, 2400×1080, 2340×1080, 2560×1080 y 1280×720. El joystick mantiene un área táctil amplia mientras su representación visual ocupa menos espacio; los controles superiores se anclan a la safe area y el HUD se resuelve después del arranque de la escena.

El APK y cualquier carpeta `Builds/` quedan excluidos por `.gitignore`; no se suben al repositorio. Un APK generado correctamente no sustituye la prueba física: instalación, arranques, capturas y métricas Android siguen pendientes de un dispositivo conectado.

## H10 — locomoción y combate táctil

H10 mantiene la ejecución horizontal y prepara un APK Development ARM64 con OpenGLES3, Allow Debugging y ConnectWithProfiler. `H10PlayerControlBuilder.BuildAndroidDevelopment` ejecuta primero el builder idempotente de H10 y restaura las APIs gráficas y arquitecturas originales al terminar:

```bash
UNITY="/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity"
PROJECT="/Users/migueltroncoso/Documents/Juego 2D"

"$UNITY" -batchmode -nographics -quit -projectPath "$PROJECT" \
  -executeMethod Lumbre.Game.Editor.H10PlayerControlBuilder.BuildAndroidDevelopment \
  -logFile /tmp/h10-android-build.log
```

Salida verificada en esta estación:

```text
Builds/Android/LumbreDeNacar-v0.8.1-H10.apk
76,139,085 bytes
SHA-256: a78cf8d9aaefc9703032860023cc690cea19ddeceb641640125a3e236ff3004f
```

La escena incluye Bootstrap y VerticalSlice habilitadas, el Input System unificado y Cinemachine oficial. El APK queda ignorado por `.gitignore` y no se publica en GitHub. Todavía falta instalarlo en un Android físico para validar joystick, ATK, DEF, AOE, safe area, cámara, pausa, interacción, equipamiento, arranques y métricas; un build correcto no se presenta como validación de hardware.

## H10.3 — rig corporal, ataque visible y reacción de golpe

El builder H10.3 ejecuta `Build` y `Validate` antes de empaquetar, fija temporalmente ARM64 y OpenGLES3, habilita Development Build y Allow Debugging, usa Clean Build Cache y restaura la configuración de Android al terminar:

```bash
UNITY="/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity"
PROJECT="/Users/migueltroncoso/Documents/Juego 2D"

"$UNITY" -batchmode -nographics -quit -projectPath "$PROJECT" \
  -executeMethod Lumbre.Game.Editor.H103BodyCombatBuilder.BuildAndroidDevelopment \
  -logFile /tmp/h10-3-android-build.log
```

Salida verificada:

```text
Builds/Android/LumbreDeNacar-v0.8.1-H10.3.apk
77,867,305 bytes
SHA-256: aaecff7b13a4d8e0b4cc74d7b79b05a0665a19573ee22ed164ffd88046bbd6a0
```

El APK es un artefacto local ignorado por Git y no se publica en GitHub. Fue
instalado y arrancado tres veces en un Redmi Android 16; permaneció estable
durante cinco minutos sin crash nativo. Android 16 bloqueó la inyección ADB de
toques, por lo que ATK/DEF/AOE aún requieren comprobación manual. El detalle
está en `Docs/Validation/H10.3/physical-validation.md`; H10.3 no se declara
aprobado.

## Sprint 2 — APK Android

`Sprint2WorldBuilder.BuildAndroidDevelopment` ejecuta Build y Validate, habilita
ARM64, OpenGLES3, Development Build, Allow Debugging y Clean Build Cache, y
genera el artefacto local ignorado:

```bash
"/Applications/Unity/Hub/Editor/6000.3.20f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit \
  -projectPath "/Users/migueltroncoso/Documents/Juego 2D" \
  -executeMethod Lumbre.Game.Editor.Sprint2WorldBuilder.BuildAndroidDevelopment \
  -logFile /tmp/lumbre-sprint2-android-build.log
```

Salida verificada en la estación de desarrollo:

```text
Builds/Android/LumbreDeNacar-v0.8.1-Sprint2.apk
Size: 78,453,853 bytes
SHA-256: 6d3a47d9b505a318c2ec26d28f95fbf59db5241268d996605286043ea8e0c28b
```

El APK final se instaló por USB en Xiaomi Redmi `24090RA29G`, Android 16
(1220×2712 físico; ejecución landscape 2712×1220). El proceso permaneció activo
después del arranque y el logcat confirmó:

- `[BOOT] Bootstrap Awake` y `[BOOT] Bootstrap Start`;
- `[BOOT] Loading VerticalSlice` y `[BOOT] VerticalSlice activated`;
- jugador, cámara y HUD inicializados;
- ausencia de `CachedReader::OutOfBoundsError`, `SIGTRAP`, `Fatal signal`,
  `FATAL EXCEPTION` y `Missing script`.

El crash previo provenía de un `MonoScript` embebido de `H11EnemyEventBridge`
en `VerticalSlice.unity`, referenciado mediante IDs locales sin GUID. El puente
ahora es un script independiente con GUID externo; la escena final no contiene
`MonoScript` embebidos ni IDs locales sin resolver. El logcat completo se
conserva fuera del repositorio en `/tmp/lumbre-sprint2-final-android-logcat.txt`.

La validación física de los flujos RPG completos y el perfilado prolongado de
rendimiento aún deben registrarse por separado. El APK permanece ignorado por
Git y no se publica en GitHub.

## Alpha 1.0 — APK de revisión técnica

`AlphaOneBuilder.BuildAndroidDevelopment` ejecuta la construcción de contenido,
la validación de escenas y el empaquetado Android. La salida local es:

```text
Builds/Android/LumbreDeNacar-v1.0.0-Alpha.apk
```

Configuración verificada: ARM64, OpenGLES3, Landscape, Development Build,
Allow Debugging y Clean Build Cache. Resultado de la estación de desarrollo:

```text
Size: 79,387,101 bytes
SHA-256: ae40fcd794a9e5270f19dfef18de24573d4216676c22d537dd8aba03f8941891
```

La APK está ignorada por Git y no se publica en el repositorio. No se utilizó
ADB, no se instaló en un teléfono y no se declara una validación física en esta
Alpha; el propietario debe probar arranque, safe area, controles, transiciones,
combate, guardado y memoria en hardware.
