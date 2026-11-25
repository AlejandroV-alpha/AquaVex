# Botones, placas y marcos

El [anexo serializado](10_REFERENCIAS_SERIALIZADAS.md) aporta 15 botones directos más las instancias anidadas y sus overrides, 181 entradas gráficas, caja, componente y referencia. La transición de Button y el dibujo de su Graphic son responsabilidades distintas.

| Categoría | Candidato existente | Parametrización y riesgo |
| --- | --- | --- |
| Principal | APLICAR de LobbyModeModal | Perfil hexagonal y halo continuo con texto e icono. Exponer colores y alcance por rol. Distinguir Confirmar habilitado de borrador sin aplicar. |
| Inicio del Host | INICIAR PARTIDA en LobbyScreen | Separación, play y cheurones sirven a una acción de mayor anchura. Preservar geometría y permisos. |
| Positiva | ESTOY LISTO | Verde con check y texto; Cancelar listo emplea un estado visual distinto. Preservar navegación y sincronización. |
| Secundaria | CANCELAR de LobbyExitModal | Hexágono de 406 × 88, doble cheurón, azul profundo, reflejo superior y halo corto. No heredar sus dimensiones en otros modales. |
| Destructiva | CERRAR SALA / SALIR, LobbyExitModal | 398 × 88, contorno rojo y caja idéntica en ambos roles. Mantener peligro y confirmación. |
| Navegación | Volver al menú, SettingsScreen | Dirección explícita. Mantener retorno de foco. |
| Equipo | SelectA/B, LobbyScreen | Misma forma; estados ACTUAL y LLENO con rótulo. Unificar parámetros por equipo sin equiparar selección, foco y bloqueo. |
| Opción | Tarjeta de LobbyModeModal | Permite distinguir ACTUAL, borrador, incompatibilidad y foco. Mantener hitbox, jerarquía y confirmación. |
| X | X de Modalidad y Salida | Perfil procedural compartido. Revisar reemplazo del trazo de Unirse antes de adoptar. |
| Bloqueada y pasiva | Inicio bloqueado y Esperando al anfitrión, LobbyScreen | Conservar rebaje de color en bloqueo y placa mate pasiva sin acción. |

## Dependencias

Frontend.unity → MainCanvas / EventSystem → MainMenuScreen, SettingsScreen y LobbyScreen. MainMenuScreen → AngularMenuButton y JoinRoomModal → ModalErrorBanner. LobbyScreen → LobbyPlayerRow, LobbyModeModal, LobbyExitModal y AngularMenuButton. LobbyPresenter alimenta LobbyView, que entrega datos a LobbyPlayerRow y configura LobbyGlyph, AngularPanel y LobbyPalette. Las vistas de los modales usan FrontendModal para el foco y LobbyModePlate/LobbyModeDecoration para dibujar.

Menú y Unirse mantienen capas de PNG aprobadas; su borde, bisel y fondos tienen identidad propia. El lobby usa AngularPanel para geometrías parametrizadas y LobbyGlyph para cabeceras recortadas, rail y acentos. Las placas de modalidad y salida comparten LobbyModePlate: conservar el recorte poligonal y separar perfiles de forma, tratamiento y estado. Los marcos de salida y del selector justifican tamaños y perfiles distintos. La cabecera de equipo es referencia para integrar banda y marco mediante la misma geometría. Navy de las placas y blanco TMP deben compartir tokens de rol únicamente cuando su equivalencia esté comprobada.

## Estandarización de botones 2.6.2.1

