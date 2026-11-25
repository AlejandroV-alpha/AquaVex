# Iconografía

[Instancias, cajas, colores, raycast y orígenes](11_ICONOS_SERIALIZADOS.md). [Overrides heredados](10_REFERENCIAS_SERIALIZADAS.md). Las formas de LobbyGlyph y LobbyModeDecoration son mallas procedurales. Los PNG del menú y de Ajustes se asignan a Image. JoinRoomModal emplea un CloseLabel TMP sobre el bisel de cierre. Las asignaciones de disponibilidad se actualizan en LobbyView y LobbyPlayerRow. Los nombres de perfil en el código no garantizan que un perfil se renderice en una pantalla activa.

| Familia | Clasificación | Lectura y decisión propuesta |
| --- | --- | --- |
| Crear, Unirse, Ajustes | A | Mantener CreateRoomIcon, JoinRoomIcon y SettingsIcon. El eslabón informa un vínculo en Unirse. El texto concreta el ingreso por código. |
| Guardar, Editar, Audio, Consultar controles | A | Mantener los PNG propios de Ajustes. Su semántica es específica de cada acción. El gamepad de consulta describe controles en general. El texto de la consulta debe listar las entradas efectivas. |
| X | B/C | Adoptar el trazo procedural de LobbyModeDecoration.Close como referencia geométrica. Revisar sustitución del CloseLabel TMP preservando la caja, el bisel y su foco. |
| Volver, cheurones de acción, CANCELAR | B/C | ExitCancel ofrece una referencia legible para doble cheurón de retorno. Mantener las variantes hacia la derecha para avance y las diagonales como decoración. El PNG de Ajustes, MenuChevron y LobbyGlyph.Chevron necesitan comparación con una retícula común antes de elegir grosor. |
| APLICAR, Listo, No listo, Cancelar listo | B/C | Check suelto para confirmación, check dentro de círculo para disponibilidad, círculo vacío para no listo y retorno para cancelar listo. Las diferencias comunican estados distintos. La forma Exit Power no sustituye el retorno. |
| Salir del juego, salir de sala y cierre Host | B/F | ExitPower es el mejor arco actual por su abertura y grosor. El apagado puede sugerir cerrar la aplicación en el Client. Mantener la etiqueta de rol mientras se decide si salida individual merece puerta/flecha. |
| Copiar código | D | Shape.Copy dibuja eslabones. Cambiar por dos hojas desplazadas, sin importar el eslabón de Unirse. |
| Candado | A | Identifica sala privada y protege la lectura del código. El vínculo con el código viene de su posición y etiqueta. |
| Equipo A/B, ocupación, sin equipo | B/C | Reusar Team en los selectores. Mantener la misma silueta con tintado por contexto. Person identifica representante individual o plaza vacía. |
| Personas en modalidad | C | Pair y Group del selector comunican 2 y grupo. Conservar conteo textual. Shape.Team comparte vocabulario y podría compartir primitivas sin forzar siluetas idénticas. |
| Cambio de modalidad y modo actual | C/F | Sliders comunica configuración. Mode en la barra contextual describe la modalidad y acompaña al texto. Validar el icono cruzado a tamaños pequeños antes de reemplazarlo. |
| Conexión | F | Dos nodos unidos comunican vínculo, con ambigüedad frente a cadena. Mantener el texto CONECTADO y evitar barras de señal. |
| Mapa, ancla y barcos | A/F | Arena Naval se reconoce por etiqueta y escena. El ancla comunica entorno naval antes que cartografía. El sprite LobbyShipSilhouette blanco admite tintado por equipo. Mantener retrato multicolor. |
| Corona y tridente | A | La corona acompaña al Host. El tridente marca la familia de cabeceras y comparte geometría. Los colores identifican cada equipo junto con sus etiquetas. |
| Advertencia e información | B/C | ExitWarning redondeado sirve de maestro para advertencias grandes. El triángulo simple de LobbyGlyph funciona como señal pequeña con texto. Information circular del selector es la referencia para aviso neutro. |
| Iniciar y Esperando al anfitrión | A | Mantener triángulo delineado para inicio y reloj junto al texto pasivo. |
| Bandas, remates y diagonales | C | Inventariar como decoración en placas. Revisar raycast al parametrizar. Sin candidatura de eliminación sin comprobar referencias dinámicas. |

