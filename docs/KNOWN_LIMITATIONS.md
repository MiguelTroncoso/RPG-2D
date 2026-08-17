# Alpha 1.0 — Known Limitations

Esta lista evita presentar la reconstrucción como un producto terminado.

- No se realizó instalación, arranque ni validación física Android en esta
  entrega. La APK solo está validada por el build local y las suites Unity.
- El arte es procedural/original de base y los feedbacks de audio, VFX y
  animación no tienen calidad final de producción.
- El mapa se presenta como overlay de mundo; no hay todavía un minimapa
  avanzado con exploración, zoom y marcadores configurables.
- El HUD de operaciones prioriza acciones de demostración (primer objeto,
  primera receta, compra/venta básica) y necesita una UX de inventario completa
  para producción.
- Las 30 definiciones de NPC y 90 misiones están generadas y conectadas al
  runtime, pero la narrativa, decisiones ramificadas y cadenas de contenido son
  provisionales.
- Las variantes de jefe reutilizan la base de combate y configuración; no todos
  tienen patrones únicos, fases complejas ni telegraphs exclusivos.
- La persistencia es local JSON. No hay cuentas, sincronización, servidor
  autoritativo, networking, multiplayer, anti-cheat ni recuperación remota.
- El rendimiento Android, memoria, batería, draw calls, temperaturas y
  compatibilidad por relación de aspecto siguen pendientes de perfilado físico.
- Los warnings de licencia de Unity y del `build-server` aparecen en el entorno
  batchmode; no bloquearon compilación ni tests, pero deben resolverse en CI.
- La APK de desarrollo no está firmada para distribución y se mantiene fuera
  del repositorio junto con Library, Temp, logs y caches.
