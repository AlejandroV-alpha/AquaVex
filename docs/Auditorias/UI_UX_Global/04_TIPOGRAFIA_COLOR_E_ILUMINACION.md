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

## Perfiles verificados en 2.6.3

Se contaron 85 componentes con campos TMP serializados en los prefabs de Frontend, incluyendo ControlBindingsText y contando cada prefab de origen una vez. El recuento histórico de 86 corresponde a la instantánea de la auditoría. El [inventario actualizado](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex263/Inventario_TMP.tsv>) incluye fuente, material, estilo, peso, tracking, interlineado, alineación, márgenes, autoajuste, límites, overflow y color. Las alturas siguientes se midieron con los vértices de los glifos visibles a 1920 × 1080.

| Rol | Fuente | Tamaño nominal | Altura visible | Peso | Tracking | Autoajuste | Aplicación | Excepciones |
| --- | --- | ---: | ---: | --- | --- | --- | --- | --- |
| Títulos de pantalla | Barlow Condensed ExtraBold Italic SDF | 48 / 55 | 35,22 / 40,35 px | ExtraBold Italic del asset | 0 | No | Sala privada / Ajustes | Tamaño contextual |
| Títulos de modal | Condensed | 51,7 | 37,93 px | ExtraBold Italic | 0 | No | Cerrar la sala | Modalidad usa 46 |
| Cabecera de sección | Condensed | 34 | 24,95 px | ExtraBold Italic | 0 | No | Controles | Identidad y Audio comparten nominal |
| Cabecera de equipo | Condensed | 36 | 33,76 px | ExtraBold Italic | 0 | No | Equipo A y B | La altura depende de los glifos |
| Pregunta de confirmación | Condensed | 47,3 | 45,63 px | ExtraBold Italic | 0 | No | Host y Client | Una caja común |
| Acción principal | Condensed | 40 | 29,35 px | ExtraBold Italic | 0 | No | Iniciar partida | Aplicar usa 39,1 |
| Acción secundaria | Condensed | 39,1 / 49 | 28,69 / 35,95 px | ExtraBold Italic | 0 | No | Cancelar Modalidad / Salida | Cajas distintas |
| Estado individual | Barlow SemiCondensed Regular SDF | 26 | 19,09 px | Bold sintético | Compensa boldSpacing | No | Listo | Conectado usa otro rol y estilo |
| Descripción de salida | SemiCondensed | 29 / 31 | 27,21 / 28,71 px | Bold sintético | −8,7 / −4 | No | Host / Client | Excepción óptica verificada |
| Nombres | SemiCondensed | 19–28 | 13,61 px en la muestra de 15 W | Bold sintético | Compensa boldSpacing | Ajuste de la vista | Filas del lobby | Tú puede pasar a la línea inferior |
| Etiquetas informativas | SemiCondensed | 34 | Medida por fila y glifos | Regular | 0 | No | Tabla de Controles | Interlineado fijo de 60 px |
| Contadores | Condensed | 34 / 36 | 24,95 / 26,13 px | ExtraBold Italic | 0 | No | Volumen / Cupos | Rango de volumen comprobado de 0 a 100 % |

Host ocupa 703,42 px visibles dentro de 724 px. Al aplicar la configuración del Client al Host, Unity midió 859,90 px preferidos y dos líneas con altura de 67,27 px para una caja de 48 px. Se conserva la excepción, con una diferencia de altura visible de aproximadamente 1,5 px.

### Tokens cromáticos

