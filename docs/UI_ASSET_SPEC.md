# AquaVex — Especificación de recursos UI/UX

Estado vigente revisado al cierre de la fase inicial, sobre la base `5c0b5d7` en `dev`. LobbyScreen es la interfaz pública desde 2.7.2 e integra el [selector de modalidad](#selector-de-modalidad-del-lobby-etapa-24) y la [confirmación de salida por rol](#confirmación-de-salida-del-lobby-etapa-25). El menú está aprobado visualmente. Ajustes y unión pública tienen pruebas registradas.
Fuentes: `AGENTS.md`, `docs/ART_DIRECTION.md`, `docs/TASKS.md` y [GDD v0.2](GDD_AquaVex_v0.2.md), especialmente §§2–3 y 10–16. Jerarquía: GDD (mecánicas y requisitos), ART_DIRECTION.md (autoridad visual absoluta), AGENTS.md (convenciones y arquitectura), TASKS.md (seguimiento y alcance), y esta especificación (aplicación). No redefine decisiones aprobadas.

## 1. Auditoría técnica actual

Base técnica contrastada con el repositorio. La evidencia de ejecuciones anteriores está en [TASKS.md](TASKS.md).

| Área | Evidencia local | Consecuencia |
| --- | --- | --- |
| Motor y paquetes | Unity 6000.5.6f1; URP 17.5.0; uGUI 2.5.0; Input System 1.20.0 en configuración del proyecto | Base elegida: uGUI + TextMeshPro, sin paquetes nuevos |
| TextMeshPro | Recursos esenciales y dos Barlow TMP SDF en `Assets/03_Art/Fonts/Frontend/` | Reutilizar las fuentes existentes y verificar glifos al integrar el lobby |
| Entrada | `activeInputHandler: 1`. El único EventSystem se configura como hijo de AppRoot en Bootstrap y usa las acciones UI de `Assets/InputSystem_Actions.inputactions` | El módulo y los recorridos de foco se conservan al cambiar de escena |
| Escenas | Build Settings: Bootstrap, Frontend, NavalArena y SampleScene, en ese orden; Bootstrap primera | Mantener escenas independientes; menú, formularios y lobby pertenecen a Frontend |
| UI serializada | MainCanvas, CanvasScaler, FrontendRoot y prefabs de frontend. EventSystem persistente en Bootstrap | Reutilizar FrontendNavigator y los componentes de presentación. LobbyScreen es la interfaz pública. |
| Presentación actual | LobbyScreen en el flujo público. `PrivateSessionDebugPanel.OnGUI` reservado para diagnósticos en Editor y Development | Frontend reconstruye la vista pública y la vincula a la sesión vigente al regresar |
| Arranque | AppRoot persiste con el EventSystem de Bootstrap, inicializa `PrivateSessionController` y `SessionTransitionOverlay`, y carga Frontend. Instancia `PrivateSessionDebugPanel` solo en Editor y Development | El servicio de sesión y la superficie de transición siguen disponibles entre escenas |
| Sesión | PrivateSessionController crea Runner raíz con NetworkSceneManagerDefault, SessionMatchManager y PrivateSessionShips | Reutilizar operaciones de conexión y cierre; no duplicar Runner |
| Estado/transiciones | NetworkSessionState persistente mediante Runner.MakeDontDestroyOnLoad; SessionMatchManager solicita cargas Fusion y confirmaciones | UI consume datos, no dirige cargas conectadas ni decide autoridad |
| Resolución | CanvasScaler a 1920 × 1080 con ajuste 0.5. Ventana redimensionable pendiente de decisión | Menú revisado en 1920 × 1080, 1366 × 768 y 16:10 |
| Arte UI | Emblema experimental en `03_Art/UI/Emblems`; gráficos de depuración Photon son de terceros | No reutilizar gráficos Photon como identidad de AquaVex |

Organización: prefabs en `Assets/02_Prefabs/UI/Frontend/`, sprites en `Assets/03_Art/Sprites/Frontend/`, identidad en `Assets/03_Art/UI/` y fuentes Barlow en `Assets/03_Art/Fonts/Frontend/`.

## 2. Decisiones de arquitectura UI

- uGUI + TextMeshPro exclusivamente; sin UI Toolkit, frameworks, contenedor DI ni bus general de eventos.
- FrontendRoot aloja el menú bajo MainCanvas y su CanvasScaler. Un EventSystem activo por instancia; desuscribir eventos al destruir vistas.
- Vistas: componentes de prefabs que muestran datos simples y emiten intención del usuario. No conocen Fusion, RPC, NetworkRunner ni objetos de red.
- FrontendPresenter: coordina acciones y actualiza vistas. FrontendNavigator: pantalla/modal local activo. Evitar un controlador distinto para cada botón.
- Adaptador de presentación junto al servicio: traduce estado/callbacks Fusion a datos simples y comandos de aplicación. Mantener autenticación y validación en autoridad.
- AppRoot y el servicio de sesión persisten entre escenas. El Runner persiste mientras su sesión esté vigente y se limpia al cerrarla. Frontend reconstruye su Canvas y la pantalla a partir del estado vigente al regresar.
- `SessionTransitionOverlay` es un componente de AppRoot que crea un Canvas hijo persistente. El overlay consulta la fase y la carga local mediante PrivateSessionController y libera el bloqueo de entrada al ocultarse.
- Cargas de mapa y retorno conectado continúan bajo control del Host mediante Fusion. Navegación local de pantalla no cambia escenas de red.

| Pantalla/estado | Información y acciones en español | Composición principal |
| --- | --- | --- |
| Menú | AquaVex, «Combate naval táctico», Crear sala privada, Unirse con código, Ajustes, Salir | Panel izquierdo, acción principal cian y barco protagonista a la derecha |
| Crear sala | Progreso, código confirmado o error tras pulsar Crear sala privada | Acción directa del menú; código autogenerado |
| Modal de unión | Código, Unirse, Cancelar y cerrar. Mostrar error dentro del modal y mantenerlo abierto | Fondo atenuado, campo TMP y aviso rojo con texto e icono |
| Modal de modalidad | Solo Host. Aplicar confirma un modo distinto y compatible con jugadores, equipos e incorporaciones pendientes. Cancelar o cerrar conserva el modo anterior | Tres tarjetas de 2/4/6 jugadores, con opciones incompatibles deshabilitadas y motivo visible |
| Lobby | Código y modo reales, conexión, cupos, Sin equipo, Equipo A/B, nombres, disponibilidad, mapa, cambiar de equipo, copiar código y salir | Una pantalla dinámica. Resumen superior, acciones laterales, equipos azul/naranja con contadores y cupos libres, mapa y franja inferior de preparación. Cada tarjeta muestra retrato genérico, silueta naval por equipo, nombre replicado y disponibilidad; corona solo para Host y «Tú» para el jugador local |
| Confirmación de salida | Host: «¿Seguro que quieres cerrar la sala?», Cancelar/Cerrar sala. Client: «¿Seguro que quieres salir de la sala?», Cancelar/Salir | Un modal con mensaje según el rol, fondo de lobby atenuado y foco en Cancelar. Cancelar/X/Escape restauran el foco. Evitar solicitudes de salida duplicadas |
| Espera | Esperando jugadores; motivo concreto por el que no puede iniciarse | Estado textual e indicador discreto |
| Conexión | Mostrar «Conectando», «Conectado», «Sincronizando…» o «Desconectado» según el estado real aplicable | Indicador textual con apoyo de forma o icono. «Conexión: Estable» y las barras de señal del mockup son ilustrativas; mostrar calidad solo si se mide |
| Carga | Cargando mapa; Esperando participantes | Indicador indeterminado, nunca porcentaje inventado |
| Error/cierre | No se pudo conectar / Sesión cerrada y causa comprensible; Reintentar o Volver al menú | Modal accesible; detalles técnicos fuera de la vista normal |
| Ajustes | Identidad, audio y controles según el [mockup vigente](Mockups/Frontend/03_Ajustes.png). Nombre visible ([2 a 15 caracteres](DECISIONES.md#nombre-visible)), Guardar, volumen general con porcentaje, Consultar controles y Volver al menú | Campo TMP, slider y vista de consulta de solo lectura. Nombre y volumen se guardan mediante PlayerPrefs |
| Retorno | Estado actual de sala; disponibilidad reiniciada | Reconstrucción del lobby sin cerrar sesión |

Aplicar la [política de salida del GDD](GDD_AquaVex_v0.2.md#037-salida-desconexiones-y-resultados). El Client vuelve al menú y libera su cupo; el cierre o la pérdida del Host termina la sesión sin migración y los clientes vuelven con un mensaje. El cierre voluntario cuenta con evidencia del prototipo. Los modales definitivos y la pérdida abrupta requieren validación propia. Resultados reales pendientes en AV-06-08.

## 3. Identidad visual y restricciones

Low Poly Sci-Fi Naval: estética de videojuego 3D, masas angulares amplias, superficies simplificadas, siluetas navales y tecnología discreta; mantener coherencia entre menú, lobby y futura interfaz de combate. Interfaz limpia y táctica, propia de videojuego; evitar tablas administrativas densas, militarismo realista, simulador hiperrealista, cyberpunk genérico y decoración excesiva.

La paleta se mantiene en [ART_DIRECTION.md](ART_DIRECTION.md). Equipo A azul, Equipo B naranja, verde para éxito y rojo para errores o peligro. Usar etiquetas, iconos y formas además del color. Las variaciones tonales no cambian los roles. Usar tipografía de titulares gruesa e inclinada sin sacrificar legibilidad.

Todo texto funcional en español correcto y mediante TMP: Anfitrión, Unirse, Crear sala, Equipo A, Equipo B, Listo, No listo, Iniciar partida y Ajustes. AquaVex conserva su nombre. Nombres técnicos de archivos, clases y propiedades no son etiquetas del jugador; no incrustar textos funcionales en imágenes. Las reglas sobre cadenas técnicas de C# no justifican quitar acentos al contenido visible: resolver la representación de textos respetando AGENTS.md y el español correcto.

## 4. Inventario mínimo y decisión sobre el emblema

El menú usa el logotipo oficial y un fondo naval ya producidos. Ajustes usa su fondo aprobado. El fondo de lobby queda reservado para la implementación definitiva. Los modales reutilizan el fondo de la pantalla que los abre.

**UI-ART-001 — AquaVexEmblem.png**

- Ruta inalterable: `Assets/03_Art/UI/Emblems/AquaVexEmblem.png`.
- Clasificación: recurso experimental generado con IA; candidato provisional de identidad; Sprite con transparencia; pendiente de aprobación visual definitiva.
- Coherencia observada: barco angular, puente reconocible, ondas geométricas, azul profundo/cian/azul aliado y ausencia de texto. Compatible con el lenguaje visual oficial.
- Limitaciones visibles: pequeños residuos periféricos de alpha y detalle del mástil susceptible de perderse al reducir. El volumen de la silueta debe probarse sobre fondo profundo, donde puede perder separación.
- Decisión: conservar sin eliminar, mover, sobrescribir ni limpiar. Otros recursos comparten lenguaje visual, no copian literalmente su composición.

## 5. Especificaciones técnicas de recursos gráficos

Dimensiones propuestas son tamaños fuente; no tamaños obligatorios de pantalla. P0: existente o necesario para funcionalidad; P1: identidad tras layout; P2: opcional, no bloquea entrega. No hay autorización de generación en este documento.

| ID / archivo propuesto | Pantalla y propósito | Descripción artística | Dimensiones / formato / alpha | Importación propuesta | Prioridad y dependencias |
| --- | --- | --- | --- | --- | --- |
| UI-ART-001 `AquaVexEmblem.png` existente | Menú; identidad compacta | Barco y ondas low-poly existentes | 1024 × 1024, PNG RGBA; alpha sí | Conservar Sprite Single, Alpha Is Transparency; meta confirma Single, sRGB, mipmaps desactivados, bilinear, clamp y lectura CPU desactivada. No cambiar ajustes ahora | P0 reutilización; aprobación visual pendiente; sin variantes nuevas |
| UI-ART-002 `MainMenuBackground.png` | Menú principal | Ilustración naval Low Poly Sci-Fi aprobada | PNG existente en `Assets/03_Art/Sprites/Frontend/Backgrounds/` | Sprite Single, bilinear, clamp, sin mipmaps. Mantener proporción y encuadre | Implementado |
| UI-ICON-001 `CreateRoomIcon.png` | Menú/crear; identificar acción | Símbolo geométrico de sala con signo más | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; ImageGen no necesario |
| UI-ICON-002 `JoinRoomIcon.png` | Menú/ingreso | Eslabones geométricos, sin letras rasterizadas | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; no generar variantes de color |
| UI-ICON-003 `SettingsIcon.png` | Menú/ajustes | Engranaje geométrico sencillo, contorno uniforme | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio |
| UI-ICON-004 `Host.png` | Tarjetas lobby | Corona angular del anfitrión | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; exclusiva del anfitrión; dar al rol un nombre comprensible para accesibilidad sin duplicar la marca visual |
| UI-ICON-005 `Ready.png` | Lobby | Marca geométrica de confirmación | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; No listo usa contenedor vacío y texto, sin segundo archivo |
| UI-ICON-006 `Warning.png` | Error/advertencia | Triángulo y signo simple, sin textura | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; error con etiqueta, no depender solo del símbolo |

Perfil Icono: Sprite 2D/UI, Single, Alpha From Input y Alpha Is Transparency, sRGB, bilinear, clamp, sin mipmaps ni Read/Write; máximo 128; sin compresión inicialmente para revisar bordes. Usar la paleta oficial y solo sus variaciones tonales justificadas, sin nuevos roles semánticos. Margen transparente uniforme; contornos legibles a 24–32 píxeles. Probar sobre fondo real. Single evita complejidad de corte; Multiple no se necesita. Un atlas posterior solo si el perfilado lo justifica; no crear versiones duplicadas de cada estado.

Los seis pictogramas pueden dibujarse como arte original determinista, sin pedir seis generaciones a ImageGen. Si su coste supera el beneficio, usar temporalmente etiquetas claras; no reemplazarlas por símbolos ambiguos. No producir un atlas generado con múltiples iconos difíciles de recortar.

No se requiere decoración raster adicional: separadores, esquinas, bandas y señales tácticas se construyen con geometría UI reutilizable. No se requiere miniatura de mapa mientras NavalArena sea la única opción; mostrar nombre. Una futura miniatura debe proceder de una captura representativa del mapa, no de una ilustración que prometa contenido inexistente.

## 6. Elementos construidos directamente en Unity

| Elemento | Construcción y reutilización | No necesita ImageGen |
| --- | --- | --- |
| Paneles/contenedores | Image y layouts; formas angulares propias si son necesarias; bordes escalables | No rasterizar pantallas completas |
| Botones | Button, Image, TMP y foco; normal, hover, seleccionado, pulsado, deshabilitado y ocupado | Sin texto incrustado ni imagen distinta por estado |
| Tarjeta de jugador | Prefab con nombre/identificador, corona exclusiva del Host, representación del barco, marca del participante local, equipo y disponibilidad | Sin avatar ni tarjeta pintada completa |
| Equipos A/B | Formas distintas, letras TMP y selección contextual | No generar badges con letras integradas |
| Código de sala | Campo TMP, ayuda, validación y selección de texto | No imagen del código ni teclado personalizado |
| Modalidad/mapa | Modal de modalidad y estado de mapa aleatorio; estado bloqueado durante carga | Sin ilustración por modalidad |
| Loader/espera | Forma radial o segmentos propios, animación mínima y texto | Sin GIF, video ni spritesheet de loader |
| Modales | Panel compartido, mensaje TMP y acciones explícitas | Sin ilustración de error por cada causa |
| Ajustes | Slider de volumen general y etiquetas; preferencia local compartida con el panel de pruebas | Consultar controles muestra las asignaciones en uso |
| Identidad AquaVex | `AquaVexLogo.png` en Image uGUI con Preserve Aspect | Incluye emblema y subtítulo. Los textos funcionales usan TMP |

Tipografía: aplicar los dos estilos [aprobados para el Frontend](DECISIONES.md#tipografía-del-frontend) mediante recursos TMP SDF independientes. Usar las variantes originales de Barlow y evitar aplicar negrita o cursiva sintéticas al estilo de títulos. Verificar tildes, ñ, ü, ¿¡, números y puntuación al probar las vistas.

Preparación TMP: reutilizar los dos atlas SDF existentes junto a los TTF. Para comprobar la cobertura en nuevas vistas, revisar el conjunto hexadecimal `0020-007E,00A1,00AB,00B0,00BB,00BF,00C1,00C9,00CD,00D1,00D3,00DA,00DC,00E1,00E9,00ED,00F1,00F3,00FA,00FC,2013-2014,2026` y probar nombres de 15 caracteres.

Los cuatro mockups de lobby representan estados de una sola vista. La franja inferior refleja la preparación real de la sala. La acción personal alterna «Estoy listo» y «Cancelar listo», con «Estoy listo» deshabilitado si falta equipo. Solo el Host ve Cambiar modo e Iniciar partida. Si la sala está lista, la vista Client muestra «Esperando al anfitrión» como texto. El adaptador expone estado confirmado de la sesión: ocupación, equipos, nombres replicados por PlayerRef, roles, disponibilidad y causas de bloqueo. Las vistas presentan y solicitan acciones. La autoridad y las reglas de admisión, modalidad e inicio siguen el [GDD §3.6](GDD_AquaVex_v0.2.md#036-lobby-modalidad-equipos-e-inicio).

El contrato público del [GDD v0.2](GDD_AquaVex_v0.2.md) exige ocho hexadecimales tras normalizar. La muestra de seis caracteres del mockup es ilustrativa. El menú genera el código automáticamente. El formulario público aplica el formato del GDD y conserva el texto introducido. La ruta técnica conserva los códigos manuales de 4 a 12 letras o números. El Host sorteará el mapa del catálogo jugable y lo sincronizará antes de cargar. Mostrar «Mapa: Arena Naval» si es la única opción, o «Mapa: Aleatorio» si hay varias y aún no se eligió. El prototipo carga NavalArena fija.

Ventana PC: `resizableWindow: 0` describe el estado actual. Decidir si la versión final permitirá redimensionado, en coordinación con AV-07-09 pendiente. No está aprobado cambiar ProjectSettings; probar diferentes resoluciones sigue siendo necesario aunque la ventana no sea redimensionable.

Consultar las [diez referencias vigentes](GDD_AquaVex_v0.2.md#112-pantallas-modales-y-estados) y su [registro de aprobación](DECISIONES.md). Reutilizar composición y semántica mediante controles nativos y TMP. Los estados ilustrativos, incluida la corona de la vista Client, se ajustan a las reglas del GDD.

## 7. Orden recomendado de producción

1. Preparar técnicamente uGUI + TMP y usar la tipografía aprobada (AV-01-12).
2. Construir componentes base reutilizables, navegación local y contratos de presentación; datos de prueba sin Fusion en vistas (AV-01-12).
3. Menú visual implementado con logotipo oficial, textos españoles y controles uGUI reutilizables (AV-01-13).
4. **Aprobación visual registrada:** se contrastó el menú con el mockup. La [decisión](DECISIONES.md#aprobación-visual-del-menú-principal) y las pruebas en TASKS.md delimitan el alcance aprobado.
5. El fondo y los pictogramas del menú ya están integrados. Producir nuevos recursos únicamente para necesidades de las próximas pantallas.
6. Conservar la implementación verificada de Ajustes y del flujo público de salas. Cerrar sus revisiones pendientes y completar los estados restantes (AV-01-13/15).
7. Construir el lobby profesional con tarjetas reutilizables, selector de modalidad y confirmación de salida adaptada al rol (AV-01-14).
8. Integrar con Photon Fusion exclusivamente mediante el adaptador de presentación, reutilizando servicios y validaciones existentes; sustituir datos de prueba sin cambiar autoridad ni ciclo de sesión.
9. Separar definitivamente IMGUI y las herramientas de prueba de la experiencia normal, conservando capacidad de diagnóstico (AV-01-16).
10. Validar funcionalidad, aspecto y resoluciones con Host/Client y partidas consecutivas (AV-01-17). Ninguna tarea se completa mediante esta especificación.

### Composición visual base del lobby (etapa 2.2)

`Frontend.unity` aloja una instancia inactiva de `LobbyScreen.prefab` bajo `MainCanvas/FrontendRoot`, como hermana del menú y Ajustes. Reutiliza el CanvasScaler 1920 × 1080 con ajuste 0,5. Las regiones serializadas son Background, Header, RoomSummary, RoomActions, Teams, MapInfo, UnassignedPlayers y LobbyFooter. Las columnas usan instancias del mismo `LobbyPlayerRow.prefab`, con tres ranuras por equipo y espacio fijo para variar la capacidad. El carril de Sin equipo aloja seis nombres sin desplazar el pie. El mapa muestra Arena Naval.

Recursos reutilizados: LobbyBackground, logotipo, ambas fuentes TMP Barlow, AngularPanel, AngularMenuButton, placas de menú, chevrón, separador y pictogramas de personas, cadena, ajustes y salida. La corona es geometría angular uGUI. Las imágenes definitivas siguen pendientes. Los espacios establecidos para su futura sustitución son:

| Elemento | Fuente prevista | RectTransform a 1920 × 1080 | Área renderizada aproximada a 1366 × 768 |
| --- | --- | ---: | ---: |
| Retrato | 256 × 256, PNG RGBA | 52 × 52 px | 37 × 37 px |
| Silueta naval | 256 × 96, PNG RGBA | 88 × 33 px | 63 × 23 px |

La previsualización exclusiva del Editor se abre en Play Mode desde `AquaVex > Lobby Preview`. Inicial, Incompleto, Preparado y Client usan datos ilustrativos fuera de Fusion. Hay muestras adicionales para dos y cuatro plazas y seis participantes sin equipo. En esa etapa, el flujo público aún usaba el lobby temporal IMGUI. Las capturas de Game View se conservan fuera del repositorio para revisión visual.

### Refinamiento visual del lobby (etapa 2.2.1)

El mismo prefab usa dos placas en el resumen superior. La izquierda separa código y modalidad. La derecha presenta total y participantes sin equipo con un retrato provisional y marca de anfitrión para el caso inicial; al aumentar la ocupación usa dos columnas de hasta tres nombres. Las columnas de equipos conservan posiciones fijas en 1v1, 2v2 y 3v3. Los selectores laterales pasan de 355 a 378 px de ancho y las acciones inferiores de 82 a 120/123 px de alto a 1920 × 1080. Los tamaños reservados para retrato y silueta de la tabla anterior se conservan.

Se reutilizan el fondo, logotipo, Barlow, AngularPanel y AngularMenuButton. Las instancias de botón tienen capas y colores propios del lobby. LobbyGlyph dibuja los pictogramas tintables mediante geometría uGUI. La espera del Client es pasiva y ocupa el lugar del inicio. El encuadre del fondo se ajustó de forma proporcional; la isla y la posición de los barcos siguen condicionadas por la ilustración original. El retrato y la silueta final están pendientes. Las capturas de ambas resoluciones están fuera del repositorio.

### Integración del arte del lobby (etapa 2.2.3)

El fondo actualizado conserva `Assets/03_Art/Sprites/Frontend/Backgrounds/LobbyBackground.png` y el GUID `782c9f7d28a452242b2c34e90b34a49d`. El PNG de 1672 × 941 mantiene su importador existente. Se compararon el ajuste proporcional, el encuadre de 2.2.1 y un zoom intermedio en Game View. Se escogió 1920 × 1080 de referencia, posición (0, 0), `Preserve Aspect` y sin zoom añadido. Conserva ambas esquinas inferiores y el margen derecho. LowerShade conserva su intensidad para sostener el contraste detrás de las acciones.

| Sprite bajo `Assets/03_Art/Sprites/Frontend/Lobby/` | PNG original | Tamaño importado | Uso |
| --- | --- | --- | --- |
| `LobbyPlayerPortrait.png` | RGBA, 1254 × 1254 | 256 × 256 | Retrato sin tinte en filas ocupadas y resumen compacto; color de equipo en el marco, corona independiente |
| `LobbyShipSilhouette.png` | RGBA, 2172 × 724 (3:1) | 256 × 85 | Sprite único, tinte por equipo y proporción conservada dentro de 88 × 33 px |

Ambos sprites usan Single, Full Rect, sRGB, alfa de entrada con Alpha Is Transparency, filtrado bilineal, Clamp, sin mipmaps ni compresión, máximo 256. Se normalizó el RGB visible de la silueta a blanco conservando el alfa y el tamaño del lienzo. Las aberturas del dibujo se conservan. Se mantiene el espacio de retrato de 52 × 52 px y el de silueta de 88 × 33 px a 1920 × 1080, equivalentes a unos 37 × 37 y 63 × 23 px a 1366 × 768. El resumen añade el anfitrión cuando todos tienen equipo y mantiene la lista de seis personas sin equipo. El artista conserva la revisión final de fidelidad, en particular el ritmo entre la ilustración y las placas y la legibilidad a menor escala.

### Pulido visual del lobby (etapa 2.2.4)

Se mantienen los tres PNG, sus importadores y el encuadre proporcional de 2.2.3. Se conservan una pantalla, un prefab de fila y la previsualización del Editor. La composición sigue pendiente de revisión visual externa.

| Región | Medidas a 1920 × 1080 | Tratamiento |
| --- | --- | --- |
| Marca y cabecera | Logotipo en 389 × 130 px. Placa de 521 × 88 px con título TMP hasta 62 | Mayor presencia del título, acento naranja superior y carril angular continuo por debajo de las acciones |
| Resumen de sala | Placas de 70 px de alto. Candado de 45 × 44 px. Retrato de 52 × 52 px | Código cian, etiqueta Modo, ocupación como unidad, identidad del Host con corona dorada y marca local cian. Hasta seis nombres en dos columnas |
| Acciones laterales | 381 px de ancho. Selectores de 84 px de alto y acciones secundarias de 70 px. Separaciones de 14–15 px | Celeste para A, naranja para B, azul para acciones secundarias, rojo para salida y pictograma de deslizadores para cambiar modo |
| Cabeceras de equipos | Título TMP hasta 46 y cupos hasta 43 | Degradados azul y naranja, tridente, corte diagonal y contador independiente |
| Fila | 522 × 77 px. Retrato de 62 × 62 px y marco de 68 × 68 px. Silueta en 101 × 37 px (unos 101 × 34 px de sprite proporcionado), disponibilidad de 30 × 30 px y corona de 23 × 20 px | Nombre TMP de 19 a 30 con autoajuste. «Tú» en un área propia de 54 × 27 px. Disponibilidad TMP de 20 a 27 con icono y texto. Plaza vacía con silueta gris de 52 × 52 px |
| Mapa y preparación | Pictograma de 150 × 113 px. Franja con icono de 49 × 45 px | Arena Naval, franja de altura estable y grupo de icono y texto centrado. Ámbar para advertencia y verde para confirmación |
| Acciones inferiores | Listo de 472 × 120 px e inicio de 638 × 123 px. Pictogramas en 67 × 67 px | Verde para Estoy listo, cian para Cancelar listo e Iniciar partida, gris para bloqueos y espera del Client sin interacción |

El retrato mide unos 44 × 44 px a 1366 × 768. El sprite naval usa azul `#3F82C5` o naranja `#F0A245`, y el retrato conserva sus colores. Los tonos de producción incluyen cian `#24E6FF` para marcadores locales, verde `#5AFD9A` para disponibilidad positiva y naranja `#FF971E` para remates. En la captura Preparado Full HD se midieron muestras puntuales de 6,34:1 y 5,92:1 para blanco sobre las bandas de A y B, 13,88:1 para Listo y 10,51:1 para el pictograma de mapa. Las mediciones restantes por estado se mantienen en los criterios de aceptación.

### Ajuste fino del lobby (etapa 2.2.5)

El pie conserva sus dos zonas. Las acciones y la espera miden 98 px de alto a 1920 × 1080. La franja mide 62 px y el separador central 2 × 70 px. El inicio usa un icono de reproducción delineado, corte diagonal y cheurones. «Cancelar listo» usa un cian más sobrio. La espera del Client tiene acabado mate y las acciones bloqueadas conservan el contorno gris. Los biseles y el alcance del halo se ajustan por placa.

El resumen integra la etiqueta «ANFITRIÓN» junto al nombre y conserva la corona y la marca local «Tú». La vista compacta mantiene seis participantes visibles. En cada fila, la silueta ocupa una caja de 87 × 37 px con proporción conservada, dejando 15 px hasta el área del icono de disponibilidad. La etiqueta «Mapa:» queda separada del título «Arena Naval».

### Cierre visual del lobby (etapa 2.2.6)

El pie conserva su altura de 98 px, la geometría angular y el separador. En la previsualización, «Iniciar partida» y «Cancelar listo» recuperan el cian, «Estoy listo» disponible usa verde y las acciones bloqueadas se presentan en gris sin halo. Los contornos se aplican sobre rellenos oscuros con un halo de hasta unos 4 px a 1920 × 1080. El triángulo delineado y la espera mate se conservan. La franja de preparación mantiene sus 62 px y refuerza el ámbar y el verde en el borde.

El resumen de una sala incompleta separa «Sin equipo», anfitrión con retrato y corona, y ocupación. El indicador «(Tú)» acompaña al nombre correspondiente. Con seis participantes sin equipo, la lista compacta conserva la corona junto al anfitrión y la ocupación en su propia columna. La etiqueta de rol redundante de 2.2.5 se retira.

**Actualización 2.7.4.1.** La placa «Sin equipo» conserva su caja de 766 × 73 y el CanvasScaler de referencia. El icono y el contador local, los nombres y la ocupación total ocupan tres regiones fijas. La lista y «SIN EQUIPO · N» usan el mismo conjunto, con equipo 0 y orden por identificador replicado. La ocupación mantiene su propio formato de participantes y capacidad. Si el Host aún está sin equipo, su corona se dibuja junto al nombre en la lista. Cuando se asigna, su identidad queda en la fila de su equipo.

Con una a tres personas se usa una columna centrada verticalmente. Con cuatro a seis se reparten los nombres en dos columnas de hasta tres filas, leyendo de arriba abajo y de izquierda a derecha. El nombre y «(Tú)» se ajustan al ancho de su fila. En una sala confirmada, cero deja la zona central vacía y mantiene ambos contadores. Durante la sincronización inicial no se muestran cupos sin confirmar.


Los selectores mantienen los colores azul y naranja. Las flechas indican un equipo disponible, «ACTUAL» identifica el equipo propio aunque esté completo y «LLENO» identifica un destino sin cupo. Los estados de esta etapa se muestran con datos de previsualización.

### Fidelidad visual del lobby (etapa 2.2.7)

La pantalla y el prefab de fila existentes usan las siguientes cajas a 1920 × 1080 con origen arriba a la izquierda. El CanvasScaler conserva la misma referencia a 1366 × 768.

| Región | X | Y | Ancho | Alto |
| --- | ---: | ---: | ---: | ---: |
| Sala privada | 478 | 43 | 490 | 85 |
| Resumen izquierdo | 219 | 307 | 755 | 73 |
| Resumen derecho | 981 | 307 | 766 | 73 |
| Selector A | 31 | 407 | 358 | 85 |
| Selector B | 31 | 514 | 358 | 85 |
| Cambiar modo | 31 | 620 | 358 | 70 |
| Copiar código | 31 | 711 | 358 | 70 |
| Salir de la sala | 31 | 804 | 358 | 70 |
| Equipo A | 426 | 407 | 552 | 347 |
| Equipo B | 1000 | 407 | 552 | 347 |
| Mapa | 1576 | 407 | 311 | 347 |
| Franja de preparación | 546 | 789 | 994 | 76 |
| Estoy listo y Cancelar listo | 429 | 899 | 474 | 98 |
| Inicio y espera pasiva | 983 | 899 | 648 | 98 |
| Separador central | 943 | 911 | 2 | 74 |

En Client se oculta Cambiar modo y las acciones de copiar y salir ocupan Y=620 y Y=711. Las placas laterales, el pie y la franja tienen seis vértices y puntas centradas. Su profundidad lateral es el 32 %, 38 % y 42 % de la altura, respectivamente. El borde de 2 px y el reflejo de 1 px usan la misma geometría. El halo interpolado tiene referencias a 4 y 9 px, con un límite de 10 px en puntas. La espera pasiva y las acciones deshabilitadas carecen de halo.

El lateral mantiene el borde derecho en X=400 entre Y=382 y Y=865. Sus botones terminan en X=389. En la diagonal inferior la superficie pierde opacidad desde Y=880 para conservar visibles la roca y la vegetación originales. El marco inferior parte de X=310 e integra el acento naranja de 7 px en su superficie naval escalonada. Los paneles de equipos y de Arena Naval conservan esquinas recortadas. Los equipos quedan separados por 22 px y el mapa por 24 px.

La [paleta de presentación del lobby](../Assets/01_Scripts/UI/Frontend/LobbyPalette.cs) aplica la especificación de esta vista y conserva los roles de [dirección artística](ART_DIRECTION.md). Las superficies base son `#071D30` y `#0C2940`, con `#35A8F5` para el equipo A, `#13D9F8` para interacción e identidad local, y `#FFA21B` para el equipo B. Las cabeceras usan un degradado saturado, corte diagonal y reflejo superior localizado. Disponibilidad `#14EB48` y `#A6B3C2`, advertencia `#FFBA20`, peligro `#FF354A`, corona `#FFCC32`, texto `#F5F8FC` y secundario `#A9B8C8`. El estado bloqueado conserva borde `#8793A2` y relleno `#303D4D`. El Client espera sobre `#152B40`.

Las filas miden 520 × 74 px, con 6 px de separación y margen lateral de 16 px. El retrato mantiene 62 × 62 px, la corona independiente 22 × 22 px y la disponibilidad una columna de 116 px con icono de 30 × 30 px y trazo de 2,75 px. La silueta habitual se presenta en 110 × 38 px. El alfa medido en el PNG ocupa un 91,57 % del ancho, unos 101 px visibles en esa caja. Los nombres y la disponibilidad usan Barlow SemiCondensed Regular con Bold de TMP. Las plazas vacías usan Italic de TMP sobre el mismo recurso. El proyecto carece de Font Assets nativos SemiBold y Medium Italic. El título y las acciones conservan Barlow Condensed ExtraBold Italic.

El nombre es texto literal. «(Tú)» es una etiqueta cian independiente, colocada a 5 px en las filas y al 83 % del tamaño del nombre. El caso extremo puede usar una segunda línea y ceder hasta 30 px de la caja naval. El resumen compacto muestra seis nombres de 15 caracteres con corona e identidad local, separados del contador de ocupación. El Host de Incompleto permanece sin equipo. Client sin equipo identifica al participante local y oculta las acciones del Host. La espera pasiva aparece cuando todos están listos. Estos escenarios pertenecen a la previsualización del Editor.

En una muestra de Game View, las cabeceras grandes alcanzaron 5,07:1 (A) y 3,20:1 (B) junto a los nombres. Son medidas puntuales sobre el gradiente local de lectura.

**Corrección geométrica de las cabeceras.** Ambas bandas, incluidos el degradado y los reflejos, se recortan con el mismo perímetro interior que define el borde exterior de 2 px. El corte diagonal del contador conserva su inclinación. En Game View a 1920 × 1080 y 1366 × 768 se verificó que ambas mallas alcanzan los dos chaflanes izquierdos y que sus vértices quedan dentro del marco. Los recortes ampliados frente al mockup y al render previo se guardaron en la evidencia externa `AquaVexCabeceras`.

### Integración funcional del lobby en desarrollo (etapa 2.3)

`LobbyView` mantiene las referencias de la pantalla aprobada. El prefab vincula el resumen, las acciones, el pie, las etiquetas de sala y los seis `LobbyPlayerRow` existentes. En `Frontend.unity`, el navegador de sesión vincula el presentador al controlador de la sesión privada activa. La vista recibe datos proyectados y emite las acciones de equipo, disponibilidad, copia e inicio. Conserva la distribución, los PNG, la geometría y la tipografía del commit 20.

El presentador distingue sincronización y conexión confirmada. Actualiza la ocupación, las filas visibles, los permisos y la franja a partir del estado replicado. Cada fila reutilizada recibe la identidad y disponibilidad de su ocupante, o recupera el estado de plaza vacía. El resumen y las filas identifican al anfitrión y al jugador local mediante `PlayerRef`. El cliente usa la placa pasiva de espera cuando se cumplen las condiciones de inicio.

En 2.3, `-avLobbyUi` habilitaba el lobby real en Editor y Development al crear o unirse desde Bootstrap. F8 alternaba con el panel de depuración y la ruta pública aún usaba IMGUI. El menú **AquaVex → Lobby Preview** del Editor usa muestras aisladas y comparte el renderizado de `LobbyView`. La ruta pública vigente se describe en la [auditoría técnica actual](#1-auditoría-técnica-actual).

En la etapa 2.3.1, Tab y Mayús+Tab recorren los controles visibles y habilitados del lobby. La confirmación de equipo o disponibilidad devuelve el foco al control que inició la solicitud si sigue disponible y el jugador no seleccionó otro. La placa de espera del Client permanece fuera del recorrido. F8 y la captura del código se verifican con el mismo Runner en el acceso de desarrollo.

### Selector de modalidad del lobby (etapa 2.4)

El prefab `LobbyModeModal` se instancia como hijo inactivo del lobby. Reutiliza el Canvas, EventSystem, oscurecimiento mediante uGUI, fuentes Barlow TMP, placas angulares y la silueta tintable de barco. La franja naval recorta el fondo de lobby, escalado proporcionalmente a 1240 × 698, desde Y=146 px de diseño medidos desde arriba. El logotipo existente conserva su subtítulo. La cabecera y el pie usan acentos vectoriales propios del estilo del proyecto. El marco compartido aporta chaflanes simétricos y las decoraciones recrean los acentos de la referencia.

Mediciones aproximadas de [05_ModalModalidad.png](Mockups/Frontend/05_ModalModalidad.png), normalizadas del original de 1672 × 941 al lienzo de 1920 × 1080. Origen superior izquierdo. Las cajas principales coinciden con las aplicadas al prefab.

| Región | X | Y | Ancho | Alto |
| --- | ---: | ---: | ---: | ---: |
| Marco exterior | 325 | 154 | 1286 | 736 |
| Placa del título | 703 | 172 | 717 | 76 |
| Logotipo | 365 | 180 | 288 | 87 |
| X | 1507 | 182 | 65 | 64 |
| Franja naval | 347 | 247 | 1240 | 173 |
| Descripción | 603 | 370 | 714 | 36 |
| 1 vs 1 | 365 | 429 | 386 | 277 |
| 2 vs 2 | 774 | 429 | 386 | 277 |
| 3 vs 3 | 1183 | 429 | 387 | 277 |
| Ayuda de compatibilidad | 363 | 741 | 519 | 76 |
| Cancelar | 942 | 738 | 303 | 81 |
| Aplicar | 1265 | 738 | 305 | 81 |

Cada tarjeta reserva 61 px para el título, 24 px para el indicador y dos columnas de siluetas de 135, 123 o 111 px de ancho según la modalidad. Las bandas restantes contienen el total y los jugadores por equipo. Los textos ACTUAL e INCOMPATIBLE ocupan la misma zona y la selección utiliza halo y relleno cian. El foco uGUI usa una modulación distinta y no altera el borrador.

La prueba de 2.4 arrancaba Unity con `-projectPath "<ruta de AquaVex>" -avLobbyUi`, abría `Bootstrap.unity` en Play Mode y pulsaba Cambiar modo tras crear una sala. F8 alternaba con el panel de pruebas y cambiar de vista descartaba el modal. En esa etapa, la ruta pública aún usaba IMGUI y la confirmación de salida quedaba para 2.5.

El presentador mantiene un borrador local y consulta `GetModeBlock` sobre el mismo lobby del Host. Aplicar valida y confirma sincrónicamente mediante el controlador de sesión. Tab y Mayús+Tab quedan confinados al modal. Cancelar, X y Escape descartan el borrador y devuelven el foco al botón de apertura cuando sigue disponible.

### Pulido del selector de modalidad (etapa 2.4.1)

Se conservan las cajas y posiciones exteriores de 2.4. El marco de 1286 × 736 usa chaflanes de 34 px, superficie
`#061B2D`, bisel `#0B2B43`, borde cian `#13D9F8` de 2 px, reflejos `#A8F5FF` de 1 px y halo interpolado hasta 9 px.
Los remates `#198DFA` y `#FFA21B` se recortan contra el perímetro interior. La pieza inferior derecha ocupa
aproximadamente el 36 % del ancho y tiene seis cortes. El título y los botones inferiores usan seis vértices.
La X conserva su caja de 65 × 64, con chaflanes de 8 px y un pictograma de 32 × 32 con trazo redondeado de 6 px.

El logotipo aprobado tiene una caja de 303 × 101 a partir de (32, 14). Su región visible es de aproximadamente
285 × 87 px, incluidos los márgenes alfa medidos. Incluye el subtítulo del recurso y queda encima de la franja.
El encuadre naval ocupa (5, 110, 1276, 151) en el marco y conserva la proporción del PNG. El fundido utiliza
opacidades de 0 %, 30 %, 75 % y 100 % al 55 %, 70 %, 85 % y final del recorrido inferior. Tiene solape de seguridad
en sus cuatro bordes para que el redondeo de píxeles del Canvas no revele el límite del recorte. La descripción
usa 32 px y ocupa (243, 230, 800, 34), sobre el tramo oscuro del fundido.

Las tarjetas tienen chaflanes de 22 px y tres bandas recortadas al mismo perímetro. Las divisiones empiezan
en Y=80 y Y=192. Los rellenos disponibles son `#082C45`, `#061E31` y `#071C2D`. Los seleccionados son
`#075064`, `#06323F` y `#07414C`, con borde de 3 px, núcleo luminoso de 1 px y halo gradual hasta 10 px.
El foco agrega dos reflejos interiores y se reconoce por separado. Las incompatibles conservan texto y pictogramas.
Las siluetas visibles miden aproximadamente 128, 120 y 105 px y usan `#35B7F3` y `#FFA21B`. Los participantes
tienen pictogramas de pareja o grupo de 44 px. Las etiquetas de modo usan 52 px, el indicador ACTUAL 16 px, el total
27 px y el detalle 22 px.

La información usa un círculo de 30 px, borde de 2,5 px y degradado `#194870` a `#102B47`. Cancelar tiene dos
cheurones y Aplicar un check abierto. Ambos conservan 81 px de alto, puntas de 28 px y texto de 34 px. Aplicar
bloqueado muestra un acabado gris azulado sin halo. Los pictogramas y decoraciones no reciben raycasts.
Se conserva Barlow Condensed ExtraBold Italic para títulos y acciones. Los pesos de cuerpo se aproximan
con el SDF instalado Barlow Semi Condensed Regular y el estilo Bold de TMP en descripción, total e información.
No se modificaron los PNG, sus importadores ni el mockup.

#### Correcciones finales del selector (etapa 2.4.2)

- **Franja naval.** Se ajustó el encuadre vertical con el sprite proporcional. El fundido alcanza el fondo opaco en
  Y=221,40 del marco. Los límites de los glifos TMP de la descripción son Y=230,98 a Y=261,00 a escala de diseño.
  Quedan 9,58 px entre el fundido completo y el texto, y 14 px entre el texto y las tarjetas. El contraste
  muestreado en ambas resoluciones fue 16,35:1.
- **Selección y Aplicar disponible.** Contorno cian de 3 px y núcleo de 1 px. El halo sigue el perímetro con
  opacidades de 45 %, 35 %, 20 %, 8 % y 0 % a distancias de 0, 2, 4, 7 y 10 px. Los estados de foco y bloqueo
  conservan sus tratamientos.
- **Cancelar y Aplicar.** Texto Barlow de 39,1 px, antes 34 px. Ambos rótulos miden 28,69 px de altura visible
  en TMP. El conjunto se centra dentro de cada botón, con 17 px entre el icono y el texto y 23,16 px de
  margen vertical respecto al interior del borde. Las cajas exteriores y los pictogramas se conservan.

### Confirmación de salida del lobby (etapa 2.5)

`LobbyExitModal.prefab` se instancia inactivo dentro de LobbyScreen. Usa el CanvasScaler y EventSystem existentes
y el mismo oscurecimiento RGBA (0, 8, 17, 156) del selector de modalidad. El lobby permanece visible y sincronizado
detrás del modal. [Mockup Host](Mockups/Frontend/06_ModalSalirSalaHost.png) · [Mockup Client](Mockups/Frontend/06.1_ModalSalirSalaCliente.png).

| Componente | Objetivo X, Y, ancho, alto | Implementado X, Y, ancho, alto |
| --- | --- | --- |
| Marco global | 430, 294, 1060, 472 | 430, 294, 1060, 472 |
| Logotipo | 64, 27, 280, 80 | 64, 27, 280, 80 |
| Separador superior | 380, 35, 2, 60 | 380, 35, 2, 60 |
| Placa del título | 416, 26, 504, 78 | 416, 26, 504, 78 |
| Cerrar | 964, 26, 66, 66 | 964, 26, 66, 66 |
| Advertencia | 110, 160, 116, 104 | 110, 160, 116, 104 |
| Separador central | 266, 153, 2, 109 | 266, 153, 2, 109 |
| Pregunta | 290, 146, 724, 62 | 290, 146, 724, 62 |
| Descripción | 290, 214, 724, 48 | 290, 214, 724, 48 |
| Cancelar | 122, 318, 406, 88 | 122, 318, 406, 88 |
| Confirmar | 560, 318, 398, 88 | 560, 318, 398, 88 |

Cajas locales a 1920 × 1080 salvo el marco. El marco tiene chaflanes de 32 px y remates naranjas recortados
por el mismo perímetro, con cuatro cortes inferiores. Los botones tienen seis vértices y puntas de 30 px.
El marco emplea `#061D30`, `#13D9F8` y `#C4FAFF`. Cancelar usa un degradado de `#194567` a `#0C2941`
y doble cheurón. La acción destructiva usa `#641C27` a `#310E18`, `#FF354A` y núcleo `#FFD0D1`.
El arco de apagado permanece abierto y el halo reutiliza la caída geométrica de 2.4.2. La advertencia
triangular combina `#FFBA20`, `#FFE37A` y `#3B2C12`. `LobbyModePlate` y `LobbyModeDecoration`
incorporan perfiles exclusivos de salida. Se conserva el recurso de logotipo con subtítulo y su proporción.
Dentro de la caja de 280 × 80 px, los límites de alfa del logotipo equivalen a aproximadamente 226 × 69 px visibles.

Los títulos usan Barlow Condensed ExtraBold Italic de 47 px y la pregunta y las acciones 43 px.
La descripción usa Barlow Semi Condensed Regular, 29 px para Client y ajuste del Host entre 27 y 29 px.
El icono y el rótulo destructivo se centran según el ancho de los glifos, con separación de 23 px.

| Rol | Título | Pregunta | Descripción | Confirmar |
| --- | --- | --- | --- | --- |
| Host | CERRAR LA SALA | ¿Seguro que quieres cerrar la sala? | Eres el anfitrión. Si sales, la sala se cerrará para todos los jugadores. | CERRAR SALA |
| Client | SALIR DE LA SALA | ¿Seguro que quieres salir de la sala? | Saldrás de esta sala y volverás al menú principal. | SALIR |

Cancelar recibe el foco inicial. Tab recorre Cancelar, Confirmar y X. Escape, X y Cancelar restituyen el foco
en Salir de la sala cuando sigue disponible. Ambos modales comparten la exclusión de foco en LobbyScreen.
El clic exterior no actúa. El presentador resuelve rol, fase y participante desde el Runner vigente y solicita
`PrivateSessionController.DisconnectAsync` una sola vez. La UI mantiene el bloqueo de acciones y de F8 mientras
espera el cierre. La limpieza del Runner, el regreso al menú y el aviso remoto usan el flujo existente.

#### Pulido localizado del modal de salida (etapa 2.5.1)

Las dimensiones de la tabla anterior registran la etapa 2.5. Desde 2.5.1, el logotipo ocupa una caja local en (56, 17.67) de 296 × 98.67 px. Su alfa efectivo pasa de aproximadamente 226 × 69 a 278 × 85 px. El extremo visible queda a unos 38 px del separador. El marco de 1060 × 472 px, los anclajes de título y X, los separadores y los botones de 406 × 88 y 398 × 88 px conservan sus medidas de 2.5.

| Región | Ajuste en coordenadas de diseño |
| --- | --- |
| Título y pregunta | TMP de 47 a 51.7 y de 43 a 47.3 respectivamente. Cada par Host/Client usa el mismo tamaño. Las tres diagonales conservan su posición. |
| Advertencia | Caja de 116 × 104 px, triángulo de vértices redondeados, borde de 8 px, reflejo interior y halo gradual de 8 px. La exclamación tiene un trazo de 10 × 30 px y un punto de 12 px separado por 7 px. |
| Descripción | Barlow SemiCondensed con el peso Bold de TMP. Host usa 29 y Client 31. Ambos textos quedan en una línea. Se ajustó el espaciado del Host para acomodar la frase completa. |
| Cancelar | Cheurones de 20 × 34 px, trazo de 7 px, separación de 4 px y 24 px hasta la caja del texto. Reflejo superior localizado. |
| Cerrar sala y Salir | Pictograma de apagado de 52 × 56 px con trazo de 8 px. El icono y el texto se centran juntos con 23 px de separación en ambas variantes. Se conserva el borde rojo de 3 px, el núcleo de 1 px y la caída del halo hasta 10 px. |
| Etiquetas de los botones | TMP de 43 a 49 en reposo. El tamaño de la etiqueta larga de la acción en curso se conserva en 43. |

Las nuevas geometrías y el reflejo pertenecen a los perfiles de salida. Las comparativas de mockup, etapa 2.5 y etapa 2.5.1 se conservan fuera del repositorio en `AquaVexLobby251`. El subtítulo del recurso oficial y las diferencias de fondo y remates propias de la composición se conservan. La evaluación externa sigue pendiente.

Medición de Game View a 1920 × 1080 por contraste de píxel: títulos de 34 a 37 px visibles, preguntas de 41 a 45 px y etiquetas de acción de 30 a 35 px. El cuerpo ámbar de la advertencia pasa de unos 102 × 89 a 110 × 93 px. La descripción mide 27 px visibles en Host y 29 en Client, con contraste de aproximadamente 16.3:1 entre glifo opaco y fondo en ambas variantes.

### Iconografía de frontend (etapa 2.6.1)

La familia aprobada Híbrido naval equilibrado usa maestros PNG blancos con alfa real. El perfil de importación es Sprite 2D, Single, Full Rect, 100 PPU, pivot central, sRGB, alfa de origen con Alpha Is Transparency, sin lectura, mipmaps ni Crunch, Bilinear, Clamp, anisotropía 1 y máximo 128 sin compresión. Los 32 PNG conformes se verificaron como RGBA32 de 128 × 128 en Unity. Los overrides de Windows desactivados heredan el perfil por defecto.

Los iconos se presentan mediante Image Simple con Preserve Aspect y sin raycast. Selección de equipo, grupos y ocupación usan el mismo PlayersIcon. El Host usa PowerIcon y el Client LeaveRoomIcon. La vista selecciona los sprites de disponibilidad a partir del estado que ya recibía del lobby. Los halos de los paneles, el fundido naval y las capas estructurales siguen dibujándose con sus componentes previos.

El [registro por recurso y estado](Auditorias/UI_UX_Global/02_AUDITORIA_ICONOGRAFIA.md#integración-de-iconografía-261) contiene los GUID, cajas de tinta y asignaciones. En 2.6.1.1 CopyCodeIcon pasa a 128 × 128 RGBA blanco y sustituye al eslabón de Copiar código. Unity verificó los 33 sprites. Los tres cheurones afectados recuperan el cian local #49DFEC. Los avisos principales de salida comparten halo ámbar procedural detrás de WarningIcon. El signo de error y las diagonales de Unirse siguen incorporados a sus placas y necesitan variantes de placa sin marcas para poder migrarse. [Mediciones y comparativas](Auditorias/UI_UX_Global/02_AUDITORIA_ICONOGRAFIA.md#correcciones-finales-2611).

En 2.6.1.2 las cajas internas se ajustaron según los límites alfa de los sprites y los glifos visibles de TMP en Game View. El mapa centra el ancla y ambos textos sobre un solo eje, con 24 px entre elementos. Los iconos principales del pie del lobby comparten 40 px visibles de altura y los títulos de Ajustes y Controles comparten 39 px. INTERFAZ utiliza las franjas de sección con 12 px de separación visible. Las medidas corresponden al lienzo de 1920 × 1080 y se validó su escalado a 1366 × 768. [Perfiles y excepciones](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-ópticos-del-frontend).

### Botones de frontend (etapa 2.6.2.1)

Cancelar de Modalidad y Salida comparte el acabado secundario de LobbyModePlate sobre sus cajas existentes. En 2.6.2.1.1 Guardar, Consultar controles y ambos retornos recuperan el acabado biselado de AngularPanel, con borde de 2 px, bisel interior hasta los 5 px, reflejo superior, degradado vertical y halo de hasta 7,5 px de diseño. Ambos retornos comparten un separador cian de 3 × 39 px inclinado 15°. Se conservan las capas PNG de AngularMenuButton para Menú y Unirse, así como la X de Unirse con su bisel integrado. Las dimensiones de hitbox, el tintado interactivo y el perfil óptico de los pictogramas se conservan. [Perfiles de composición](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-botón).

### Paneles y placas (etapa 2.6.2.2)

En Unirse, `JoinTitlePlateClean.png` y `ModalErrorPlateClean.png` mantienen las cajas, biseles y degradados de los originales. HeadingStripes y ErrorIcon son imágenes de presentación tintadas sin raycast. La diagonal que separa el icono de ingreso y el título sigue formando parte de la placa asimétrica. Consulta de controles dispone los bindings reales en filas de 60 px y dos columnas. [Perfiles y excepciones](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-paneles-y-placas).

### Tipografía, color e iluminación (etapa 2.6.3)

Conservar Barlow Condensed ExtraBold Italic SDF para jerarquía de titulares y acciones y Barlow SemiCondensed Regular SDF para lectura continua. Las medidas nominales, alturas visibles y excepciones se recogen en la [auditoría tipográfica](Auditorias/UI_UX_Global/04_TIPOGRAFIA_COLOR_E_ILUMINACION.md#perfiles-verificados-en-263). LobbyPalette comparte #061B2D entre Modalidad y el fundido naval y #FFBA20 con el halo ámbar. Se conservan la caída de 10 px del halo activo, 5 px de Cancelar y X, y 7,5 px del bisel de los botones de Ajustes y Controles.

## 8. Criterios de aceptación visual y técnica

- Identidad Low Poly Sci-Fi Naval coherente; no fotorealismo, cyberpunk genérico, texturas metálicas realistas ni plantilla administrativa. Arte original o IA, sin assets prefabricados externos.
- Paleta y roles oficiales, con transparencias/variaciones tonales justificadas. Objetivos de diseño: 4.5:1 para texto funcional y 3:1 para controles/señales esenciales frente a colores adyacentes. Son criterios de aceptación propuestos, no certificación de accesibilidad; medir la composición final y no asumir que cualquier combinación de la paleta cumple.
- Usar texto, icono o forma además del color para equipo, foco, Listo/No listo, error y selección. Estado deshabilitado legible; indicar por qué no se puede iniciar.
- CanvasScaler activo en Scale With Screen Size, referencia 1920 × 1080 y ajuste 0.5.
- Diseñar menú con columna de acciones y zona de identidad; lobby con equipos y resumen de sala. Orden de lectura estable, acción principal inequívoca, confirmaciones y errores junto a su contexto.
- Texto funcional propuesto de al menos 20 píxeles a escala de referencia; títulos y controles diferenciados. No reducir automáticamente hasta volver ilegible para acomodar textos.
- Sin recortes en 1024 × 768, 1280 × 720, 1920 × 1080 y 2560 × 1440; comprobar 21:9 mediante layout/recorte, sin estirar ilustraciones ni emblema.
- Foco visible y orden de Tab coherente; Enter confirma solo la acción prevista, Escape cierra el modal apropiado. No interrumpir escritura del código con navegación de otro control.
- Bloquear solicitudes duplicadas mientras se conecta; comunicar espera y errores recuperables. No inventar porcentajes, cancelación ni reconexión garantizada.
- Nada de RPC/Fusion en vistas; sin nueva escena por pantalla, Runner adicional ni cambios de SDK para presentar UI.
- Compartir materiales/sprites; desactivar Raycast Target en decoración; evitar actualizaciones de tarjetas sin cambios de datos, layouts reconstruidos continuamente y transparencias superpuestas innecesarias. Medir antes de añadir atlas o dividir Canvas.
- Emblema conservado con mismo archivo y GUID; no se aprueba definitivamente por estar importado. Pruebas a 64, 128 y 256 píxeles y sobre fondos claros/oscuros de la paleta, sin corregir el original en esta entrega.

Contraste calculado para colores sRGB sólidos y opacos, mediante luminancia relativa y (Lmáx + 0.05)/(Lmín + 0.05): cian/base 7.75:1; azul aliado/base 4.33:1; cian/azul aliado 1.79:1. El azul aliado sobre base no alcanza 4.5:1 para texto funcional; cian sobre azul aliado tampoco alcanza 3:1. Registrar para cada variación tonal su color base, uso y motivo de legibilidad, sin crear otro rol semántico. Transparencias, fondos ilustrados, estados y variaciones tonales requieren medición propia; corregir superficie, tono o jerarquía sin alterar semántica. La medición de contraste sobre el menú renderizado sigue pendiente.

## 9. Plan de validación y límites

1. Inventario: verificar dimensiones, alpha, Sprite Single, bordes, licencias/procedencia y glifos TMP de cada recurso producido. Confirmar que no hay texto funcional incrustado.
2. Revisión visual: capturas de menú, ingreso, lobby, espera, carga, error, cierre y ajustes; contrastes y consistencia con ART_DIRECTION. Aprobar el emblema por separado.
3. Entrada: mouse/teclado, foco, Tab/Enter/Escape, pegado de código, código inválido, doble clic y error de conexión. No declarar compatible gamepad sin probarlo y aprobar su alcance.
4. MPPM real: crear/unir, equipos A/B manuales, Ready y bloqueo/habilitación de inicio; ambos cargan NavalArena, retornan a misma sala, Ready reiniciado y segunda partida con mismo Runner.
5. Salidas: probar ambos contenidos del mismo modal, foco inicial en Cancelar, Cancelar/X/Escape sin desconexión, confirmación única y efectos distintos por rol. Probar pérdida abrupta del Host sin migración y notificación al Client.
6. Resoluciones: verificar los cuatro estados de lobby y ambos roles a 1920 × 1080 y 1366 × 768, además de la matriz indicada. Probar nombres largos, hasta seis participantes sin equipo, causa de bloqueo y opciones deshabilitadas. Usar procesos reales para validar cupos y replicación.
7. Rendimiento: observar CPU UI, reconstrucciones, memoria de texturas y legibilidad durante carga; registrar mediciones de la ejecución real, sin presupuestos inventados.

Evidencia registrada al commit 17: menú aprobado, salas públicas y Ajustes probados, identidad replicada validada con procesos Windows separados y flujo de partida de prueba 1v1 con IMGUI. Pendientes la implementación y validación del lobby profesional, su salida por rol, estados definitivos, separación de IMGUI y pruebas finales 2v2/3v3. Consultar [TASKS.md](TASKS.md) para el seguimiento.

### Interacción y foco de menú (etapa 2.6.4)

Crear sala privada muestra un reflejo interior de foco cian claro de 3 px en la referencia 1920 × 1080. Su eje se sitúa 27 px bajo el borde superior y cubre el 64 % central de la caja. Se renderiza también cuando coinciden foco y hover. La capa visual carece de raycasts y respeta el contorno, los sprites y la hitbox aprobados. Su contraste local renderizado es 9,0:1 en ambas resoluciones. Véase la [auditoría de interacción](Auditorias/UI_UX_Global/05_AUDITORIA_INTERACCION.md#validación-de-interacción-264).

### Validación global (etapa 2.6.5)

La [matriz final de validación](Auditorias/UI_UX_Global/12_VALIDACION_GLOBAL_FRONTEND.md) conserva las medidas y evidencias de las nueve interfaces a 1920 × 1080 y 1366 × 768. Los cambios de navegación y el enlace de Salir mantienen la geometría, la tipografía, las placas y los recursos aprobados.
## Estados de conexión y transición — 2.7.3

| Estado | Fuente | Presentación y salida |
|---|---|---|
| Creando sala | Operación pública de creación pendiente | Etiqueta del botón y menú bloqueado. Al fallar, el aviso dinámico muestra el error y el foco vuelve a Crear sala. |
| Uniéndose | Solicitud del modal pendiente | Ayuda contextual con campo, envío y cierre deshabilitados. Un fallo devuelve el foco al código. |
| Sincronizando | Snapshot, modalidad, Host o membresía local pendientes | Placa de estado ámbar y franja de sincronización. El lobby habilita acciones tras confirmar los datos. |
| Conectado | Membresía confirmada, sesión Cloud y recuperación inactiva | Placa verde y controles válidos según la autoridad. |
| Reconectando | CloudConnectionLost del Runner actual | Indicación ámbar y acciones incompatibles bloqueadas. IsInSession confirma la recuperación. |
| Conexión directa | HasGivenUpReconnecting en una sesión aún activa | Indica conexión directa y bloquea Copiar código. El cierre del lobby del Host sigue la política existente del servicio. |
| Inicio y carga | Fase 1 y callbacks del gestor de escenas | El overlay distingue inicio, carga local de Arena Naval y espera tras la carga local. La fase 2 cierra el overlay. |
| Regreso | Fases 3 y 4 de FinishTestMatch | La superficie persiste hasta la fase 0. Frontend reconstruye LobbyScreen y usa el mismo Runner. |
| Desconexión | Cierre del Runner | El overlay cubre el regreso local si se descarga la escena. El aviso del menú muestra el mensaje existente. |

Placa de transición de 720 × 106 px a 1920 × 1080, con Barlow Condensed ExtraBold Italic a 42, fondo navy y borde cian o ámbar según el estado. Foco y raycasts se bloquean durante la transición. Las medidas TMP de Game View confirmaron una línea para los mensajes probados en ambas resoluciones. En la primera entrega, QuickRejoin solo se comprobó mediante previsualización. La recuperación Cloud y la interrupción durante carga local se verificaron en 2.7.3.1. El texto de rechazo se resolvió en 2.7.3.2.

### Refinamiento de estados — 2.7.3.1

La placa conserva 720 × 106 unidades de diseño. El arco cian de actividad se dibuja con `LobbyGlyph` en una caja de 32 × 32 y gira a 300°/s en tiempo no escalado. Mantiene su fase al cambiar el mensaje y se oculta según el estado de sesión. El conjunto utiliza los límites visibles de TMP. Game View midió 16 unidades de separación, centro horizontal 0 y un mínimo de 124,78 unidades de margen horizontal en la caja entre los estados de transición probados. Los textos conservaron una línea a 1920 × 1080 y 1366 × 768.

La placa de transición concentra el mensaje mientras cubre el lobby. El retorno local al menú tiene prioridad al terminar la sesión. Durante una transición activa, una recuperación confirmada por Fusion toma prioridad visual hasta recuperar Cloud. Los cargadores y la membresía pendiente siguen distinguiéndose por sus fuentes reales.

El presentador retiene los datos confirmados del Runner que muestra durante la recuperación. Código, modalidad e integrantes se dibujan como referencia visual. El resumen y las filas se atenúan al 78 %. La vista deriva sus permisos de la sesión vigente y bloquea las acciones mientras recupera el estado. Crear y Unirse usan el contorno desaturado de acción bloqueada, atenúan su composición y retiran el glow separado. El campo Unirse conserva el código y libera la selección durante el envío.

Se verificaron el inicio, la recuperación y el agotamiento de QuickRejoin con un corte limitado al transporte UDP de Photon Cloud de un proceso de QA. Una carga local de NavalArena se interrumpió con la operación Unity aún pendiente y se comprobó el retorno al menú sin Runner. En 2.7.3.1, CT-06 aún mostraba el aviso genérico ante `ConnectionRefused`.

### Aviso de rechazo — 2.7.3.2

«La sala rechazó la conexión.» corresponde a `ConnectionRefused`. «La sala está llena.» se reserva para `GameIsFull`. La revisión visual externa de 2.7.3.1 aprobó su diseño. En 2.7.3.2 se verificaron los diez mensajes de Unirse y los cinco avisos del menú en ambas resoluciones. El aviso nuevo conserva una línea, con 336,43 unidades de ancho TMP y 20,05 unidades de separación del icono. La placa y la tipografía mantienen el tratamiento aprobado.

La revisión externa técnica y visual de las tres entregas fue favorable. La etapa 2.7.3 y AV-01-15 quedan cerradas. El [registro de tareas](TASKS.md#experiencia-de-usuario--frontend-profesional) conserva las evidencias por intervención.

### Validación de cierre de fase inicial

Los recorridos con PlayerRef reales validaron una sola instancia de `ProvisionalShip` por participante, mapeo del jugador, autoridad de estado del Host y autoridad de entrada individual. Los puntos TeamA0–2 y TeamB0–2 de NavalArena son provisionales. Los barcos usan el mismo modelo. La pertenencia al equipo se verifica por su jugador y grupo de aparición. El modelado definitivo, nombres sobre el barco y gameplay tienen su alcance propio.

Las vistas preservan la composición aprobada. Production presenta LobbyScreen y no expone IMGUI por F8. Las evidencias anteriores y actuales distinguen datos de previsualización, entrada nativa, procesos Windows con Photon y Multiplayer Play Mode. La matriz e informe externos están en `AquaVex_Cierre_Fase_Inicial/`.
