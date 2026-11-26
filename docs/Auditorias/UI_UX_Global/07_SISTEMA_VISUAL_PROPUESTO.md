# Sistema visual propuesto

Pendiente de aprobación. Consolidar las elecciones existentes y preservar la estética naval sci-fi.

- Retícula de iconos 24 unidades, área útil 20, margen simétrico 2 y trazo nominal 2. Variantes de aviso grandes mantienen el perfil robusto de salida. Curvas cerradas sin cruces visibles, snap óptico por contexto y simetría donde corresponda. Usar máscaras blancas tintables para forma simple; retrato y logo conservan color. Legibilidad objetivo desde 24 px de diseño, validada al escalar.
- Botones con familias principal, secundaria, destructiva, navegación, equipo, opción y cierre. Perfil hexagonal o angular según el contexto. Separación inicial icono-texto de 16–24 px según caja. Jerarquía por forma, texto y contraste; foco con reflejo o trazo propio, selección persistente y bloqueo desaturado.
- Paneles con superficies navy y bisel acotado. Bandas y remates recortados al perímetro común. Separadores con función informativa. Texto y contadores dentro de sus cajas de diseño.
- Adoptar los tokens y jerarquía del [análisis de tipografía y color](04_TIPOGRAFIA_COLOR_E_ILUMINACION.md). Separar color del perfil de halo. Restringir la curva activa a acciones principales y confirmaciones que lo requieran.
- Afinar perfiles existentes antes de extraer utilidades. Si dos mallas comparten el mismo perímetro y estados, extraer solo su propiedad común. El futuro HUD, inventario y fabricación podrán consumir roles, tamaños y contraste sin heredar la forma de un modal.

## Perfiles ópticos del frontend

Medidas de diseño a 1920 × 1080. Para Sprite Simple con Preserve Aspect, proyectar el rectángulo alfa del sprite sobre su caja de presentación. Usar como referencia el centro de la tinta y el de los glifos visibles de TMP. Medir separaciones entre extremos visibles. Los casos con separador mantienen la columna del icono y el margen hacia esa pieza.

| Perfil | Altura visible | Composición y márgenes |
| --- | --- | --- |
| Encabezados principales | 39 px en Ajustes y Controles | Cheurones centrados respecto al rótulo, con 35–36 px de separación. Sala privada conserva su conjunto decorativo angular e integrado. |
| Encabezados de sección | 16,16 px, ancho de 36,72 px | Las cuatro instancias comparten el sprite y la escala. INTERFAZ deja 12 px respecto al primer glifo. |
| Acciones laterales | 44 px en menú y 32 px en lobby | Centrar cada pictograma respecto a sus glifos, incluso en los rótulos a dos líneas. Mantener la columna de cada familia y el espacio del separador. Los anchos distintos producen separaciones brutas icono-texto de 84,83–88,79 px en menú y 14,77–23,23 px en lobby. |
| Acciones principales | 40 px | Centrar grupo con 24 px de separación en Listo, Cancelar listo y espera. Iniciar partida mantiene tres zonas con icono, separador y cheurón. |
| Acciones modales | 40 px en Unirse y 29 px en selección de modalidad | Centrar pictogramas y texto. Cancelar/Unirse dejan unos 46 px con el separador incluido. Cancelar/Aplicar en modalidad dejan 20 px. En salida, Cancelar mide 41 px y los pictogramas destructivos 56,88 px para mantener su jerarquía. Los tres dejan aproximadamente 24 px de separación. |
| Indicadores informativos | 31 px para Candado y Modo, 23,56 px para conexión | Centrar sobre cada rótulo. El tridente de los equipos mide 33,25 × 32,36 px y deja 17,59 px antes del título. |
| Indicadores individuales | 25,31 px para Listo/No listo, 32,81 px para plaza libre, 12,55 px para corona de fila | Disponibilidad con 11,76 px de separación y centro fijo entre estados. Plaza libre centrada en el marco y corona en la esquina del retrato para conservar su función de insignia. |
| Iconos destacados | 91,95 × 93,63 px ancla, 103,66 × 93,97 px advertencia | Ancla y dos textos sobre el mismo eje con intervalos de 24 px y márgenes verticales de 76,29 px. Advertencia centrada respecto al bloque informativo con el halo ámbar existente. |
| Decoraciones | Franjas de sección de 16,16 px y chevrón de Crear de 31 px | Mantener el tintado local y los márgenes del perfil. Desde 2.6.2.2, Unirse usa HeadingStripes y ErrorIcon como capas independientes de las placas limpias. |

