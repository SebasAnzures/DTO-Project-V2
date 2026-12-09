# Fase 2.3: estadisticas y progresion de experiencia

Estado: **etapas A, B y C terminadas** (nucleo de experiencia, formulario Stats, pruebas y cierre).

## Como se guardan el nivel y la experiencia (inspeccion previa)
- Tabla `Characters` (herencia TPH de EF Core): `Nivel`, `Exp`, `Gold`, `MaxHp`, `Alive` ya existian. **No hay columnas ni migraciones nuevas.**
- La unica fuente de experiencia es `DataBattle.ApplyTurn` (recompensa de la fase 2.2-C). Antes sumaba `Exp` pero nunca cambiaba `Nivel`.
- `Stats` ya existia como formulario parcial (nombre, nivel, EXP, oro, vida, ATK, DEF, estado y boton de cambio de jugador).

## Etapa A: formula y subida de nivel
### Formula (Negocio/ExperienceLogic.cs)
`EXP necesaria (nivel n -> n+1) = round(ExpBase * n ^ ExpExponent)`, con `ExpBase = 30`, `ExpExponent = 1.5`, `MaxLevel = 99`.
Los tres parametros son constantes en `ExperienceLogic`; cambiarlas cambia toda la progresion.

| Nivel n | EXP necesaria | Recompensa tipica* | Victorias para subir |
|---|---|---|---|
| 1 | 30 | 15 | 2.0 |
| 2 | 85 | 30 | 2.8 |
| 3 | 156 | 45 | 3.5 |
| 5 | 335 | 75 | 4.5 |
| 10 | 949 | 150 | 6.3 |
| 20 | 2 683 | 300 | 8.9 |
| 50 | 10 607 | 750 | 14.1 |
| 98 | 29 105 | 1 470 | 19.8 |

\* Recompensa de `CombatLogic.CalculateExpReward` = (total base del enemigo x nivel del enemigo) / 2, con un enemigo de total base 30 y del mismo nivel que el jugador.

Por que estos valores: la recompensa crece linealmente con el nivel del enemigo (que es casi el del jugador), asi que con exponente 1.5 las victorias necesarias crecen como `2 * raiz(n)`: los primeros niveles se alcanzan rapido (2 victorias), los altos cuestan mas sin ser inalcanzables, y el costo nunca se repite entre niveles consecutivos.

### Subida de nivel (`ExperienceLogic.AddExperience`)
Suma la EXP ganada y, mientras alcance para el siguiente nivel, descuenta su costo y sube un nivel. Conserva la sobrante, sube varios niveles si hace falta y se detiene en `MaxLevel` (alli la EXP se sigue acumulando, no se pierde).

### Integracion con el combate (sin segundo sistema de experiencia)
- `DataBattle.ApplyTurn`: la EXP ganada y la subida de nivel se calculan y guardan **en el mismo guardado/transaccion** que el oro y la vida del turno. Un turno solo se guarda una vez, asi que no puede subir de nivel dos veces; si falla, no se guarda nada.
- `TurnCommit` devuelve `LevelsGained` y `NewLevel`; `Combate` los pasa a `TurnReport` y agrega una linea al registro de batalla; `Battle` agrega "Level up!" al mensaje de victoria.
- Los demas formularios se refrescan con el `DataSync.Notify(Players)` que ya enviaba `CommitTurn`.

### Archivos de la etapa A
| Archivo | Cambio |
|---|---|
| Negocio/ExperienceLogic.cs | **Nuevo.** Formula, parametros y `AddExperience`. |
| Modelo/ExperienceResult.cs | **Nuevo.** Resultado del calculo (no es tabla). |
| Datos/DataBattle.cs | `ApplyTurn` usa `ExperienceLogic` y sube el nivel en la misma transaccion. |
| Modelo/TurnCommit.cs, Modelo/TurnReport.cs | Campos `LevelsGained` y `NewLevel`. |
| Negocio/Combate.cs | Propaga la subida de nivel y la anota en el registro. |
| Presentacion/Battle.cs | El mensaje de victoria muestra la subida de nivel. |

