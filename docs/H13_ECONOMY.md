# H13 — Economía y comerciantes

## Oro

`GoldWalletModel` centraliza ganar, gastar, saldo y rechazo de gastos
insuficientes. El HUD muestra el saldo y los eventos `GoldChangedEvent` disparan
guardado automático. Una partida nueva comienza con 25 de oro; partidas
existentes conservan el saldo persistido.

## Comerciante y recompensas

Lía Monedaclara reutiliza el sistema de interacción de NPC. Cerca del
comerciante, COMPRAR adquiere el primer objeto del stock y VENDER entrega el
valor configurado del primer objeto del inventario. Las compras sin saldo o sin
espacio fallan sin perder oro.

Las misiones pueden entregar XP, oro y un objeto. Las recompensas H11 alimentan
el `H6ProgressionModel` existente y el guardado local, manteniendo la
compatibilidad con las recompensas H5.

## Límites actuales

La economía es local y de demostración: no incluye backend, mercado entre
jugadores, inflación dinámica, tienda online ni monetización. Esos sistemas
quedan fuera de este sprint.
