# Validación global del frontend 2.6.5

## Objetivo y entorno

Validación visual, técnica y funcional de las nueve interfaces del frontend sobre `dev`, base `4f006b7 — 28 fix: refine frontend interaction and keyboard navigation`. El árbol de trabajo estaba limpio al iniciar. Se usaron Unity 6000.5.6f1, Game View, Input System, uGUI, Photon Fusion y un build de desarrollo Windows x64. Se consultaron los diez mockups y la auditoría existente, incluyendo los perfiles de 2.6.1.2 a 2.6.4.

Las escenas se arrancaron desde Bootstrap. Las pruebas de preferencias usaron un nombre de producto separado en una copia de QA para aislar PlayerPrefs. Los registros de entrada, el contador de solicitudes y el punto de espera controlada se ejecutaron desde esa copia. La simulación detuvo un intento de Client después de crear el Runner y antes de invocar StartGame, y provocó un fallo controlado al liberar la espera. Las uniones ulteriores y la réplica Host/Client usaron Photon Fusion real.

## Resultado visual

Se inspeccionaron las nueve interfaces capturadas a 1920 × 1080 y 1366 × 768 y las muestras de lobby inicial, incompleto, sin equipo, preparado y por modalidad. La ocupación completa y los casos tipográficos se obtuvieron con previsualización. Controles conserva sus dos columnas y los modales conservan su jerarquía. Título y error de Unirse utilizan las dos placas limpias con las marcas como capas independientes.

Los 33 hashes y GUID coinciden con la familia aprobada. Se compararon 504 mediciones de instancias de iconos con 2.6.4, sin diferencias en sprite, caja, posición o tamaño óptico. En la muestra de nombres duplicados de 15 W a 1366 × 768, la tinta de las filas medía 149,51 px en 150,79 px y 157,99 px en 159,33 px disponibles. Los estados ACTUAL, LLENO, Listo y Esperando al anfitrión conservaron su composición. Las 22 muestras locales de contraste alcanzaron su objetivo. La muestra central de Equipo B dio 4,08:1 en ambas resoluciones, frente a un objetivo de 3:1. La revisión de 2.6.3 conserva la medición de mínimos por fila.

## Defectos y correcciones

| ID | Prioridad | Reproducción | Corrección |
| --- | --- | --- | --- |
| UX-INT-003 | Media | Al abrir Unirse con Enter, la ruta del menú podía cambiar el foco antes de que Input System agotara la misma entrada. El campo recibía un envío vacío y mostraba el error al abrir. | El menú consulta si Submit tiene un binding activo para la tecla física antes de ejecutar su vía auxiliar. Ajustes reutiliza esa misma comprobación. |
| UX-INT-004 | Media | Salir recibía foco y clic, pero el botón carecía de acción persistente. El proceso seguía abierto. | El botón existente invoca el cierre normal del jugador. |
| UX-INT-005 | Baja | El retorno desde IMGUI dejaba el menú sin selección inicial. Se observó tras la desconexión de una sala real. | Al reactivarse, el menú recupera el foco inicial cuando falta una selección activa. |

La ruta pública conserva IMGUI. El único cambio serializado enlaza Salir a su acción. Se conservaron disposiciones, hitboxes, recursos y reglas multijugador.

## Resultados técnicos

El examen serializado de nueve prefabs del frontend registró 1.628 referencias resueltas y cero ausencias o componentes con script perdido. Unity compiló y ejecutó las 48 pruebas EditMode. Build Windows x64 de desarrollo con 0 errores y 0 avisos. El registro de inicio del Editor contiene un aviso de autenticación de licencias externo al código del proyecto. Game View y los registros de juego se evaluaron por separado.

## Matriz de pruebas