### Verificacion de la etapa A
- La logica pura (`ExperienceLogic` junto con `CombatLogic`) se compilo y probo por separado con .NET 10: **20/20 comprobaciones correctas** (EXP insuficiente, exacta, sobrante, varios niveles, nivel maximo, desbordamiento, datos invalidos, EXP total conservada, curva estrictamente creciente).
- Revision sintactica con Roslyn de todos los archivos modificados: sin errores.
- **No se pudo compilar el proyecto WinForms completo en este entorno** (no hay acceso a NuGet para restaurar EF Core/Windows Forms): abrelo en Visual Studio y compila una vez para confirmar.

## Etapa B: formulario de estadisticas y cambio de jugador
`Presentacion/Stats.cs` y `Stats.Designer.cs` (se conservan todos los nombres de controles existentes; `lbValExp` sigue mostrando solo la EXP actual).

| Elemento | Descripcion |
|---|---|
| `lbValName`, `lbValLevel` | Nombre y nivel (con "(max)" en el nivel maximo). |
| `lbValExp` / `lbValExpNeeded` | EXP actual y EXP necesaria para el siguiente nivel (`ExperienceLogic.GetExpForNextLevel`; "max level" en el tope). |
| `pbExp` + `lbValExpPercent` | **Nuevos.** Barra y porcentaje de progreso (`ExperienceLogic.GetProgressPercent`). Maximo = EXP necesaria; el valor nunca supera el maximo, aunque haya datos antiguos con EXP de sobra. |
| `lbValGold`, `lbValHp` (vida actual / maxima), `lbValAtk`, `lbValDef`, `lbValStatus` | Oro, vida, ataque, defensa y estado (Alive / Dead). |
| `lbLevelUp` | **Nuevo.** "Level up! Now level N." en verde cuando el jugador mostrado sube de nivel; desaparece en la siguiente actualizacion sin subida o al cambiar de jugador. |
| `btnChange` | Abre el selector (solo jugadores con `alive` verdadero). |

- Todo se lee de la base de datos para el jugador activo en cada actualizacion; el formulario se refresca solo por `DataSync` (`Players` y `ActivePlayer`), asi que tambien refleja las victorias sin reiniciar el programa.
- Cambio de jugador: nueva regla unica `ActivePlayerSession.CanChangeActivePlayer()` (falso mientras exista **cualquier** batalla). `Stats.btnChange_Click` y `PlayerSelector.btnSelect_Click` la usan y avisan con un mensaje; `SetActivePlayer` sigue rechazando jugadores muertos o inexistentes.
- Al cambiar de jugador se actualizan todos los formularios con el mecanismo `DataSync.ActivePlayer` existente.

### Archivos de la etapa B
| Archivo | Cambio |
|---|---|
| Presentacion/Stats.cs, Stats.Designer.cs | EXP necesaria, barra, porcentaje, aviso de subida de nivel y bloqueo del cambio en batalla. |
| Negocio/ExperienceLogic.cs | `GetProgressPercent`. |
| Negocio/ActivePlayerSession.cs | `CanChangeActivePlayer`. |
| Presentacion/PlayerSelector.cs | Usa `CanChangeActivePlayer` (bloquea con cualquier batalla activa). |

### Verificacion de la etapa B
- `GetProgressPercent` probado por separado (0 %, 50 %, 96 % sin redondeo a 100, EXP de sobra, nivel maximo, EXP negativa, desbordamiento): 27/27 comprobaciones correctas en total junto con la etapa A.
- Revision sintactica con Roslyn y verificacion cruzada de que cada control usado en `Stats.cs` existe en el Designer y que los `TabIndex` no se repiten.
- El formulario no se pudo ejecutar aqui (ver nota de la etapa A); la prueba visual queda para Visual Studio / etapa C.

## Etapa C: pruebas, comentarios y cierre
### Comentarios (regla 8)
Se revisaron los 51 archivos `.cs` (sin Designer ni Migrations) con Roslyn: **111 metodos no tenian comentario** y ahora todos lo tienen (una linea `//` antes de cada metodo, estilo existente). Solo se agregaron lineas de comentario en: ItemCRUD, EnemyCRUD, ElementCRUD, PlayerCRUD, Inventory, Shop, SyncedForm, PlayerSelector, Stats, dataItem, DataEnemy, DataInventory, DataElement, DataSync, EnemyValidations, ElementValidations, ItemValidations, AppDbContext y SyncSelfTest. No se cambio ninguna linea de codigo en esos archivos.

