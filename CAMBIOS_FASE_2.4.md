# Fase 2.4: muerte permanente, seleccion de jugadores, reasignacion de elementos y mejoras de nivel

Estado: **etapas A a E terminadas en codigo. NO se pudo compilar ni ejecutar aqui** (este entorno no tiene .NET ni Windows ni NuGet). Compila en Visual Studio y ejecuta **Ctrl+Shift+F12** (Debug) desde el menu principal: las secciones 9 a 12 son nuevas.

## Inspeccion previa (lo que ya existia y NO se toco)
- `DataBattle.ApplyTurn` ya marcaba `Alive = false`, ponia la vida en 0, quitaba el inventario y no daba recompensas al morir.
- `ActivePlayerSession` ya rechazaba jugadores muertos; `GetSelectablePlayers` / `PlayerSelector` ya solo listaban jugadores vivos.
- `Stats`, `Inventory` y `Shop` ya se cerraban solos sin jugador activo (`RequiresActivePlayer`); `DataShop` ya rechazaba compras de un jugador muerto.
- No hay claves foraneas en la base de datos: las referencias a elementos son enteros (`Enemy.ElementId`, `Item.Type`, `Moves.ElementId`, vinculos de `Element`). **No hay tablas, columnas ni migraciones nuevas.**

## Etapa A: estadisticas al subir de nivel
- Cada nivel subido: vida maxima, ataque y defensa suben **cada uno un valor aleatorio de 0 a 5** (una tirada por estadistica y por nivel; con 3 niveles de golpe son 9 tiradas, hasta +15 por estadistica).
- El aumento de vida maxima tambien se suma a la vida actual (**subir de nivel no cura**, solo agranda la reserva).
- Se guarda en la **misma transaccion** que la experiencia y el nivel (`DataBattle.ApplyTurn`): si el turno falla no cambia nada.
- Constantes en `ExperienceLogic`: `MinStatGainPerLevel = 0`, `MaxStatGainPerLevel = 5`; funcion `RollStatGains(niveles, Random)`.
- Se muestra en el registro de batalla ("Stats increased: +3 HP, +0 ATK, +5 DEF."), en el mensaje de victoria y en `lbLevelUp` de Stats (calculado con la diferencia entre la ultima lectura y la nueva).
- Archivos: `Modelo/StatGains.cs` (nuevo, no es tabla), `Negocio/ExperienceLogic.cs`, `Modelo/TurnCommit.cs`, `Modelo/TurnReport.cs`, `Datos/DataBattle.cs`, `Negocio/Combate.cs`, `Presentacion/Battle.cs`, `Presentacion/Stats.cs`.

## Etapa B: la tienda no se reactiva sola despues de una batalla
- **Causa:** la tienda solo se cerraba al empezar una batalla desde el boton del menu. Si despues de ganar se abria la tienda y se pulsaba **"New battle"** (o "Yes" en el mensaje de victoria), `Battle.Begin()` empezaba la batalla con la tienda abierta; al terminar, la tienda se volvia a habilitar sola.
- **Arreglo:** `Battle.Begin()` cierra la tienda y el CRUD de jugadores abiertos en un unico lugar (`CloseFormsBlockedByBattle`), sea cual sea el origen de la batalla. El menu ya no duplica esa logica. Al terminar hay que abrir la tienda otra vez.
- Defensa adicional: `Shop.OnDataChanged` se cierra sola si hay una batalla en curso.

## Etapa C: muerte permanente y seleccion de jugadores
### Como funciona la muerte permanente
1. El enemigo le quita vida en `DataBattle.ApplyTurn`. Si la vida llega a 0: `Hp = 0`, `Alive = false` y se borra su inventario (regla existente), todo en la transaccion del turno. **No recibe oro, EXP, nivel ni mejoras** en ese turno.
2. El combate termina de inmediato (`Outcome = Defeat`, el jugador sale de `BattleSession`).
3. `DataBattle.CommitTurn` llama a `ActivePlayerSession.ClearIfActive`: si era el jugador activo queda **deseleccionado y no se elige otro** automaticamente. Eso cierra Stats, Inventario y Tienda y actualiza el menu y los demas formularios por `DataSync`.
4. Mensaje: el registro dice "has died" y aparece un cuadro "<nombre> has died!..." explicando que la muerte es permanente y que hay que elegir otro jugador vivo.
5. Persiste en la base de datos (`Alive`). Al reiniciar el programa sigue muerto y no se puede seleccionar.

### Otros cambios
- `MainMenu.EnsureActivePlayer`: sin jugador vivo seleccionado muestra "You must select an alive player first." y deja elegir uno manualmente (Yes/No); si no hay jugadores vivos dice que no hay jugadores disponibles. Tienda, Inventario, Combate y Estadisticas pasan por ahi.
- **Restriccion desde la logica, no solo desde botones:** `SyncedForm.OnLoad` cierra cualquier formulario con `RequiresActivePlayer` si no hay jugador vivo; `Battle.Begin` y `DataBattle/DataShop` rechazan jugadores muertos o inexistentes.
- Comprar vida (o un objeto) con un jugador muerto devuelve `PlayerDead` y no lo revive ni cobra (ya funcionaba; ahora tiene prueba).
- Se mantiene: sin tienda ni PlayerCRUD con una batalla activa.
- `DataPlayer.NormalizeDeadPlayers` (llamado en `Program.Main`, con try/catch): corrige datos de versiones anteriores con `Alive = true` y 0 de vida (los marca muertos y quita su inventario, en una transaccion).
- `PlayerValidations`: un jugador nuevo no puede crearse con 0 de vida (seria un jugador muerto vivo).

