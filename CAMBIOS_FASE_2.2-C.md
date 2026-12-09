# Fase 2.2-C: cierre del sistema de combate

## Cambios
| Archivo | Cambio |
|---|---|
| Negocio/CombatLogic.cs | `CalculateGoldReward`, `CalculateExpReward`, `ClampReward`, `MaxReward` y documentación de las fórmulas. |
| Negocio/Combate.cs | Calcula y guarda las recompensas al derrotar al enemigo; resultado (Victory/Defeat) decidido justo tras guardar el turno; protección contra turnos simultáneos; `Abort()` y `WasAborted`; liberación de `BattleSession` garantizada (una sola vez, nunca la de una batalla posterior); un error de base de datos cancela la batalla. |
| Modelo/TurnReport.cs | `GoldReward` y `ExpReward`. |
| Datos/DataBattle.cs | Oro y EXP solo se suman si el jugador sigue vivo (misma transacción del turno); la relectura/aviso posterior al commit ya no puede reportar un turno guardado como fallido (evitaba recompensas duplicadas); sumas protegidas contra desbordamiento. |
| Datos/DataPlayer.cs | `DeletePlayer` no elimina a un jugador en batalla. |
| Presentacion/Battle.cs y Battle.Designer.cs | Nuevo botón `btnNewBattle`; mensaje de victoria (enemigo y recompensas) con opción de nueva batalla; mensaje de derrota sin recompensas; no se puede salir hasta terminar; `Begin()` reutilizable y seguro ante excepciones; excepción en un turno = batalla cancelada sin recompensas y jugador liberado. |
| Presentacion/MainMenu.cs | PlayerCRUD bloqueado durante una batalla y cerrado al empezar una. Comentarios añadidos a métodos sin ellos. |
| Presentacion/PlayerCRUD.cs | Bloquea el borrado de un jugador en batalla. |
| Negocio/ActivePlayerSession.cs, ElementMultipliers.cs | Solo comentarios. |
| Presentacion/SyncSelfTest.cs | Nueva sección 7 (ver pruebas). |

Sin cambios de base de datos: no hay tablas, columnas ni migraciones nuevas.

## Fórmulas (estadísticas BASE del enemigo; total base = HP + ATK + DEF)
- Oro = (total base / 2) × (1 + 0.10 × (nivel enemigo − 1)), redondeo normal.
- EXP = (total base × nivel enemigo) / 2, redondeo normal.
- Mínimo 1, máximo 100 000 por recompensa.
- Ej.: total 30, nivel 1 → 15 oro / 15 EXP; nivel 10 → 29 oro / 150 EXP.
