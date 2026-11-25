# Matriz maestra

| ID | Pantalla | Elemento | Problema observado | Evidencia | Origen técnico | Prioridad | Acción recomendada | Referencia | Recurso nuevo | Riesgo | Esfuerzo |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| UI-ICO-001 | Lobby | Copiar código | Forma de eslabón indica enlace | Recorte D y Shape.Copy | LobbyGlyph | Alta | Dos hojas superpuestas | Pictograma de Unirse como ejemplo de semántica de enlace | Geometría | Bajo | Bajo |
| UI-ICO-002 | Lobby | Conectado | Dos puntos genéricos requieren la etiqueta | Recorte D y Shape.Connection | LobbyGlyph | Baja | Conservar texto y evaluar red | Estado Conectado | Opcional | Bajo | Bajo |
| UI-ICO-003 | Modales | X | Trazo TMP y trazo de malla resuelven el mismo significado | CloseLabel y Part.Close | JoinRoomModal / LobbyModeDecoration | Media | Adoptar geometría común | X de salida | No | Medio | Bajo |
| UI-ICO-004 | Lobby y salida | Apagado | Variantes de arcado con semántica diferente según rol | Shape.Power y ExitPower | Dos mallas | Media | Compartir geometría y decidir metáfora de Client | ExitPower | Opcional | Bajo | Bajo |
| UI-ICO-005 | Lobby | Mapa | Ancla expresa temática antes que cartografía | Recorte D y rótulo Arena Naval | LobbyGlyph | Baja | Conservar rótulo; evaluar icono si se amplía catálogo | Shape.Map como candidato técnico | No | Bajo | Bajo |
| UI-BTN-001 | Modales | CANCELAR | Diferentes perfiles, tamaños ópticos y cheurones para acción equivalente | Comparativa E y prefabs | Image y LobbyModePlate | Media | Compartir perfil de estado con cajas independientes | ExitCancel | No | Medio | Medio |
| UI-PNL-001 | Frontend | Placas | Varias rutas de dibujo y capas específicas | Referencias serializadas | PNG, AngularPanel y LobbyModePlate | Media | Compartir únicamente el recorte o tratamiento equivalente | Banda de cabecera y tarjetas del selector | No | Medio | Medio |
| UI-TYP-001 | Salida | Descripción | Variantes de tracking y tamaño según longitud y peso sintético | Campos TMP y LobbyExitModalView | Barlow SemiCondensed | Baja | Documentar la excepción y probar anchuras | Salida actual | No | Bajo | Bajo |
| UI-COL-001 | Lobby | Fondo y etiquetas | Colores de rol repartidos entre constantes y serialización | LobbyPalette y anexo | Código y prefab | Media | Reusar tokens solo si el rol coincide | LobbyPalette | No | Medio | Medio |
| UI-FX-001 | Frontend | Halo | Unas capas usan PNG y otras anillos con caída | AngularMenuButton y DrawActiveHalo | Sprite y malla | Media | Compartir curva en perfiles compatibles | APLICAR y CERRAR SALA | No | Medio | Medio |
| UX-INT-001 | Frontend | Foco | Rutas de entrada separadas para TMP, ajuste y modales | FrontendModal, FrontendNavigator y presentadores | Input System / EventSystem | Media | Añadir regresión cruzada antes de consolidar | Foco de Cancelar y vuelta al origen | No | Medio | Medio |
| UX-INT-002 | Menú | Crear sala privada | En la muestra inducida, foco y hover se distinguen poco del brillo principal | Lámina F | AngularMenuButton y Button | Media | Repetir con entrada real. Si se confirma, delimitar foco con un trazo propio | Reflejo de foco en Cancelar de salida | No | Bajo | Bajo |

La prioridad refleja el impacto observado. No se confirmó un bloqueo crítico del flujo en las capturas; las recomendaciones de UX no equivalen a fallos reproducidos.
