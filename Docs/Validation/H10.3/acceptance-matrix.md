# H10.3 — Matriz de Aceptación

> Proyecto: Lumbre de Nácar · Versión: v0.8.1 Alpha · Rama: `claude/h10-3-body-animation-combat-80s54o`

## Estado de verificación

Unity 6.3.20f1 se ejecutó localmente sobre la escena y los assemblies del
proyecto. La compilación terminó sin errores de código del proyecto. El runner
registró un aviso de entorno porque el `build-server` no encuentra un .NET SDK,
pero no impidió compilar, ejecutar tests ni generar el APK.

- EditMode: **46/46 pasados, 0 fallidos, 0 ignorados**, código 0. XML:
  `/tmp/h10-3-editmode-final.xml`.
- PlayMode: **46/46 pasados, 0 fallidos, 0 ignorados**, código 0. XML:
  `/tmp/h10-3-playmode-final.xml`.
- `H103BodyCombatBuilder.Build` → `Validate` se ejecutó en dos ciclos finales;
  todos terminaron con código 0. `Validate` confirmó 7 partes del rig y un
  retraso de impacto de 0.24 s, sin duplicaciones.
- APK corregida: `Builds/Android/LumbreDeNacar-v0.8.1-H10.3.apk`, 77,866,985
  bytes, SHA-256
  `f1b06712980e6fb8170fa06844cb6843f6709b7e84039c3bf52d34c5d02aea06`.
  Configuración: ARM64, OpenGLES3, Development Build, Allow Debugging y
  Clean Build Cache.

La prueba física Android y el `logcat` del cierre no pudieron ejecutarse en esta
validación porque `adb devices -l` no detectó un teléfono; corresponden al
propietario. La causa técnica queda identificada en la serialización de
referencias runtime del rig. Por tanto, **no se declara H10.3 aprobado**.

Leyenda de estado:
- ✅ Implementado y verificado por lógica, estructura y ejecución en Unity.
- ⏳ Implementado; requiere una comprobación adicional o revisión técnica.
- 📱 Requiere validación física.

## 1. Locomoción

| Requisito | Implementación | Verificación | Estado |
| --- | --- | --- | --- |
| Idle claro | Amplitud decae a ~0 + respiración sutil | EditMode `IdleKeepsStrideFrozenAndAmplitudeLow` | ✅ |
| Walk real (movimiento corporal) | Rig cutout: piernas en oposición, torso, cadera, capa | EditMode `MovingLegsSwingInOpposition`; preview | ✅ |
| Transición Idle ↔ Walk | Amplitud suavizada (sube 10/s, baja 6/s) | Revisión + preview | ✅ |
| Sincronía física ↔ Animator | Zancada ligada a distancia; `animator.speed` ∝ velocidad | EditMode `StridePhaseIsFrameRateIndependent`; PlayMode `WalkingAdvancesTheStrideWhileIdleDoesNot` | ✅ |
| Facing estable | Histéresis sobre intención horizontal | PlayMode `FacingStaysStableAcrossDiagonalInput` | ✅ |
| Ocho direcciones | Locomoción física y facing heredados de H3/H10 (8 dir.) | PlayMode H10 (N/S/E/O + diagonal) existentes | ✅ |
| Respuesta proporcional al joystick | Amplitud ∝ `speed^0.7` | EditMode `WalkAmplitudeScalesWithJoystickIntensity` | ✅ |
| No depende solo de escala/tilt/partículas/cámara | Movimiento por huesos reales del rig | Diseño (rig cutout) | ✅ |

## 2. Ataque por fases

| Requisito | Implementación | Verificación | Estado |
| --- | --- | --- | --- |
| Fases Idle→Prep→Golpe→Impacto→Recuperación→Idle | `AttackSequenceModel` + `PlayerAttackPoseCurve` | EditMode `AttackSequenceVisitsEveryPhaseInOrder`; PlayMode `AttackProgressesThroughVisiblePhases` | ✅ |
| Daño exactamente en el impacto (no antes) | `ImpactStarted` tras windup+strike | EditMode `AttackSequenceFiresImpactExactlyOnceAtImpactDelay`; PlayMode `DamageLandsAtImpactNeverAtButtonPress` | ✅ |
| Daño exactamente una vez (no después/duplicado) | Latch `_impactFired` | EditMode `AttackImpactNeverDropsOnLargeFrameSkip` | ✅ |
| Recuperación y retorno a Idle | Secuencia completa libera estado | EditMode `AttackSequenceCompletesBackToIdle`; PlayMode `AttackReleasesTheActionStateAfterRecovery` | ✅ |
| Legible sin partículas | Poses de cuerpo (windup atrás, impacto extendido) | Preview `attack-phases-preview.png` | ✅📱 |

