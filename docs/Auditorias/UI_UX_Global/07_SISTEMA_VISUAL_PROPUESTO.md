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
| Decoraciones | Franjas de 16,16 px y chevrón de Crear de 31 px | Mantener el tintado local y los márgenes del perfil. Los remates de las placas aprobadas de Unirse siguen formando parte de sus sprites. |

En 1366 × 768 el CanvasScaler proyecta estas medidas al 71 % aproximadamente. La [auditoría iconográfica](02_AUDITORIA_ICONOGRAFIA.md#normalización-óptica-2612) contiene los valores antes y después y las evidencias de la etapa.
