# H10.3 — Matriz de Aceptación

> Proyecto: Lumbre de Nácar · Versión: v0.8.1 Alpha · Rama: `claude/h10-3-body-animation-combat-80s54o`

## Estado de verificación — actualización 2026-08-15

Unity 6000.3.20f1 se ejecutó localmente sobre la escena y los assemblies del
proyecto. La compilación terminó sin errores de código del proyecto. El runner
registró un aviso no fatal del `build-server` al cerrar, pero los XML se
generaron correctamente y las suites quedaron completas.

- EditMode: **46/46 pasados, 0 fallidos, 0 ignorados**, código 0. XML:
  `/tmp/h10-final-clean-editmode.xml`.
- PlayMode: **46/46 pasados, 0 fallidos, 0 ignorados**, código 0. XML:
  `/tmp/h10-final-clean-playmode.xml`.
- `H103BodyCombatBuilder.Build` → `Validate` se ejecutó en dos ciclos finales;
  todos terminaron con código 0. `Validate` confirmó 7 partes del rig y un
  retraso de impacto de 0.24 s, sin duplicaciones.
- APK final: `Builds/Android/LumbreDeNacar-v0.8.1-H10.3.apk`, 77,867,305
  bytes, SHA-256
  `aaecff7b13a4d8e0b4cc74d7b79b05a0665a19573ee22ed164ffd88046bbd6a0`.
  Configuración: ARM64, OpenGLES3, landscape, Development Build, Allow
  Debugging y caché de Unity reconstruida.
- Validación física: tres arranques correctos y cinco minutos de estabilidad
  en Xiaomi Redmi 24090RA29, Android 16, resolución landscape 2712×1220.
  `VerticalSlice`, jugador, cámara y HUD se inicializaron sin marcadores
  fatales.

La causa raíz quedó demostrada por una matriz de aislamiento: el campo
serializado `facingFlipThreshold` de `H103BodyRigView` era suficiente para
reproducir el `CachedReader::OutOfBoundsError`. También fue necesario regenerar
la `Library` porque el TypeDB obsoleto mantenía una declaración duplicada del
rig. Las acciones táctiles ATK/DEF/AOE no se declaran probadas físicamente por
ADB porque Android 16 bloqueó `INJECT_EVENTS`. Por tanto, **no se declara H10.3
aprobado**.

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

1. Realizar manualmente en el dispositivo la comprobación táctil de ATK, DEF y
   AOE; la inyección ADB fue bloqueada por la política `INJECT_EVENTS` de
   Android 16.
2. Revisión del Director Técnico y del propietario del proyecto.

## Veredicto

**CANDIDATO A APROBACIÓN CON OBSERVACIONES; NO APROBADO TODAVÍA.** El crash de
arranque está corregido y demostrado en hardware; las suites, builder y APK
están verificadas. La comprobación manual de las acciones táctiles y la revisión
del propietario siguen siendo necesarias.