## Etapa D: eliminar elementos reasignando enemigos y objetos
`DataElement.DeleteElement(id)` (ahora devuelve `ElementDeleteResult`) hace **todo en una sola transaccion**:
1. Busca el primer elemento (menor Id) distinto al eliminado. Si no hay otro: no elimina nada (`NoReplacement`) y el mensaje explica el motivo.
2. Reasigna a ese elemento los enemigos y objetos del elemento eliminado (**no se borran**). Tambien los `Moves` (tabla sin uso por ahora, pero con `ElementId`) para no dejar referencias invalidas.
3. Los vinculos de otros elementos (ventaja/resistencia/inmunidad) que apuntaban al eliminado pasan a apuntar a si mismos ("sin vinculo", como ya entendia `ElementMultipliers`); solo se cambia el campo afectado.
4. Elimina el elemento y confirma. Si algo falla se deshace todo (rollback) y no se avisa a los formularios; si sale bien se notifica `Elements | Enemies | Items`.
- `ElementCRUD`: valida primero (impide eliminar el ultimo), pide confirmacion indicando a que elemento se reasignara y muestra el resultado (cuantos enemigos/objetos se reasignaron).
- `ElementValidations.isElementDeletable` ya no exige "mas de 3 elementos" ni modifica datos antes de eliminar; solo exige que exista otro elemento. `unlinkElement` y `ValidateMinimumElements` se conservan pero ya no se usan al eliminar (`unlinkElement` modificaba elementos antes de saber si la eliminacion se haria).
- `ElementCRUD.failSafe` solo crea Grass/Water/Fire cuando **no hay ningun elemento** (antes lo hacia con 3 o menos y, con la nueva regla, se volverian a crear al abrir el formulario).

## Pruebas (Ctrl+Shift+F12, base de datos temporal; tu `rpg.db` no se modifica)
| Seccion | Casos |
|---|---|
| 9 Estadisticas de nivel | rango 0-5 y 0-15 (2000 tiradas), aparecen todos los valores 0-5, guardado junto al nivel, varios niveles, sin subida, turno fallido/jugador muerto/derrotado sin mejoras, formulario Stats, persistencia |
| 10 Muerte permanente | **1** muerte en combate; **2** `Alive = false`; **3** seleccionar muerto; **4** activo deseleccionado sin elegir otro; **5** abrir Stats/Inventario/Tienda/Batalla sin jugador activo; **6** reinicio; **7** comprar vida/objeto muerto; muerte desde el formulario de batalla; sin jugadores vivos; datos antiguos; jugador con 0 HP no se crea |
| 11 Tienda y batallas | tienda y PlayerCRUD se cierran con "New battle" y no vuelven al ganar; tienda nueva funciona; cierre defensivo |
| 12 Elementos | **8** elemento con varios enemigos/objetos; **9** solo otro elemento disponible; **10** ultimo elemento; **11** error con rollback (un trigger de SQLite hace fallar el borrado); **12** cero referencias invalidas tras cada paso; notificaciones; `failSafe` |

### Resultados en este entorno
| Prueba | Resultado |
|---|---|
| Compilacion / ejecucion del proyecto | **NO realizada** (sin .NET). |
| Balance de llaves/parentesis de todos los `.cs` | correcto |
| Metodos sin comentario (nuevos y existentes) | 0 |
| Secciones 9 a 12 de `SyncSelfTest` | **escritas y revisadas a mano, NO ejecutadas** |

## Errores encontrados y corregidos
1. Tienda abierta que se reactivaba sola tras una batalla iniciada desde "New battle" (etapa B).
2. `unlinkElement` modificaba elementos antes de eliminar, sin transaccion, y reseteaba los tres vinculos aunque solo uno apuntara al eliminado; su parte de enemigos no hacia nada (`enemy.ElementId = enemy.ElementId`).
3. `failSafe` recreaba 3 elementos al abrir el CRUD con 3 o menos elementos, incompatible con poder eliminar hasta dejar uno.
4. Se podia crear un jugador con 0 de vida (vivo pero sin vida).
5. La deseleccion del jugador muerto dependia de que alguna pantalla consultara al jugador activo; ahora es explicita.
6. `DataElement.DeleteElement` mostraba `MessageBox` desde la capa de datos (imposible de probar sin dialogos); ahora devuelve un resultado y el formulario muestra el mensaje.

## Pendiente / notas
- Compilar y ejecutar las pruebas en Visual Studio (si alguna falla, el mensaje indica la comprobacion exacta).
- Prueba manual: cerrar y abrir el programa de verdad tras una muerte, y recorrer los botones del menu sin jugador activo (el menu no es automatizable desde `SyncSelfTest`).
- Con un jugador en batalla, eliminar un elemento deja el enemigo en curso con un `ElementId` que ya no existe: el dano pasa a ser normal y se muestra "N/A" (no se pidio tratarlo).
- Orden de reasignacion: "primer elemento disponible" = el de menor Id distinto al eliminado.
- Las estadisticas de nivel no tienen tope (ATK/DEF/HP crecen sin limite hasta el nivel 99).
- La documentacion tecnica no se toco, como se pidio.