Las mallas normalizadas escalan su grosor con la caja, mientras los perfiles de modalidad/confirmación trabajan con medidas de diseño. Sus curvas discretizadas y uniones son puntos a medir al mismo tamaño. La presencia de segmentos en el código por sí sola no demuestra aliasing perjudicial.


## Integración de iconografía 2.6.1

Estándar aprobado **Híbrido naval equilibrado**. 33 PNG auditados, 33 hashes SHA-256 distintos en el catálogo, 32 PNG conformes y reimportados con Unity como Sprite a 128 × 128, textura de Windows RGBA32. Los originales se conservaron. Ver [configuración](../../UI_ASSET_SPEC.md#iconografía-de-frontend-etapa-261), [ver evidencia](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex261/PNG.csv>), [ver evidencia](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex261/Familia_Azul.png>) y [ver evidencia](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex261/Familia_Alfa.png>). Ambas láminas muestran 16, 24, 32, 48 y 64 px.

### Validación y GUID por recurso

El área visible se mide con alfa ≥128. La columna de píxeles oscuros cuenta valores RGB menores a 246 en la misma región. La transparencia de fondo se comprobó con alfa cero. Crear sala carecía de su meta al inicio. Se recuperó exactamente el GUID histórico del repositorio antes de reimportar.

| PNG | Origen | Píxeles transparentes | Caja alfa | RGB bajo | GUID | Procedencia | Importación |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Common/CloseXIcon.png | 128x128 | 10053 | 106 × 105 | 0 | 0b049b31ef6184447b2067b7dd3abc46 | Nuevo de Unity | Sprite RGBA32 |
| Common/CancelChevronIcon.png | 128x128 | 9524 | 106 × 100 | 0 | 37e91b655fe998f40841b8c3f25b7e1c | Nuevo de Unity | Sprite RGBA32 |
| Common/ApplyCheckIcon.png | 128x128 | 13473 | 98 × 74 | 0 | 634b1f3da110ae34bb0105bcc132638c | Nuevo de Unity | Sprite RGBA32 |
| Common/WarningIcon.png | 128x128 | 11354 | 107 × 97 | 0 | 29dfabdc446f07342ba6655123870d5e | Nuevo de Unity | Sprite RGBA32 |
| Common/PowerIcon.png | 128x128 | 12262 | 92 × 104 | 0 | fdd9ba030bbc65842b5e9fc32ef9156d | Nuevo de Unity | Sprite RGBA32 |
| Common/PlayersIcon.png | 128x128 | 10043 | 112 × 80 | 0 | 5f02336a81f45e14a99aa5e2ceaef907 | Nuevo de Unity | Sprite RGBA32 |
| Common/InfoIcon.png | 128x128 | 10652 | 108 × 108 | 0 | fa3d89d70ae013540aac0d4a695274f1 | Nuevo de Unity | Sprite RGBA32 |
| Common/ErrorIcon.png | 128x128 | 10641 | 108 × 108 | 0 | 70e15c8a6f8f03e4d8ceba152580b27e | Nuevo de Unity | Sprite RGBA32 |
| Common/ForwardChevronIcon.png | 128x128 | 9524 | 106 × 100 | 0 | 992bbba84f72a8a4b9108c88ae083c18 | Nuevo de Unity | Sprite RGBA32 |
| Common/HeadingStripes.png | 128x128 | 12766 | 100 × 44 | 0 | bc9dc1fe1f7432b498ae29a613327aff | Nuevo de Unity | Sprite RGBA32 |
| Menu/CreateRoomIcon.png | 128x128 | 10566 | 102 × 112 | 0 | 9c6a691a630056eaa42fec1d0b845309 | Existente conservado | Sprite RGBA32 |
| Menu/JoinRoomIcon.png | 128x128 | 11801 | 108 × 98 | 0 | 2649d78297675481a5ab4de6d2097425 | Existente conservado | Sprite RGBA32 |
| Menu/SettingsIcon.png | 128x128 | 10347 | 108 × 108 | 0 | e5fec3ee717758af84d257d8bbf4c355 | Existente conservado | Sprite RGBA32 |
| Lobby/CopyCodeIcon.png | 1254x1254 | 1160329 | 826 × 890 | 402 | — | Pendiente | Retenido |
| Lobby/LeaveRoomIcon.png | 128x128 | 11481 | 109 × 104 | 0 | 1e470b2f825a6584f9fbf38a6f151f40 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/ModeIcon.png | 128x128 | 11403 | 102 × 98 | 0 | 8b5de388fc2d1784caa8c9080f736636 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/LockIcon.png | 128x128 | 9545 | 86 × 104 | 0 | d3815356671deaa4bb667cfa7bde5a66 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/ConnectionIcon.png | 128x128 | 13144 | 104 × 104 | 0 | d9750b1f1727aed46a605526ca8162d4 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/SlidersIcon.png | 128x128 | 11284 | 106 × 88 | 0 | a7d741aa199ac244398fb6a3794ad69b | Nuevo de Unity | Sprite RGBA32 |
| Lobby/CrownIcon.png | 128x128 | 12206 | 110 × 73 | 0 | 05ba437ff3dd92447941cc0d1f31647b | Nuevo de Unity | Sprite RGBA32 |
| Lobby/PersonIcon.png | 128x128 | 10493 | 80 × 100 | 0 | 5acba68056265424a8881435ae70f6d1 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/TridentIcon.png | 128x128 | 11730 | 112 × 109 | 0 | 361cdf2e21bbb0c4ca62a837e8af6643 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/NavalAnchorIcon.png | 128x128 | 11582 | 110 × 112 | 0 | a52e614089b6eb742876d4747e9a9565 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/ReadyCheckIcon.png | 128x128 | 10742 | 108 × 108 | 0 | 69d9f2363b2513749a5917ba8bae0a31 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/UnreadyCircleIcon.png | 128x128 | 11790 | 108 × 108 | 0 | 85da2bacb734b214592176be22748373 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/PlayIcon.png | 128x128 | 12100 | 93 × 108 | 0 | 4aaa1cef6f4f4c8498945db73a89c892 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/ReturnArrowIcon.png | 128x128 | 12566 | 101 × 104 | 0 | b2626ba0a31180d40bfd48a7689bb83c | Nuevo de Unity | Sprite RGBA32 |
| Lobby/ClockIcon.png | 128x128 | 10707 | 108 × 108 | 0 | 9106efb3eb9dfa74ead9cb31097191d7 | Nuevo de Unity | Sprite RGBA32 |
| Lobby/PairIcon.png | 128x128 | 9928 | 107 × 86 | 0 | 5d0d6c73e7fc46045baa76b77f02c3df | Nuevo de Unity | Sprite RGBA32 |
| Settings/SaveIcon.png | 128x128 | 7654 | 108 × 108 | 0 | f0d815b1793d51148aa3bcfb5a9fd1d0 | Existente conservado | Sprite RGBA32 |
| Settings/EditIcon.png | 128x128 | 12705 | 105 × 105 | 0 | 28f78311f279ffc4abadaba40918adb8 | Existente conservado | Sprite RGBA32 |
| Settings/AudioIcon.png | 128x128 | 11524 | 103 × 82 | 0 | 18962b1d600e3b44fb80c504cb615a10 | Existente conservado | Sprite RGBA32 |
| Settings/ControlsIcon.png | 128x128 | 10054 | 114 × 72 | 0 | b1bfed2f6910c964a845ec4474db4dd7 | Existente conservado | Sprite RGBA32 |

CopyCodeIcon tiene 1254 × 1254 y 402 píxeles con RGB bajo dentro del área visible. Su silueta se reconoce en las láminas. Retener el archivo evita incumplir el perfil fijo de 128 o redimensionarlo sin autorización. La acción Copiar código sigue usando la referencia previa hasta recibir el PNG conforme.

### Asignaciones serializadas

63 registros de la migración base más tres cheurones en Consulta de controles y un pictograma de error de salida. Hay 40 componentes convertidos, entre ellos 39 mallas y un glifo TMP. Se sustituyen además tres glifos TMP de Consulta. Las referencias finales de los siete archivos reemplazados dependen del PNG conservado bajo su GUID. El recuento es por registro serializado, no por instancia instanciada por plaza o sesión.

| Prefab | Objeto/instancia | Canon | Cambio | File ID |
| --- | --- | --- | --- | --- |
| AngularMenuButton | Icon | CreateRoomIcon | GUID existente | 108 |
| AngularMenuButton | Chevron | ForwardChevronIcon | sprite reasignado | 116 |
| JoinRoomModal | JoinIcon | JoinRoomIcon | GUID existente | 118064243542843397 |
| JoinRoomModal | CloseLabel | CloseXIcon | componente convertido | 8011001888427004056 |
| JoinRoomModal | Cancel | CancelChevronIcon | override | 3370457562691557738 |
| LobbyExitModal | Warning | WarningIcon | componente convertido | 5362902563640062152 |
| LobbyExitModal | Icon | CancelChevronIcon | componente convertido | 9014289730705830396 |
| LobbyExitModal | Slashes | HeadingStripes | componente convertido | 3153563606006148403 |
| LobbyExitModal | Icon | PowerIcon | componente convertido | 6306622154456098824 |
| LobbyExitModal | Icon | CloseXIcon | componente convertido | 6410607360264046315 |
| LobbyModeModal | InfoMark | InfoIcon | componente convertido | 7367236376798808046 |
| LobbyModeModal | Players | PlayersIcon | componente convertido | 3039287232409143208 |
| LobbyModeModal | Players | PairIcon | componente convertido | 9039699704039336031 |
| LobbyModeModal | Players | PlayersIcon | componente convertido | 1177168910095346822 |
| LobbyModeModal | Icon | CancelChevronIcon | componente convertido | 7840563636316454870 |
| LobbyModeModal | Cross | CloseXIcon | componente convertido | 5948375238357118962 |
| LobbyModeModal | TitleStripes | HeadingStripes | componente convertido | 5833058525358171364 |
| LobbyModeModal | Icon | ApplyCheckIcon | componente convertido | 5566045419572827311 |
| LobbyPlayerRow | Individual | PersonIcon | componente convertido | 694012300097897582 |
| LobbyPlayerRow | Crown | CrownIcon | componente convertido | 6416480994872911110 |
| LobbyPlayerRow | AvailabilityIcon | UnreadyCircleIcon | componente convertido | 2037960487859731060 |
| LobbyScreen | LobbyPictogram | PlayIcon | componente convertido | 2029343257671450592 |
| LobbyScreen | Link | ConnectionIcon | componente convertido | 6104908910556954695 |
| LobbyScreen | LobbyPictogram | PlayersIcon | componente convertido | 971362618861180552 |
| LobbyScreen | Chevron | ForwardChevronIcon | sprite reasignado | 1232319536153185058 |
| LobbyScreen | StateIcon | WarningIcon | componente convertido | 5648282982470896224 |
| LobbyScreen | LobbyPictogram | PowerIcon | componente convertido | 6896069138332113175 |
| LobbyScreen | DoubleChevron | ForwardChevronIcon | componente convertido | 3131330817613497551 |
| LobbyScreen | People | PlayersIcon | componente convertido | 5047222864311243463 |
| LobbyScreen | LobbyPictogram | SlidersIcon | componente convertido | 7192499727989853788 |
| LobbyScreen | Lock | LockIcon | componente convertido | 1644476648875882597 |
| LobbyScreen | LobbyChevron | ForwardChevronIcon | componente convertido | 8987518830289640054 |
| LobbyScreen | NavalBadge | TridentIcon | componente convertido | 7406677697766787651 |
| LobbyScreen | LocalCrown | CrownIcon | componente convertido | 8361604270548203327 |
| LobbyScreen | ModeMark | ModeIcon | componente convertido | 7820017483857075977 |
| LobbyScreen | LobbyChevron | ForwardChevronIcon | componente convertido | 3475729590689238868 |
| LobbyScreen | Clock | ClockIcon | componente convertido | 1921262729066748880 |
| LobbyScreen | Chart | NavalAnchorIcon | componente convertido | 6971768262131398067 |
| LobbyScreen | Person | PersonIcon | componente convertido | 5189391050385408032 |
| LobbyScreen | LobbyPictogram | ReadyCheckIcon | componente convertido | 7951646641704146791 |
| LobbyScreen | LobbyChevron | ForwardChevronIcon | componente convertido | 6556391488672279820 |
| LobbyScreen | Diagonal | HeadingStripes | componente convertido | 6898009477193123426 |
| LobbyScreen | Players | PlayersIcon | sprite reasignado | 9097238482214007249 |
| LobbyScreen | CompactHostCrown | CrownIcon | componente convertido | 3634152397451242031 |
| LobbyScreen | LobbyPictogram | PlayersIcon | componente convertido | 2961067947155710912 |
| LobbyScreen | NavalBadge | TridentIcon | componente convertido | 8257287682517249634 |
| LobbyScreen | SelectA | PlayersIcon | override | 1232319536153185110 |
| LobbyScreen | Ready | PlayersIcon | override | 4305570215825081819 |
| LobbyScreen | Leave | PowerIcon | override | 4538120809503210919 |
| LobbyScreen | Start | ForwardChevronIcon | override | 5402468411649194714 |
| LobbyScreen | SelectB | PlayersIcon | override | 8637068652563154682 |
| MainMenuScreen | PlayersIcon | PlayersIcon | sprite reasignado | 7288853516089141796 |
| MainMenuScreen | Exit | PowerIcon | override | 137 |
| SettingsScreen | HeadingStripes | HeadingStripes | sprite reasignado | 1973487170192146414 |
| SettingsScreen | AudioIcon | AudioIcon | GUID existente | 4104431281274065888 |
| SettingsScreen | ChevronIcon | ForwardChevronIcon | sprite reasignado | 7169210115711090068 |
| SettingsScreen | ChevronIcon | CancelChevronIcon | sprite reasignado | 4165679651144687752 |
| SettingsScreen | HeadingStripes | HeadingStripes | sprite reasignado | 5556183983535082120 |
| SettingsScreen | ChevronIcon | ForwardChevronIcon | sprite reasignado | 7930766247065895059 |
| SettingsScreen | SaveIcon | SaveIcon | GUID existente | 2781103184350121205 |
| SettingsScreen | HeadingStripes | HeadingStripes | sprite reasignado | 5826056012519465976 |
| SettingsScreen | EditIcon | EditIcon | GUID existente | 1839904026615268038 |
| SettingsScreen | ControlsIcon | ControlsIcon | GUID existente | 7871088609716171584 |

| Contexto dinámico | Sprites |
| --- | --- |
| Salida del lobby y confirmación | PowerIcon para Host, LeaveRoomIcon para Client |
| Jugador y pie | ReadyCheckIcon, UnreadyCircleIcon y ReturnArrowIcon |
| Preparación | WarningIcon o ReadyCheckIcon |
| Error recuperable de salida | ErrorIcon junto al mensaje |
| Consulta de controles | ForwardChevronIcon y CancelChevronIcon en lugar de caracteres tipográficos. Teclas y ratón conservan su texto |

Los RectTransform de la X, las franjas, la advertencia y el pictograma destructivo fueron los principales ajustes ópticos. La X procedural de 32 px migra a una caja de 39 px y ≈32 px de tinta. La advertencia de 124 px de caja presenta ≈104 × 94 px de tinta. Se conserva el centro original de los rectángulos reajustados.

### Duplicados y referencias indirectas

- PlayersIcon de Common concentra el concepto de grupos. Menu/PlayersIcon permanece como recurso histórico. El icono nuevo de salida usa Power para finalizar y LeaveRoom para abandonar. Menú/ExitIcon permanece como recurso histórico.
- ChevronIcon de Ajustes, MenuChevron y ButtonRightArrow quedan conservados. Se migran sprites y overrides aplicables. ButtonRightArrow es una capa estructural de relleno y conserva su referencia. Los perfiles duplicados de cancelar y avanzar conservan dirección distinta.
- Common/HeadingStripes comparte concepto con Settings/HeadingStripes y con las mallas de cabecera del selector, salida y preparación. El título de Unirse y el pictograma de su franja de error están incorporados a JoinTitlePlate y ModalErrorPlate. Se conservan esas placas aprobadas. Se requiere una variante de placa sin pictograma para migrarlos sin duplicación visual.
- LobbyGlyph sigue responsable de separadores, bandas, cabeceras y remates, además de Copiar pendiente. LobbyModeDecoration sigue dibujando el fundido de la ilustración naval. Se conservan los perfiles anteriores en código y los originales candidatos a desuso para evitar romper referencias indirectas.
- Agregar a una familia no equivale a duplicación. Person, Pair y Players codifican cantidades distintas. Warning, Error, Apply y Ready conservan su significado.

No se retiraron assets ni se cambiaron GUID manualmente. No se modificaron fondos, retratos o siluetas.

## Correcciones finales 2.6.1.1

CopyCodeIcon pasó de retenido a canónico. Unity verificó los 33 sprites a 128 × 128, RGBA32. Su GUID es `c54c8ee3c2973f14e94fdfc52868f65d`. Unity lo generó para el asset que llegó sin meta al checkout. Los 32 PNG restantes conservan sus hashes de 2.6.1.

| Corrección | Resultado |
| --- | --- |
| Canon Copiar código | PNG 128 × 128 RGBA; 13 418 píxeles transparentes y 0 píxeles visibles con RGB distinto de blanco. Se usó la silueta original con remuestreo y limpieza de alfa. Image Simple añade el recurso en el prefab compartido. |
| Tintado | Tres overrides locales #49DFEC, muestreados del cian opaco de MenuChevron.png. Crear y Unirse usan el acento hacia delante; Cancelar usa el acento hacia atrás. |
| INTERFAZ | Separación de tinta de 2 a 12 px a 1920 × 1080. Se desplazó el icono 10 px hacia la izquierda. El primer glifo permanece en x=462 en ambas capturas. |
| Aplicar | Tinta de 26 × 20 a 37 × 28 px a 1920 × 1080. La referencia anterior a 2.6.1 mide 38 × 27. Caja de 40 × 34 a 48 × 48 con centro conservado. |
| Cerrar sala y Salir | Se amplió la caja compartida de 62 × 62 a 70 × 70 px. Tinta de 45 × 50 a 51 × 56 para Power, y de 53 × 50 a 60 × 56 para LeaveRoom. La referencia anterior de Power mide 52 × 56. Se conserva el centrado del grupo. |
| Halo | Perfil procedural tras el sprite WarningIcon, compartido entre Host y Client. Reutiliza el perímetro redondeado y la caída exterior. La malla es independiente del núcleo y tiene raycast desactivado. |
| Marcas de Unirse | El signo de error es parte de ModalErrorPlate.png y las diagonales son parte de JoinTitlePlate.png. Las placas se conservan. Para migrar esos casos, preparar variantes sin marcas con los mismos marcos, degradados, transparencias y geometría. |

Cancelar, Trident, Crown, Ready, Unready, Pair, Players, Lock y Mode se cotejaron en su contexto. Se mantienen sus cajas de 2.6.1. Las proporciones nuevas son distintas y permanecen separadas de etiquetas y bordes. Carecen de un motivo para unificar sus tamaños. El eslabón procedural conserva su caso en código por compatibilidad con el perfil histórico. Ningún prefab ni escena conserva la asignación Copy a esa malla. El recurso JoinRoomIcon sigue asociado al flujo de ingreso. No se retiraron recursos históricos ni los componentes de banda, forma o fundido. La familia actual tiene 33 hashes binarios y 33 máscaras alfa distintos. Los cheurones opuestos y los pictogramas equivalentes por forma tienen semánticas separadas; los tintes continúan en Image o en la vista según su estado.

[Medición de píxeles y cajas](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex2611/Medidas.txt>) · [Matriz PNG y hashes](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex2611/PNG.csv>) · [Comparativas y recortes](01_INVENTARIO_VISUAL.md#comparativas-2611).


## Normalización óptica 2.6.1.2

Medición en Unity Game View desde Bootstrap, en coordenadas de 1920 × 1080. Se compararon cajas proyectadas, límites de alfa del sprite con umbral 128 y centros de los glifos visibles de TMP. Se volvió a medir el resultado a 1366 × 768. Los 33 SHA-256 coinciden con el inventario de 2.6.1.1 y los GUID coinciden con la copia previa al ajuste. Las marcas integradas en ModalErrorPlate y JoinTitlePlate quedan reservadas a 2.6.2.

| Pantalla | Elemento | Problema observado | Medición anterior | Medición final | Corrección aplicada | Estado |
| --- | --- | --- | --- | --- | --- | --- |
| Menú | Cuatro acciones principales y chevrón de Crear | Alturas y centros inconsistentes | Alturas de 41,34 a 47,25 px | 44 px, eje X 157 y desfase Y 0. Chevrón de 34,38 a 31 px | Normalización por alfa con separador y columna comunes | Verificado en Editor |
| Menú | Multijugador privado | Lectura del grupo y eje | Separación 32,74 px | 28,74 px | Pictograma alineado con glifos | Verificado en Editor |
| Unirse | Cancelar, Unirse y X | Altura desigual de acciones | 42,19 / 41,34 px | 40 / 40 px, intervalos 46,67 / 46,22 px con separador | Alineación y centrado de la X, conservando tintes y estados de error | Verificado en Editor |
| Ajustes y Controles | Encabezados | Escalas visuales dispares | 48,44 / 19,53 px | 39 / 39 px con intervalos 35,81 / 35 px | Perfil de título compartido | Verificado en Editor |
| Ajustes y Controles | Guardar, Consultar y Volver | Alturas de acción dispares | 35,44 / 27,56 / 45,31 / 19,53 px | 35 px en los cuatro iconos y desfase Y 0 | Ajuste por alfa con posición de texto y diseño propios de cada botón | Verificado en Editor |
| Consulta de controles | INTERFAZ | Decoración distinta y margen irregular | Chevrón, 10,86 px de separación | Franjas de 36,72 × 16,16 px, separación 12 px | HeadingStripes comparte escala con las secciones de Ajustes | Verificado en Editor |
| Lobby | Arena Naval | Tres ejes y margen inferior mayor | Ejes X 1714,50 / 1731,33 / 1731,90. Márgenes 65,69 / 87,16 px | Eje X 1731,50; márgenes 76,29 / 76,29 px; intervalos 24 / 24 px | Centro común y centrado vertical del grupo. En 1366 × 768, márgenes 54,26 / 54,26 px e intervalos 17,07 px | Verificado en Editor |
| Lobby | Listo, Cancelar listo, Iniciar, Espera | Alturas y posición variables | 40,50 / 39 / 40,50 / 37,13 px | 40 px en las cuatro variantes, desfase Y 0 y separación de 24 px en los grupos centrados | Centrados por glifos en estados dinámicos. Inicio conserva su separador y chevrón | Verificado en Editor y cambios de estado con Photon |
| Lobby | Candado, modalidad, conexión y tridentes | Alturas y ejes dispares | Candado 31,69 px, modalidad 29,86 px | 31 px en ambos, conexión 23,56 y tridentes 32,36. Tridentes con separación de 17,59 px y desfase Y 0 | Alineación con etiquetas y simetría de equipo | Verificado en Editor |
| Lobby | Acciones laterales | Diferencias por acción y rol | Alturas de 28,75 a 37,38 px | 32 ± 0,09 px, eje X 82 ± 0,25 y desfase Y ≤ 0,25 px | Columna común y altura óptica también para ambos iconos de salida | Verificado en Editor y por rol con Photon |
| Lobby | Plazas y disponibilidad | Necesidad de comprobar estabilidad de fila | Área activa medida en la referencia | 25,31 px para ambos estados, intervalo 11,76 px y desfase Y 0. Persona 26,25 × 32,81 px y corona de fila 18,91 × 12,55 px | Se conservaron el centro de la plaza, la posición de la corona y la igualdad del par. Se comprobaron nombres largos en previsualización | Verificado en Editor |
| Modalidad | Cancelar, Aplicar, participantes y placa informativa | Peso de las acciones y referencias verticales dispares | Cancelar / Aplicar 26,56 / 27,75 px | 29 / 29 px, intervalo 20 px y centros de grupo sin desfase. Participantes ~29 px e información 25,31 px | Grupos centrados, X centrada y siluetas originales | Verificado en Editor |
| Salida Host y Client | Cancelar, Cerrar y Salir | Cancelar ligero y centro variable por rótulo | Cancelar 34,38 px | Cancelar 41 px, acciones destructivas 56,88 px. Intervalos de 23,30 a 24 px, desfase de centro hasta 0,81 px | Centrado con cada glifo y rol. Advertencia de 103,66 × 93,97 px conserva su halo | Verificado en Editor y por rol con Photon |

La separación óptica bruta entre icono y texto varía cuando hay columnas o áreas separadas. Los botones de menú conservan el mismo eje para el icono y su separador. Las acciones laterales conservan columnas de iconos y de rótulos, de modo que el ancho de cada pictograma determina el intervalo visible. Consultar controles mantiene sus zonas de icono y etiqueta. Iniciar partida conserva tres zonas. En el modal de salida el pictograma destructivo destaca por jerarquía y ambos roles comparten altura. La corona de fila mantiene su escala de insignia para evitar invadir el nombre. [Perfiles reutilizables](07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-ópticos-del-frontend).

Las 18 capturas de Game View son previsualizaciones del Editor a tamaño nativo. Los cambios de disponibilidad y los pictogramas de rol se comprobaron adicionalmente en dos procesos Windows con Photon real. [Mediciones por instancia y resolución](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex2612/Comparacion_medidas.tsv>) · [Capturas 1920 × 1080](<C:/Users/aleja/OneDrive/Desktop/AquaVex_Revision_2.6.1.2/1920x1080>) · [Capturas 1366 × 768](<C:/Users/aleja/OneDrive/Desktop/AquaVex_Revision_2.6.1.2/1366x768>) · [Registro de Windows](<C:/Users/aleja/.codex/visualizations/2026/11/05/01a1aa36-5800-7b63-886d-50047978f67e/AquaVex2612/Windows/Events.txt>).

Los registros del Editor inicial y final reproducen la misma excepción de indexación al arrancar, en UnityEditor.Search. Las capturas se completaron en ambas resoluciones. La excepción no apareció en los registros de los dos ejecutables de la regresión final.