| ID | Pantalla | Escenario | Resolución | Método | Resultado esperado | Resultado obtenido | Estado | Evidencia |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| V01 | Menú | Arte aprobado, iconos, botones y foco | Ambas | Game View e inspección visual | Conservar perfiles | Composición y medidas conservadas | Aprobado | 01 |
| V02 | Unirse | Error, título y placa limpia | Ambas | Game View e inspección visual | Texto legible y composición estable | Placas limpias y capas independientes | Aprobado | 02 |
| V03 | Ajustes | Tres placas, valor y acabado de botones | Ambas | Game View e inspección visual | Conservar acabados | Perfiles conservados | Aprobado | 03 |
| V04 | Controles | Dos columnas y retorno | Ambas | Game View e inspección visual | Separación estable | Dos columnas legibles | Aprobado | 04 |
| V05 | Lobby Host | Modos, nombres, cupos, equipos y disponibilidad | Ambas | Previsualización del Editor | Jerarquía y legibilidad | Estados de referencia y contraste conservados | Aprobado | 05 y TSV |
| V06 | Lobby Client | Identidad local, espera pasiva y equipos llenos | Ambas | Previsualización del Editor | Indicadores correctos | ACTUAL y LLENO distinguibles. espera sin halo activo | Aprobado | 06 y TSV |
| V07 | Modalidad | ACTUAL, borrador y confirmar | Ambas | Previsualización del Editor | Selección diferenciada | Borrador, foco y modalidad confirmada distinguibles | Aprobado | 07 |
| V08 | Cerrar sala | Advertencia y acción del Host | Ambas | Previsualización del Editor | Textos y símbolos por rol | Composición conservada | Aprobado | 08 |
| V09 | Salir de la sala | Advertencia y acción del Client | Ambas | Previsualización del Editor | Textos y símbolos por rol | Composición conservada | Aprobado | 09 |
| F01 | Menú | Bootstrap y secuencia ↓ tras cerrar Unirse | Ambas | Entrada nativa de Windows | Unirse → Ajustes | Se mantuvo un paso con una sola entrada | Aprobado | Flujo nativo |
| F02 | Menú | Hover, foco, pulsación y bloqueo | Ambas | Entrada nativa de Windows y bloqueo inducido | Foco visible e independiente | Sin activación al mover foco o pulsar bloqueado | Aprobado | Windows/Final* |
| F03 | Unirse | Abrir por Enter | Ambas | Entrada nativa de Windows | Abrir sin enviar | Cero solicitudes y sin error prematuro tras corregir | Aprobado | UnirseQA* |
| F04 | Unirse | Vacío, corto, inválido, límite de escritura y pegado excesivo | 1920 × 1080 | Entrada nativa de Windows | Validación y texto según contrato | Un envío por cada Enter de validación, límite de 8 y pegado no truncado | Aprobado | UnirseQA1920 |
| F05 | Unirse | Enter repetido, clic repetido, mezcla, fondo y Escape en espera | Ambas | Entrada nativa de Windows con espera de QA | Un intento, Runner y modal. fondo bloqueado | Un intento observado y un Runner y modal activos. fallo controlado liberó a 0 Runners | Aprobado | Capturas de espera y traza |
| F06 | Unirse | Reintento real con sala inexistente | 1920 × 1080 | Entrada nativa y Photon Fusion real | Error de sala inexistente y recuperación | GameNotFound, cero Runners y foco restaurado | Aprobado | UnirseQA1920 |
| F07 | Unirse | Escape, X, Cancelar, Tab y Mayús+Tab | Ambas | Entrada nativa de Windows | Cerrar y recuperar el foco | Se restauró el foco y el fondo no recibió el clic | Aprobado | Flujo nativo |
| F08 | Controles | Volver mediante Enter, Escape y clic | Ambas | Entrada nativa de Windows | Volver una vez a Ajustes | Foco restaurado en Consultar controles sin reapertura | Aprobado | Traza Controles |
| F09 | Modalidad | Confirmar, cancelar, exclusividad y variantes incompatibles | Host 1920 × 1080 y Client 1366 × 768 | Photon Fusion real, uGUI, clic nativo y EditMode | Cambios replicados y foco restaurado | Réplica 2v2, 3v3 y 1v1. incompatibilidad y bloqueo cubiertos por EditMode | Aprobado | Host2651 y Client2651 |
| F10 | Salida | Cancelar, salida individual, reintegración y cierre de Host | Host 1920 × 1080 y Client 1366 × 768 | Photon Fusion real, uGUI y entrada de Windows | Foco inicial seguro, bloqueo y limpieza | Foco Cancelar, regreso a Salir, bloqueo visible y cero Runners finales | Aprobado | Host2651 y Client2651 |
| F11 | Lobby | Equipos y disponibilidad replicados por rol | Host 1920 × 1080 y Client 1366 × 768 | Photon Fusion real y uGUI | Cambios de estado y pictogramas correctos | Cambios observados y confirmados en ambos procesos | Aprobado | Host2651 y Client2651 |
| F12 | Ruta pública | Unir por Enter con código real en minúsculas y espacios externos | 1920 × 1080 | Entrada nativa de Windows y Photon Fusion real | Un intento, entrada por IMGUI y LobbyScreen inactiva | Una llamada al servicio, IMGUI en Host y Client, cero Runners después de salir | Aprobado | RutaPublica |
| F13 | Menú | Salir del juego | 1920 × 1080 | Entrada nativa de Windows | Cierre normal del jugador | El botón cerró el proceso con código 0 en seis ejecuciones | Aprobado | AjustesQA0–5 |
| F14 | Ajustes | Nombre de 2 y 15 caracteres, guardar, reabrir, descartar y reiniciar | 1920 × 1080 | Entrada nativa y PlayerPrefs aislado | Persistencia sin reemplazar el valor con borradores | Se guardaron ÁB y 15 W. Se rechazó un carácter, se descartó el borrador y el último nombre persistió en cinco arranques | Aprobado | Validacion-persistencia-y-Photon.txt |
| F15 | Ajustes | Volumen 0, 5, 50, 80 y 100 % | 1920 × 1080 | Entrada nativa y estado de Unity | Coincidencia de slider, texto, valor aplicado y persistido antes y después del reinicio | Los cinco valores coincidieron con AudioListener.volume y PlayerPrefs. El slider guarda al cambiar | Aprobado | Validacion-persistencia-y-Photon.txt |
| F16 | Unirse | Reintento real de la sala inexistente tras fallo controlado | 1366 × 768 | Entrada nativa y Photon Fusion real | Un nuevo intento y retorno con cero Runners | GameNotFound, 0 Runners y foco restaurado con Enter sobre el campo | Aprobado | Reintento-1366.txt |
| F17 | Sesión 2.7 | Cuatro y seis participantes reales y transición integral pública | — | — | Validación reservada a 2.7 | Alcance diferido | No aplicable | AV-06-14 |
| F18 | Ruta pública | Regreso al menú tras desconectar | 1920 × 1080 | Photon Fusion real, cierre inducido y teclado nativo | Recuperar foco y navegar | JoinByCode recibió el foco y ↓ fue a Ajustes | Aprobado | Cierre-validacion.txt |
| F19 | Ajustes | Selección, pegado, exceso y borrador | 1920 × 1080 | Entrada nativa de Windows | Pegado válido completo y rechazo íntegro de exceso | Vela se pegó completa. El exceso se rechazó y el borrador se descartó | Aprobado | Pegado-nombre.txt |
| F20 | Modalidad y Cerrar sala | X, Escape, Tab, borrador y fondo | 1920 × 1080 | Photon Fusion real y entrada nativa de Windows | Cancelar sin aplicar o desconectar, restaurar foco | Foco Mode1, Tab sin aplicar, fondo bloqueado, borrador descartado y cierre por X del Host con el mismo Runner | Aprobado | Cierre-validacion.txt |
| F21 | Ajustes | Pegado nativo del nombre | 1366 × 768 | Entrada nativa de Windows | Pegar un nombre válido y rechazar el exceso íntegramente | Ctrl+V insertó Vela con contador 4/15. El intento de 16 caracteres mostró un aviso y conservó Vela y 4/15 | Aprobado | [Válido](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex265/Windows/CierreNombre1366/Valido.png>) y [exceso](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex265/Windows/CierreNombre1366/Exceso.png>) |
| F22 | Salir de la sala | Clic en X del Client | 1366 × 768 | Entrada nativa de Windows y Photon Fusion real | Cerrar modal, conservar sala y recuperar foco | La traza del Client pasó de Cancel a Close y luego a Leave con el modal cerrado. Ambos procesos conservaron sus Runners, el código y los dos participantes | Aprobado | [Client](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex265/Windows/CierreClientX1366/trace.txt>) y [Host](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex265/Windows/CierreHostX/trace.txt>) |
| T01 | Frontend | 48 casos EditMode | — | EditMode | Suite en verde | 48/48 | Aprobado | EditMode.xml |
| T02 | Frontend | Build Windows x64 y Bootstrap | Ambas | Build de desarrollo y ejecución | Compila, arranca Frontend | 0 errores y 0 avisos | Aprobado | Build-Windows.txt |
| T03 | Frontend | Metadatos, referencias serializadas y recursos | — | AssetDatabase y SHA-256 | Sin ausencias. sprites intactos | 9 prefabs comprobados, 1.628 referencias antes de enlazar Salir, 33 hashes y GUID conservados | Aprobado | Referencias.json e Iconos.csv |
| T04 | Frontend | Consola y Player.log | — | Inspección de registros | Sin errores de interacción o referencias | Sin excepciones nuevas de interacción. Línea de licencia del Editor y cierres de red esperados registrados | Aprobado | Editor.log y Player.log |
| T05 | Repositorio | Git y Git LFS | — | Inspección técnica | Sin errores de whitespace o archivos de arte intervenidos | diff --check correcto y LFS consultado sin objetos preparados ni por enviar | Aprobado | Comprobaciones Git |

