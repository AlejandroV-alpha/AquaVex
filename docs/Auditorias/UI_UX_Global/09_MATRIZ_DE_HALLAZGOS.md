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
| UI-TYP-001 | Salida | Descripción | Variantes de tracking y tamaño según longitud y peso sintético | Campos TMP y LobbyExitModalView | Barlow SemiCondensed | Baja | Documentar la excepción y probar anchuras | Salida actual | No | Bajo | Bajo |
| UI-COL-001 | Lobby | Fondo y etiquetas | Colores de rol repartidos entre constantes y serialización | LobbyPalette y anexo | Código y prefab | Media | Reusar tokens solo si el rol coincide | LobbyPalette | No | Medio | Medio |
| UI-FX-001 | Frontend | Halo | Unas capas usan PNG y otras anillos con caída | AngularMenuButton y DrawActiveHalo | Sprite y malla | Media | Compartir curva en perfiles compatibles | APLICAR y CERRAR SALA | No | Medio | Medio |
| UX-INT-001 | Frontend | Foco | Rutas de entrada separadas para TMP, ajuste y modales | FrontendModal, FrontendNavigator y presentadores | Input System / EventSystem | Media | Añadir regresión cruzada antes de consolidar | Foco de Cancelar y vuelta al origen | No | Medio | Medio |
| UX-INT-002 | Menú | Crear sala privada | En la muestra inducida, foco y hover se distinguen poco del brillo principal | Lámina F | AngularMenuButton y Button | Media | Repetir con entrada real. Si se confirma, delimitar foco con un trazo propio | Reflejo de foco en Cancelar de salida | No | Bajo | Bajo |

La prioridad refleja el impacto observado. No se confirmó un bloqueo crítico del flujo en las capturas; las recomendaciones de UX no equivalen a fallos reproducidos.

El hallazgo de foco y hover en Crear sala se conserva para la revisión de interacción de 2.6.4. La etapa 2.6.2.1 comparó los estados sin modificar las transiciones ni los mecanismos de entrada. [Resultados de botones](03_AUDITORIA_BOTONES_Y_PANELES.md#estandarización-de-botones-2621).
