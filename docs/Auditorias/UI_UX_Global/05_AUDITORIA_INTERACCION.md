# Interacción y accesibilidad

El CanvasScaler de Frontend usa referencia 1920 × 1080. EventSystem y módulo de Input System son comunes. FrontendNavigator coordina el modal de unión con TMP; detecta Escape nativo del campo. SettingsPresenter tiene manejo específico de teclado, nombre y capa informativa. LobbyView cicla controles visibles y los presentadores de salida y modalidad delegan el desplazamiento en FrontendModal. La exclusividad pertenece al flujo de presentadores. Manipular SetActive en una vista previa puede saltarse esa garantía y no constituye prueba de defecto.

La disponibilidad de Listo incluye forma y texto. ACTUAL/LLENO, aviso de anclaje y etiquetas ayudan a interpretar bloqueos. La tarjeta de modalidad tiene un estado confirmado y otro de borrador. Espera del Client es informativa. El riesgo verificable es que existen rutas de entrada separadas que hacen necesaria una prueba por pantalla después de cambiar el Graphic o Selectable. La auditoría estática no acredita fallos de Tab o Escape.

Protocolo posterior: pulsación física Tab/Mayús+Tab, Enter y Escape; foco lógico frente al contorno visible; abrir con teclado y ratón; restaurar foco al origen al cancelar; cerrar con operación pendiente; comprobar que un foco no activa la acción y que el fondo no recibe clicks. Medir contraste efectivo por región y estado, 4,5:1 para texto normal y 3:1 para texto grande y gráficos funcionales. Los colores sólidos no representan el contraste sobre fondos ilustrados o cambios de tintado. Medir a ambas resoluciones y con error, texto dinámico y nombre largo. Sin dictamen de conformidad formal.

## Validación de interacción 2.6.4

Base `770340d` en `dev`. Se conservan las rutas independientes de TMP, uGUI y los presentadores. Cada cambio se limita a la ruta o instancia que reprodujo el defecto.

| ID | Pantalla | Control | Reproducción | Corrección | Estado |
| --- | --- | --- | --- | --- | --- |
| UX-INT-001 | Menú | Navegación direccional | Después de cerrar Unirse, una sola pulsación de abajo saltó de Unirse a Salir. La adyacencia uGUI de Unirse era Ajustes. | El módulo UI tiene prioridad para movimiento mientras su acción esté habilitada. La ruta auxiliar queda disponible si la acción no está activa. | Corregido y repetido con entrada de Windows. |
| UX-INT-001 | Controles | Volver a ajustes | Un Enter dejó Controles visible en las dos resoluciones. El registro de diagnóstico confirmó cierre por OnGUI y reapertura por Input System en el mismo fotograma al restaurarse el foco en Consultar controles. | Ajustes cede el envío si la tecla forma parte de la acción Submit activa. Conserva la vía auxiliar para las teclas sin binding. | Corregido y repetido con entrada de Windows. |
| UX-INT-002 | Menú | Crear sala privada | El hover y el foco compartían un contorno luminoso difícil de distinguir en el ejecutable base. | Reflejo interior de foco exclusivo de esta instancia. | Corregido. Visible con foco solo y foco con hover. |

El reflejo mantuvo un contraste local de 9,0:1 en ambos tamaños. El muestreo de las capturas de foco comparó RGB (185, 240, 255) del trazo con RGB (22, 64, 81) de la superficie adyacente. El trazo ocupa 3 píxeles a 1920 × 1080 y 2 a 1366 × 768 en esa muestra. Recibir el foco, recorrerlo y hacer clic estando bloqueado dejaron la sesión inactiva.

| Pantalla | Entrada del sistema | Eventos uGUI, previsualización y pruebas |
| --- | --- | --- |
| Menú | Arriba/abajo, Enter, clic y cambio ratón/teclado. Foco y hover repetidos en ambas resoluciones. Creación real por clic. | Eco lógico del foco, condición bloqueada inducida y comprobación de raycast. |
| Unirse | Campo inicial, Enter en vacío, Tab/Mayús+Tab, Escape, X, Cancelar, clic de fondo bloqueado y foco restaurado. | Captura del error. Unión real por uGUI y por entrada del sistema. La repetición con un Host sin ventana confirmó escritura, Ctrl+A, Ctrl+V y Enter en el Client. Queda pendiente estresar envíos duplicados durante la espera. |
| Ajustes y Controles | Foco inicial y Tab desde el nombre, apertura por clic, retorno a Ajustes al pulsar Enter, Escape o clic y restauración del foco. | Estados inducidos de Guardar, Consultar controles y ambos retornos. La vista de bindings se contrastó con el módulo activo. Guardado y persistencia de nombre y volumen no se repitieron en esta etapa. |
| Lobby | Tab/Mayús+Tab en el Host, Salir y copia del código al portapapeles por clic. Ambos roles verificaron selección de equipo, Listo y Cancelar listo por clic. Inicio permaneció bloqueado con un Client sin preparar. Con ambos listos, un clic del Host llevó los dos procesos a NavalArena en 1v1. | Dos procesos con Photon real para estados dinámicos y cambio replicado 1v1, 2v2 y 3v3. EditMode verifica las acciones excluidas del Client, ACTUAL/LLENO y la espera pasiva. |
| Modalidad | Cancelar por clic recuperó el foco en Cambiar modo. | Aplicación y réplica entre dos procesos por eventos uGUI. EditMode distingue ACTUAL, borrador e incompatible y verifica el bloqueo durante Aplicar. |
| Salida | En Host, clic, Escape, Enter y vuelta al botón de origen. En Client, clic y Escape con foco seguro y restauración. | Apertura y cancelación de ambos roles, foco seguro, exclusividad, bloqueo durante cierre, reincorporación y limpieza de Runner con Photon real y eventos uGUI. |

Pasaron 48/48 pruebas EditMode. El build de desarrollo Windows x64 terminó con 0 errores y 0 avisos. Se compararon los 33 archivos por SHA-256 y se verificó que los .meta de los recursos protegidos coincidían con la base. La referencia nueva aparece en la única instancia del botón y se cargó en el ejecutable.

[18 capturas de Game View y lámina de interacción](<C:/Users/aleja/OneDrive/Desktop/AquaVex_Revision_2.6.4/>). Las ocupaciones completas 3v3 de Game View son previsualizaciones. Participaron dos jugadores reales en la regresión de Photon. La entrada de Client se verificó con el Host sin ventana para aislar el primer plano. El ensayo de dos ventanas simultáneas no aseguró entrada reproducible del Client. Las partidas completas con cuatro y seis correspondientes a AV-06-14 siguen pendientes.

## Regresión global 2.6.5

Unirse mantiene una sola solicitud, un Runner y un modal durante la espera controlada. Enter abre el formulario sin enviarlo, y Salir ejecuta el cierre normal del jugador. Se verificaron la persistencia de nombre y volumen, las tres correcciones de 2.6.4 y la regresión Host/Client con Photon. Véase la [matriz por método y resolución](12_VALIDACION_GLOBAL_FRONTEND.md#matriz-de-pruebas).

Cierre de 2.6.5. La revisión visual externa fue aprobada y las pruebas nativas F21 y F22 quedaron verificadas. [Resultados](12_VALIDACION_GLOBAL_FRONTEND.md#resumen-final).