| Familia | Referencia | Implementación anterior | Implementación final y reutilización | Excepción |
| --- | --- | --- | --- | --- |
| Principal | Aplicar | Malla hexagonal con halo cian continuo. Crear y Unirse usan capas PNG de AngularMenuButton. | Aplicar conserva su tratamiento de confirmación. Crear y Unirse comparten el prefab angular, su Target Graphic Outline y sus estados de color. | Las placas asimétricas del menú y Unirse conservan los biseles y reflejos integrados. |
| Secundaria | Cancelar de Salida | Cancelar en Modalidad y Salida usaban la misma malla con superficies, halo y reflejo distintos. | Un solo tratamiento en LobbyModePlate. Borde de 2 px, halo de 5 px y reflejo superior con posición relativa al corte. El foco añade un segundo reflejo de 1 px dentro del perímetro. | Modalidad conserva su corte de 28 px y su caja de 303 × 81 px. Salida conserva su corte de 30 px y su caja de 406 × 88 px. Cancelar de Unirse continúa en AngularMenuButton. |
| Positiva | Estoy listo | Guardar usaba el acabado AngularPanel de capas superpuestas. | Guardar adopta el borde fino y el reflejo interior del renderizador que usa Estoy listo. | Guardar conserva su acento verde local y su caja de 350 × 66 px. El pie del lobby conserva su perfil y estados dinámicos. |
| Destructiva | Cerrar sala y Salir | El mismo botón de Salida cambia de pictograma por rol. La acción lateral usa AngularPanel. | Se comprobó el perfil existente y se conserva la diferenciación de peligro. | Las acciones de salida del menú, lobby y confirmación conservan la intensidad de su contexto. |
| Navegación | Volver al menú | Consultar y los retornos usaban la malla anterior con acabados distintos. Solo Volver al menú tenía el separador de retorno. | Tres AngularPanel con borde de 2 px y reflejo de 1 px. Ambos retornos comparten corte de 40 px, caja de 642 × 89 px y separador cian inclinado 15° de 3 × 39 px. | Consultar mantiene el separador de 3 × 35 px, su caja de 694 × 68 px y su chevrón delantero. |
| Equipo y laterales del lobby | SelectA/B | Ambos equipos y las acciones laterales ya usan AngularPanel con corte proporcional del 32 % de la altura. | Se conserva el mismo renderizador, variando color y estado según el equipo. Cambiar modo y Copiar código comparten acabado secundario. | ACTUAL y LLENO conservan texto y significado. Salir conserva la semántica por rol. |
| Inicio, bloqueo y espera | Pie del lobby | AngularPanel con corte del 38 % en Inicio y Listo. Espera se presenta como placa mate. | Se comprobó la composición y la separación entre los estados de acción y espera. | Inicio mantiene las tres zonas internas y sus 648 × 98 px. Espera sigue sin Button. |
| Opción | Tarjetas de Modalidad | Las tres tarjetas comparten LobbyModePlate y cortes de 22 px. | El perfil conserva los tratamientos de ACTUAL, borrador, foco e incompatibilidad. | Se mantienen las cajas de 386–387 × 277 px. |
| Cierre | X de Modalidad y Salida | Ambas usan LobbyModePlate con corte de 8 px y el sprite CloseXIcon. | Se conserva el perfil compartido. Unirse usa el mismo pictograma sobre su placa aprobada. | La X de Unirse conserva su caja de 88 × 88 px y su bisel PNG. |

La UI se sigue componiendo en uGUI. Button controla estados y callbacks. AngularPanel y LobbyModePlate dibujan la superficie. En los controles intervenidos, los Target Graphics y las hitboxes mantienen su configuración. Las medidas y casos comprobados se registran en [TASKS](../../TASKS.md) y los [perfiles reutilizables](07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-botón).

### Recuperación del acabado 2.6.2.1.1

La comparación de Game View con el commit `6a19681` mostró que el borde fino reducía el bisel y el contraste vertical. Guardar, Consultar controles, Volver al menú y Volver a ajustes recuperan el acabado biselado existente de AngularPanel mediante su configuración local. El contorno tiene 2 px de diseño, el bisel interior se extiende hasta los 5 px desde el perímetro y la arista superior recibe el reflejo más luminoso. La superficie oscurece gradualmente de arriba abajo. El halo se reduce al 75 % de su alcance anterior, con un máximo de 7,5 px. Ambos retornos comparten color, corte y acabado. Los separadores, dimensiones ópticas, Target Graphics y hitboxes se mantienen.

## Paneles y placas 2.6.2.2

Punto de partida `b03b6de` (commit 25, rama `dev`). UI-PNL-001 se aborda conservando perfiles diferenciados donde el perímetro y sus elementos integrados lo requieren.

| Familia | Referencia | Resultado y reutilización |
| --- | --- | --- |
| Menú principal | Panel lateral y Multijugador privado | Se conservan la composición asimétrica y sus remates. |
| Ajustes | Identidad, Audio y Controles | Los tres paneles ya comparten AngularPanel con corte de 23 px y las cabeceras de sección de 26 px. Se conservan biseles, márgenes, campo, porcentaje y slider. |
| Consulta de controles | Placa INTERFAZ | Se mantiene el panel. ControlBindingsText alinea las entradas del Input System en dos columnas con 360 px de separación entre ejes de inicio y altura de fila de 60 px. El presentador conserva la generación del contenido. |
| Datos y conexión del lobby | Sala privada, código, ocupación y conexión | Se conservan las placas y los separadores informativos existentes. El separador de código y modo mide 2 × 45 px. |
| Equipos, filas y mapa | Ambas cabeceras y Arena Naval | Cabeceras de 528 × 62 px con bandas de LobbyGlyph recortadas contra el borde interior de AngularPanel. Se conservan filas, marcos de retratos, plazas y los intervalos de 24 px del mapa. |
| Estado | Advertencia y confirmación | Ambas variantes reutilizan la placa de preparación de 994 × 76 px. Se conservan los mensajes, la geometría y el color dinámico. |
| Modalidad y salida | Marcos de 1286 × 736 y 1060 × 472 px | LobbyModePlate mantiene perímetros propios y recorta sus bandas. Se conservan el panorama, los separadores, el halo de advertencia y las tarjetas de modalidad. |
| Unirse | Título y error | Dos placas limpias mantienen bordes, biseles y degradados. Las imágenes HeadingStripes y ErrorIcon se superponen únicamente a las superficies limpias y tienen raycast desactivado. |

El área visible a 1920 × 1080 es de 74,22 × 32,66 px para las franjas y 35,02 × 35,02 px para ErrorIcon. Las máscaras y referencias de los perfiles existentes se conservan. [Especificación de placas](07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-paneles-y-placas).
