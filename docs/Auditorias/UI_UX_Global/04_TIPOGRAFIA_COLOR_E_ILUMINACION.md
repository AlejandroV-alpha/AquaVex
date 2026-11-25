# Tipografía, color e iluminación

[86 entradas TMP serializadas](10_REFERENCIAS_SERIALIZADAS.md#tmp). Cajas, tamaño nominal, alineación, color, autoajuste y espaciado son configuración. La altura visible requiere medir píxeles con un umbral de cobertura. Fuentes locales: Barlow Condensed ExtraBold Italic SDF para titulares y acciones y Barlow SemiCondensed Regular SDF para lectura continua, etiquetas y nombres. La descripción de salida usa Bold sintetizado, 29 Host y 31 Client, con tracking distinto según longitud. Es una excepción óptica documentada. Validar legibilidad antes de convertirla en perfil global.

Jerarquía propuesta: títulos de pantalla y modal, preguntas, acciones principales y secundarias con Condensed. Descripciones, nombres y etiquetas con SemiCondensed. Contadores y detalles auxiliares con la misma familia y tamaños por contexto. El uso de autoajuste debe respetar ancho y un mínimo verificable con nombres reales de 15 caracteres. No hay evidencia suficiente para pedir otra fuente.

| Rol | Actual de referencia | Propuesta |
| --- | --- | --- |
| Superficie | #071D30 / #0C2940 | Mantener ambas por elevación |
| Acción cian | #13D9F8 | Maestro de acción y foco con geometría diferenciada |
| Equipo A / B | #35A8F5 / #FFA21B | Conservar semántica y gradientes locales |
| Listo | #14EB48 | Éxito, con icono y texto |
| Conectado | Verde en LobbyScreen | Mantener rol separado de Listo aunque se comparta base cromática |
| Advertencia / peligro | #FFBA20 / #FF354A | Mantener separación ámbar/rojo |
| Texto principal / secundario | #F5F8FC / #A9B8C8 | Usar sobre sustrato adecuado |
| Bloqueado | #8793A2 / #303D4D | Separar de espera pasiva #152B40 |
| Oscurecimiento | Lobby modal RGBA 0,8,17,156 | Conservar valor del contexto; cotejar Unirse antes de compartir |

LobbyModePlate usa 45, 35, 20, 8 y 0 % de alpha en 0, 2, 4, 7 y 10 px para el halo activo. Es referencia de caída, no una intensidad común para todos los controles. Cancelar puede usar halo corto y reflejo superior; estados pasivos sin halo activo. Los sprites de menú conservan brillos empotrados y su paleta se contrasta antes de convertirla a valores de malla. No se propone Bloom ni un cambio URP.