En 1366 × 768 el CanvasScaler proyecta estas medidas al 71 % aproximadamente. La [auditoría iconográfica](02_AUDITORIA_ICONOGRAFIA.md#normalización-óptica-2612) contiene los valores antes y después y las evidencias de la etapa.

## Perfiles de botón

| Perfil reutilizable | Geometría y acabado | Estados y aplicación |
| --- | --- | --- |
| Confirmación modal | LobbyModePlate, hexágono con corte de 28 px, borde cian de 3 px, núcleo de 1 px y halo continuo hasta 10 px. Aplicar mide 305 × 81 px en su modal. | Reservar la iluminación activa para la confirmación disponible. La versión bloqueada usa borde de 2 px y superficie mate. |
| Acción secundaria modal | LobbyModePlate, borde de 2 px, halo de 5 px y reflejo superior de 1 px. El reflejo parte a 13 px del vértice superior. | El foco añade un reflejo interior independiente. Las dimensiones se eligen según el contexto. |
| Acción positiva y navegación | AngularPanel con acabado biselado en Ajustes y Controles. Borde de 2 px, bisel interior hasta los 5 px, reflejo superior, degradado vertical y halo de hasta 7,5 px. El recorte ocupa aproximadamente el 45 % de la altura. | El verde de Guardar conserva su jerarquía. El retorno utiliza cian y un separador de 3 × 39 px inclinado 15°. El separador es decorativo. |
| Equipos y acciones laterales | AngularPanel, corte del 32 % de la altura. Equipo 358 × 85 px, acciones laterales 358 × 70 px. | Mantener el contraste contextual y los rótulos ACTUAL y LLENO. Menú y Unirse conservan el prefab AngularMenuButton con sus PNG asimétricos. |
| Inicio, disponibilidad y espera | Inicio y Listo usan AngularPanel con corte del 38 % y una altura común de 98 px. Destructiva conserva su perfil de confirmación en Salida. | Borde mate en bloqueo y espera pasiva sin Button. La composición de Inicio reserva icono, texto y cheurón. |
| Opciones y cierre | Tarjetas con corte de 22 px. X de Modalidad y Salida con corte de 8 px, borde de 2 px y halo de 5 px. | Diferenciar foco de borrador y selección confirmada. La X de Unirse conserva su bisel integrado. |

Para HUD, inventario y fabricación se pueden reutilizar los roles, el contraste de estados y la relación entre superficie y borde. La geometría y la escala se eligen según la caja y el uso de cada futura vista. [Auditoría y excepciones](03_AUDITORIA_BOTONES_Y_PANELES.md#estandarización-de-botones-2621).

## Perfiles de paneles y placas

- **Configuración.** AngularPanel biselado con corte de 23 px, borde de 2 px y superficie navy degradada. Las cabeceras de sección se apoyan en el mismo perfil de material con corte de 26 px y franjas independientes. En Controles las filas se ordenan con altura de 60 px y comienzos a 245 y 605 px del borde izquierdo del panel.
- **Información y estado.** Las placas del lobby conservan el perímetro de AngularPanel con superficies navy y acentos semánticos. Los separadores de datos son verticales. Las acciones y sus separadores inclinados usan los perfiles de botón.
- **Equipos.** Cian y naranja comparten el perímetro interior que AngularPanel entrega a LobbyGlyph para recortar la banda. Las filas y el mapa conservan sus propias densidades y márgenes. Arena Naval conserva el intervalo de 24 px.
- **Modales.** LobbyModePlate conserva recortes específicos para modalidad y salida. LobbyModeDecoration conserva sus remates y el halo de advertencia. Unirse preserva el marco PNG asimétrico. Sus placas de título y error usan superficies limpias con marcas independientes.

Reutilizar la relación superficie, bisel y borde en HUD, inventario y fabricación según sus propias escalas. [Auditoría de paneles](03_AUDITORIA_BOTONES_Y_PANELES.md#paneles-y-placas-2622).

## Tipografía, color e iluminación

Consultar los [perfiles medidos](04_TIPOGRAFIA_COLOR_E_ILUMINACION.md#perfiles-verificados-en-263) para reutilizar semántica, jerarquía y contraste. El tamaño nominal depende de la caja y se verifica con glifos reales. La fuente SemiCondensed de las descripciones de salida conserva sus dos ajustes ópticos. El navy del marco y fundido de Modalidad comparte token y el halo de advertencia hereda el color de su rol conservando su caída. La curva de 10 px se comparte únicamente entre las confirmaciones activas, la tarjeta seleccionada y el tratamiento activo compatible del modal. Los controles mate, los biseles de Ajustes y los brillos incluidos en PNG mantienen sus perfiles.

## Interacción de menú verificada en 2.6.4

Crear sala privada añade un reflejo interior de foco de 3 px de alto y color `#B9F0FF`, centrado en el 64 % de la anchura y situado 27 px por debajo del borde superior de la caja. La marca solo depende del foco de uGUI y aparece también si coincide con hover. Es un detalle exclusivo de la instancia y no recibe raycasts. El contraste local medido en capturas Windows es 9,0:1 a 1920 × 1080 y 1366 × 768.

Hover conserva el tratamiento exterior. La modalidad vigente conserva ACTUAL y el borrador conserva su iluminación de selección persistente. La espera del Client conserva su función informativa. [Estados y resultados](05_AUDITORIA_INTERACCION.md#validación-de-interacción-264).

La [revisión 2.6.5](12_VALIDACION_GLOBAL_FRONTEND.md#resultado-visual) conservó los perfiles aprobados. Las 504 mediciones de iconos coinciden con la revisión de 2.6.4, y el muestreo de contraste de Equipo B confirma el tratamiento de 2.6.3.