### Pruebas automaticas nuevas: `SyncSelfTest.RunExperienceTests` (seccion 8)
Se ejecutan en Debug con **Ctrl+Shift+F12** desde el menu principal, sobre una base de datos temporal (tu `rpg.db` no se modifica).

| # | Caso pedido | Que comprueba |
|---|---|---|
| 1 | EXP insuficiente | 29 EXP en nivel 1 -> nivel 1, 29 EXP, sin aviso de subida |
| 2 | EXP exacta | 30 EXP -> nivel 2, 0 EXP |
| 3 | EXP que supera | 10 + 35 -> nivel 2 con 15 EXP sobrantes |
| 4 | Varios niveles | 278 EXP -> nivel 4, 7 sobrantes, 3 niveles reportados |
| 5 | Cambio de jugador | Stats abierto con A (nivel 1, 15/30) y luego B (nivel 3, 100/156, 64 %): se actualizan nombre, nivel, EXP, EXP necesaria, barra y vida |
| 6 | Jugador muerto | `SetActivePlayer` lo rechaza, el activo no cambia y no aparece en la lista del selector |
| 7 | EXP tras ganar una batalla | Combate real: 24 + 6 EXP -> nivel 2 con 0 EXP, guardado en BD, linea "leveled up" en el registro |
| 8 | Sincronizacion | Stats ya abierto muestra nivel, EXP, EXP necesaria, barra y aviso sin reiniciar; se notifica `Players` |
| 9 | Persistencia | Se cierran las conexiones y se relee la base de datos: nivel y EXP intactos |

Adicionales: formula y calculo puro, cambio bloqueado con una batalla activa (y permitido al terminar), un turno fallido o un jugador muerto no dan EXP, un jugador derrotado en el mismo turno no recibe EXP, una batalla terminada no acepta otro turno (no hay doble subida), una segunda victoria sin subida solo suma EXP y oculta el aviso, y no quedan suscripciones sin liberar.

### Resultados obtenidos en este entorno
| Prueba | Resultado |
|---|---|
| Logica pura (`ExperienceLogic` + `CombatLogic`) compilada y ejecutada con .NET 10 | **27/27 correctas** |
| Revision sintactica Roslyn de los 51 archivos `.cs` del proyecto | **sin errores** |
| Metodos sin comentario | **0** |
| Seccion 8 de `SyncSelfTest` (base de datos y formularios) | **escrita y revisada a mano contra el codigo, pero NO ejecutada aqui** |

### Limitaciones y pendientes
- **No se pudo compilar ni ejecutar el proyecto WinForms/EF Core en este entorno** (sin acceso a NuGet ni a Windows). Compila una vez en Visual Studio y ejecuta Ctrl+Shift+F12 para confirmar la seccion 8; si algo falla, el mensaje indica la comprobacion exacta.
- La subida de nivel **solo cambia nivel y EXP**: no sube HP/ATK/DEF ni cura (no se pidio). Como los enemigos escalan con el nivel del jugador (+10 % por nivel), conviene decidir en una fase posterior si cada nivel da mejoras de estadisticas.
- `MaxLevel = 99`: en el tope la EXP se sigue acumulando (no se pierde) y la barra queda llena.
- Un jugador con datos antiguos (EXP mayor que la necesaria) se normaliza en su siguiente victoria; mientras tanto la barra se muestra al 100 %.
- `ActivePlayerSession.SetActivePlayer` mantiene su regla anterior (solo bloquea si el jugador activo esta en batalla); la regla estricta de "ninguna batalla activa" esta en `CanChangeActivePlayer`, usada por Stats y PlayerSelector, que son los unicos puntos de entrada del usuario.
- La prueba de persistencia simula el reinicio cerrando las conexiones; abrir y cerrar el programa de verdad sigue siendo una prueba manual.
- **Observacion fase 2.4:** `DataBattle.ApplyTurn` (de la fase 2.2-C) ya implementa la muerte permanente (`Alive = false` y perdida del inventario). No se toco porque ya funcionaba; **no** se implemento la reasignacion de elementos eliminados (fase 2.4).
