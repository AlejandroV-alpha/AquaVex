# Matriz maestra

| ID | Pantalla | Elemento | Problema observado | Evidencia | Origen técnico | Prioridad | Acción recomendada | Referencia | Recurso nuevo | Riesgo | Esfuerzo |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| UI-ICO-001 | Lobby | Copiar código | Eslabón sustituido en 2.6.1.1 | Auditoría iconográfica | Image con CopyCodeIcon | Resuelto | Mantener las dos hojas tintables | Familia aprobada | No | Bajo | Bajo |
| UI-ICO-002 | Lobby | Conectado | Indicador de enlace con etiqueta visible | Auditoría iconográfica | Image con ConnectionIcon | Baja | Mantener el texto que aclara el estado real | Estado Conectado | No | Bajo | Bajo |
| UI-ICO-003 | Modales | X | Pictograma unificado. Persisten dos perfiles de superficie | CloseXIcon en los tres modales | LobbyModePlate y placa PNG de Unirse | Revisado | Conservar el bisel integrado de Unirse | X de Modalidad y Salida | No | Bajo | Bajo |
| UI-ICO-004 | Lobby y salida | Apagado | Semántica separada por rol | Auditoría iconográfica | PowerIcon y LeaveRoomIcon | Resuelto | Mantener la puerta para Client | Familia aprobada | No | Bajo | Bajo |
| UI-ICO-005 | Lobby | Mapa | Ancla centrada y acompañada por Arena Naval desde 2.6.1.2 | Auditoría iconográfica | Image con NavalAnchorIcon | Revisado | Conservar el rótulo del mapa actual | Arena Naval | No | Bajo | Bajo |
| UI-BTN-001 | Modales | CANCELAR | Modalidad y Salida tenían acabados secundarios distintos | Game View y LobbyModePlate | Perfil compartido desde 2.6.2.1 | Implementado | Mantener cajas y cortes propios. Unirse conserva AngularMenuButton | ExitCancel | No | Bajo | Bajo |
| UI-PNL-001 | Frontend | Placas | Perímetros y tratamientos distintos según el uso. Título y error de Unirse tenían marcas incrustadas | Game View, prefabs y perfiles de 2.6.2.2 | PNG, AngularPanel y LobbyModePlate | Implementado | Reutilizar los perímetros compatibles y conservar los acabados particulares. Controles muestra dos columnas y Unirse separa las marcas | Cabeceras de equipos y tarjetas del selector | Dos variantes estructurales limpias | Bajo | Medio |
| UI-TYP-001 | Salida | Descripción | Tallas y tracking distintos | Prueba TMP con ambos perfiles y caja de 724 px | Barlow SemiCondensed | Verificado | Mantener la excepción. El ajuste del Client produce dos líneas en Host | Salida actual | No | Bajo | Bajo |
| UI-COL-001 | Lobby | Navy modal, advertencia y cabecera B | Colores equivalentes repetidos y contraste menor de 3:1 junto al borde superior de los glifos naranjas | Comparación de valores, capturas y muestreo por fila | LobbyPalette y LobbyGlyph | Implementado | Compartir navy y ámbar. Reforzar la sombra de lectura solo en Equipo B | LobbyPalette y banda naranja existente | No | Bajo | Bajo |
| UI-FX-001 | Frontend | Halo | Tratamientos con alcances diferentes | Muestreo y lámina 2.6.3 | PNG y mallas | Verificado | Conservar DrawActiveHalo compartido, el alcance de los perfiles cortos y los PNG aprobados | Aplicar y Cerrar sala | No | Bajo | Bajo |
| UX-INT-001 | Menú y Controles | Navegación y Enter | Un abajo saltaba Ajustes y un Enter cerraba y reabría Controles | Entrada Windows y registro diagnóstico | Fallback OnGUI y módulo Input System | Corregido | Priorizar la acción activa y conservar las rutas específicas | [Regresión 2.6.4](05_AUDITORIA_INTERACCION.md#validación-de-interacción-264) | No | Bajo | Bajo |
| UX-INT-002 | Menú | Crear sala privada | Hover y foco eran difíciles de distinguir en Windows | Lámina de interacción a partir del ejecutable y contraste local 9,0:1 a ambas resoluciones | AngularMenuButton, Button y reflejo local | Corregido | Mostrar un reflejo interior exclusivo de la instancia que tiene foco | [Regresión 2.6.4](05_AUDITORIA_INTERACCION.md#validación-de-interacción-264) | No | Bajo | Bajo |

La prioridad refleja el impacto observado. No se confirmó un bloqueo crítico del flujo en las capturas; las recomendaciones de UX no equivalen a fallos reproducidos.

La etapa 2.6.4 confirmó ambos hallazgos con entrada de Windows. La cobertura detallada y los pendientes se registran en la [auditoría de interacción](05_AUDITORIA_INTERACCION.md#validación-de-interacción-264).

## Hallazgos de la validación 2.6.5

| ID | Problema | Prioridad | Corrección | Evidencia | Estado |
| --- | --- | --- | --- | --- | --- |
| UX-INT-003 | Enter abría y enviaba Unirse con una sola entrada | Media | El módulo UI tiene prioridad para las teclas de Submit enlazadas | F03 y F05 | Corregido |
| UX-INT-004 | Salir tenía foco y recibía el clic, pero carecía de acción | Media | Enlace del botón a la salida normal del jugador | F13 | Corregido |
| UX-INT-005 | Retorno de IMGUI sin foco inicial | Baja | Restablecer el foco del menú si falta una selección activa | F18 | Corregido |

[Validación y evidencias por caso](12_VALIDACION_GLOBAL_FRONTEND.md).
