# H12 — Inventario RPG y loot

## Inventario

`InventoryModel` mantiene 24 espacios, stacks con límite configurable,
categoría, rareza, descripción y slot de equipamiento. El
`EquipmentLoadoutModel` expone seis slots: reliquia, arma, escudo, casco,
armadura y botas.

Los objetos se definen como ScriptableObjects en
`Assets/Game/Config/Sprint2/Assets`: Poción menor, Espada oxidada, Escudo de
madera, Cristal azul, Carne de lobo y Fragmento de Nara. El panel provisional
muestra cantidad, rareza y descripción; el botón EQUIPAR equipa el primer objeto
compatible y actualiza el loadout.

## Loot y persistencia

`LootTableModel` mantiene probabilidades configurables fuera de
`MonoBehaviour`. Lobo, Gólem y Guardián de las minas entregan oro y objetos
según sus tablas. El inventario y el equipamiento se guardan en `SaveGameData`
v2; los archivos v1 se migran en memoria sin romper las partidas anteriores.

## Validación

EditMode cubre stacks, rarezas, slots, equipamiento y round-trip de persistencia.
PlayMode verifica la escena Sprint 2 y la compatibilidad con las regresiones
H3–H10. La interfaz sigue siendo provisional y no pretende ser el inventario
final de producción.
