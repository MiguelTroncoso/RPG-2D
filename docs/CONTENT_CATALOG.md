# Alpha 1.0 — Content Catalog

El contenido se genera en `Assets/Game/Config/AlphaOne` mediante
`AlphaOneContentBuilder`. Los IDs son estables y las definiciones son
ScriptableObjects de configuración; las reglas se convierten a modelos runtime.

## Conteos

| Catálogo | Cantidad |
| --- | ---: |
| Armas | 30 |
| Equipamiento | 30 |
| Consumibles | 20 |
| Materiales | 40 |
| Objetos de misión | 10 |
| Especiales | 20 |
| Total de objetos | 150 |
| Enemigos normales | 25 |
| Jefes/variantes | 8 |
| Tablas de loot | 33 |
| Recetas | 30 |
| NPC | 30 |

## Prefabs

El builder crea prefabs reutilizables para Player, NPC, Enemy, Boss, Loot,
Chest, ResourceNode, Portal, Checkpoint, Shop y QuestMarker. Cada prefab
mantiene la composición por capas: componentes de configuración serializada,
adaptadores runtime no persistentes y presentación separada.

## Economía e inventario

La sesión local mantiene 24 espacios y una lista de objetos equipados. Las
operaciones de compra, venta, equipamiento y crafting validan disponibilidad y
capacidad antes de modificar el estado. El oro se guarda en el DTO local y la
interfaz solo muestra el snapshot resultante.