| Rol | HEX/RGBA | Implementación | Consumidores | Excepciones |
| --- | --- | --- | --- | --- |
| Superficie profunda / elevada | #071D30 / #0C2940 | LobbyPalette.Panel / SecondaryPanel | Lobby y selectores | Gradientes navales y texturas locales |
| Navy de modal | #061B2D | LobbyPalette.ModeModalNavy | Malla de Modalidad y fundido naval. También fondo inferior de títulos y X | El cuerpo de salida conserva #061D30 |
| Acción cian | #13D9F8 | LobbyPalette.Cyan | Confirmar y acciones de lobby | Inicio usa icono blanco |
| Secundaria | #194567 → #0C2941 | DrawSecondaryAction | Cancelar en ambos modales | Unirse conserva su placa PNG |
| Navegación | #49DFEC en los cheurones aprobados | Image del prefab | Crear, Unirse y Cancelar de Unirse | Ajustes mantiene su tinte local |
| Foco / selección | #C4FAFF / #13D9F8 en Modalidad | Reflejos y DrawCard | Tarjetas en foco o seleccionadas | Señales independientes de estado |
| Equipos | #35A8F5 / #FFA21B | LobbyPalette.TeamA / TeamB | Filas, siluetas y selectores | Bandas con degradados locales. Sombra de lectura localizada en Equipo B |
| Éxito / Listo | #14EB48 | LobbyPalette.Ready | Confirmación y disponibilidad individual | Guardar mantiene su verde particular |
| Conexión | #083A26 en superficie muestreada | Placa serializada | Indicador Conectado | Texto blanco y significado propio |
| Advertencia | #FFBA20 | LobbyPalette.Warning | Placa del lobby y halo de salida con alpha local | El icono mantiene su tinte propio |
| Error | #FFE3E1 / #441C2A en el render | TMP y placa PNG de Unirse | Mensaje de error | Superficie roja específica |
| Acción destructiva | #FF354A | LobbyPalette.Destructive | Salida y confirmación | No se fusiona con el error |
| Bloqueo / espera | #8793A2 / #303D4D / #152B40 | DisabledEdge / DisabledFill / PassiveFill | Inicio bloqueado y espera pasiva | El texto bloqueado usa NotReady #A6B3C2 |
| Texto principal / secundario | #F5F8FC / #A9B8C8 | LobbyPalette.Text / SecondaryText y TMP | Nombres, acciones y lectura contextual | Tintes locales aprobados |
| Oscurecimiento modal | RGBA 0, 8, 17, 156 | Image serializada | Modalidad y Salida | Unirse conserva su composición |
| Decoración | Acentos locales de perfil | Image y geometría | Franjas y remates | Logotipo, fondos y retratos conservan color original |

### Perfiles de iluminación

| Perfil | Borde | Núcleo | Halo | Curva | Reflejo | Aplicación | Excepciones |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Activo | 3 px | 1 px | 10 px | 0/2/4/7/10 px con alpha 45/35/20/8/0 % | Superior | DrawActiveHalo en Aplicar, tarjeta seleccionada y salida | Cian y rojo conservan roles separados |
| Secundaria modal | 2 px | Bisel interior | 5 px | Dos zonas interpoladas | Superior, con reflejo adicional de foco existente | Cancelar de Modalidad y Salida | Margen de reflejo depende del corte |
| Cierre | 2 px | Bisel interior | 5 px | Dos zonas interpoladas | Superior | X de Modalidad y Salida | La X de Unirse conserva su PNG |
| Navegación y Guardar | 2 px | Bisel hasta 5 px | 7,5 px | Capas graduadas de AngularPanel | Gradiente superior | Cuatro botones de Ajustes y Controles | Mantiene el verde de Guardar |
| Advertencia de salida | Contorno de pictograma | Sprite tintado | Hasta 12 px desde el contorno de referencia | Alpha de 0/102/35/0 en −3/3/7/12 px | Local | WarningTint y DrawExitWarningHalo | El halo usa el color de advertencia, con alpha independiente |
| Bloqueado y espera | Borde mate | Superficie desaturada | Sin halo activo | — | — | Inicio bloqueado y Esperando al anfitrión | La espera no recibe interacción |

### Contraste local medido

Se midieron 11 pares por resolución en los PNG de Unity. Se tomó tinta sólida dentro de la región del elemento y la mediana de cinco muestras del fondo adyacente a la altura media. Código de sala 9,83–9,84:1, espera 7,12:1, icono Listo 10,37:1, error de Unirse 11,99:1, volumen 12,90–13,04:1 y descripciones Host/Client 16,26:1. [Coordenadas y colores del render](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex263/Contraste.csv>).

Un segundo muestreo recorrió las filas con tinta sólida de la cabecera de Equipo B, junto al extremo del rótulo y dentro de la zona plana horizontal de su sombra. Aunque la muestra central anterior era 3,32:1, el mínimo de la referencia 26 fue 2,43:1 en Full HD y 2,56:1 en HD frente al objetivo de 3:1. En LobbyGlyph se reforzó exclusivamente la sombra de lectura de la banda naranja, con alpha de 0,46 a 0,59 y meseta superior de 0,74 a 0,83. El mínimo final medido fue 3,35:1 y 3,41:1, respectivamente. Se conservaron el naranja, los cortes, el glint y la banda de Equipo A. Los resultados son mediciones locales. [Mínimos de Equipo B](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex263/Contraste_EquipoB.csv>).