## Resultados funcionales y límites

El nombre válido con acento y el nombre ancho de 15 caracteres se guardaron y se recuperaron al volver a Ajustes. El último nombre sobrevivió a cada uno de los cinco reinicios completos. Salir terminó el ejecutable con código 0. El volumen guarda al mover el slider. Al cerrar y reiniciar sin pulsar Guardar en Identidad, el valor persistió. Para 0, 5, 50, 80 y 100 %, el valor aplicado en `AudioListener.volume`, PlayerPrefs, el slider y el porcentaje coincidieron antes y después del reinicio.

La espera controlada fue reproducible en ambas resoluciones con entradas reales del sistema. Se registraron cuatro Enter, cuatro clics, tres secuencias mixtas, clics de fondo y Escape durante el intento. El servicio observó una solicitud y un Runner. El formulario mantuvo un modal y el bloqueo de cierre. Al liberar la espera se recuperó con cero Runners y un error controlado. El siguiente intento alcanzó Photon y obtuvo `GameNotFound`. La unión con un código real en minúsculas y con espacios externos se verificó por separado.

El contraste evaluado corresponde a muestras locales y no a certificación de accesibilidad. La validación con dos participantes verificó el comportamiento de red y el intercambio de modalidad. La ocupación completa 2v2 y 3v3 de los casos visuales procede del Editor. La validación de los distintos mecanismos de cancelación combina entrada nativa, automatización uGUI y cobertura EditMode. Las dos comprobaciones nativas pendientes se completaron a 1366 × 768.