## 3. Reacción del enemigo

| Requisito | Implementación | Verificación | Estado |
| --- | --- | --- | --- |
| Reacción visible al recibir daño | Stagger + knockback + flash + estado Damage | PlayMode `EnemyStaggersVisiblyWhenItTakesDamage` | ✅ |
| Knockback pequeño | 0.15 u con easing, acotado | EditMode `HitReactionKnockbackNeverExceedsConfiguredDistance`; PlayMode `EnemyIsPushedAwayFromThePlayerOnHit` | ✅ |
| Interrupción breve | Stagger 0.28 s interrumpe IA | EditMode `HitReactionStaggersForConfiguredWindow` | ✅ |
| Se limpia (no congela) | Stagger expira; `Reset` en muerte | EditMode `HitReactionResetClearsStagger`; PlayMode confirma `IsStaggered` vuelve a false | ✅ |

## 4. DEF y HAB

| Requisito | Implementación | Verificación | Estado |
| --- | --- | --- | --- |
| Mantener efectos actuales | Sin cambios en `H4BAbilityFeedback` / VFX | Revisión | ✅ |
| No dejar estados bloqueados | `try/finally` libera la compuerta | PlayMode `DefenseInputReleasesTheActionStateForFollowUpActions`, `AreaAttackReleasesTheActionState` | ✅⏳ |
| Sincronizados con animación | Efectos ligados a eventos de activación | Revisión | ✅ |
| Se limpian correctamente | Modificador de defensa se retira al expirar | PlayMode `DefenseCleansUpAndDoesNotLockTheActionState` | ✅ |

## 5. Arquitectura

| Requisito | Estado |
| --- | --- |
| Unity 6 LTS / Input System / Cinemachine sin cambios | ✅ |
| Clean Architecture (lógica en Domain puro) | ✅ |
| Offline First | ✅ |
| No romper H1–H10 | ✅ (regresiones completas en Unity) |
| No modificar networking | ✅ |
| No iniciar H11 | ✅ |
| Nunca serializar estado runtime | ✅ (modelos transitorios, reconstruidos en Awake) |

## 6. Pruebas — estado

| Suite | Estado |
| --- | --- |
| EditMode (existentes + `H103BodyCombatTests`, 20 casos nuevos) | ✅ 46/46 pasados |
| PlayMode (existentes ajustados + `H103BodyCombatPlayModeTests`, 11 casos) | ✅ 46/46 pasados |
| Builder (`H103BodyCombatBuilder.Build`) | ✅ dos ciclos finales, código 0 |
| Validate (`H103BodyCombatBuilder.Validate`) | ✅ dos ciclos finales, código 0 |
| Puerto de lógica de dominio a Python | ✅ todas las aserciones pasan |

### Tests existentes ajustados (y por qué)

Tres tests PlayMode de H10 asumían **daño instantáneo al pulsar**, que es
exactamente el "ataque fantasma" rechazado. Se ajustaron para esperar al impacto
(`WaitForAttackImpact`) manteniendo lo que verifican (el ataque táctil/gamepad
daña al enemigo) pero con la temporización correcta del hito:
`KeyboardAndGamepadAttackDamagesTheTarget`, `TouchAttackUsesTheSameActionAsGamepadAttack`,
`OneTouchPressProducesOneBasicAttack`. El primero además ahora **afirma que no
hay daño antes del impacto**.

## 7. Pendiente para aprobación

1. Realizar **prueba física Android** de la sensación (peso de la caminata,
   legibilidad del ataque y reacción del enemigo) con el APK generado.
2. Revisión del Director Técnico y del propietario del proyecto.

## Veredicto

**IMPLEMENTADO CON OBSERVACIONES; NO APROBADO TODAVÍA.** La implementación,
escena, builder, suites y APK están verificados localmente. La prueba física
Android del propietario sigue siendo condición necesaria para aprobar H10.3.
