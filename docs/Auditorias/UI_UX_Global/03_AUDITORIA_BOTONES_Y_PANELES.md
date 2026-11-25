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