## Evidencias

- [Nueve capturas Full HD](<C:/Users/aleja/OneDrive/Desktop/AquaVex_Revision_2.6.5/1920x1080/>)
- [Nueve capturas HD](<C:/Users/aleja/OneDrive/Desktop/AquaVex_Revision_2.6.5/1366x768/>)
- [Persistencia, espera, contraste y pruebas](<C:/Users/aleja/OneDrive/Desktop/AquaVex_Revision_2.6.5/Pruebas/>)
- [Registro completo de Windows](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex265/Windows/Events.txt>) y [log del Editor](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex265/Editor.log>)

## Pendientes y recomendación

No quedaron defectos críticos o altos identificados en el alcance ejecutado. Las nueve vistas y los perfiles visuales permanecen estables. La revisión visual externa fue aprobada. Quedaron completadas las dos comprobaciones finales de la auditoría. AV-01-14 y AV-06-14 siguen abiertas. La etapa 2.7 conserva la activación pública, la sustitución de IMGUI, los grupos reales de cuatro y seis participantes, la transición integral desde el lobby público a NavalArena y el retorno, la revisión de herramientas temporales y el cierre de las tareas multijugador.

## Resumen final

| Área | Total | Ejecutadas | Aprobadas | Fallidas | Bloqueadas | No ejecutadas | No aplicables |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Visual | 9 | 9 | 9 | 0 | 0 | 0 | 0 |
| Funcional | 22 | 21 | 21 | 0 | 0 | 0 | 1 |
| Técnica | 5 | 5 | 5 | 0 | 0 | 0 | 0 |
| **Total** | **36** | **35** | **35** | **0** | **0** | **0** | **1** |

La comprobación técnica EditMode agrupa 48 pruebas previamente ejecutadas. El cierre solo repitió F21 y F22. En F22, el verificador automático inicial leyó el Client antes de que la traza incluyera el identificador del Runner. La comparación de las muestras completas de Host y Client antes y después del clic confirmó el resultado.
