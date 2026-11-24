# AquaVex — Especificación de recursos UI/UX

Estado al commit 17 (`ad74601`). Diseño previo a partida aprobado. La implementación visual del menú está aprobada. Ajustes y unión pública tienen pruebas registradas, con aprobación visual de sus implementaciones pendiente. Lobby definitivo, selector de modalidad y confirmación de salida por rol pendientes.
Fuentes: `AGENTS.md`, `docs/ART_DIRECTION.md`, `docs/TASKS.md` y [GDD v0.2](GDD_AquaVex_v0.2.md), especialmente §§2–3 y 10–16. Jerarquía: GDD (mecánicas y requisitos), ART_DIRECTION.md (autoridad visual absoluta), AGENTS.md (convenciones y arquitectura), TASKS.md (seguimiento y alcance), y esta especificación (aplicación). No redefine decisiones aprobadas.

## 1. Auditoría técnica actual

Base técnica contrastada con el repositorio. La evidencia de ejecuciones anteriores está en [TASKS.md](TASKS.md).

| Área | Evidencia local | Consecuencia |
| --- | --- | --- |
| Motor y paquetes | Unity 6000.5.6f1; URP 17.5.0; uGUI 2.5.0; Input System 1.20.0 en configuración del proyecto | Base elegida: uGUI + TextMeshPro, sin paquetes nuevos |
| TextMeshPro | Recursos esenciales y dos Barlow TMP SDF en `Assets/03_Art/Fonts/Frontend/` | Reutilizar las fuentes existentes y verificar glifos al integrar el lobby |
| Entrada | `activeInputHandler: 1`; EventSystem en Frontend y acciones UI en `Assets/InputSystem_Actions.inputactions` | Reutilizar el módulo y los recorridos de foco existentes; probar los controles nuevos |
| Escenas | Build Settings: Bootstrap, Frontend, NavalArena y SampleScene, en ese orden; Bootstrap primera | Mantener escenas independientes; menú, formularios y lobby pertenecen a Frontend |
| UI serializada | MainCanvas, CanvasScaler, FrontendRoot, EventSystem y prefabs para menú, unión y Ajustes | Reutilizar FrontendNavigator y los componentes de presentación; el lobby sigue en IMGUI |
| Presentación actual | `PrivateSessionDebugPanel.OnGUI`, área fija 440 × 650, textos en inglés, búsquedas globales y llamadas RPC directas | Reemplazar presentación; no trasladar este acoplamiento a las nuevas vistas |
| Arranque | AppRoot crea servicio y panel temporal persistentes; abre Frontend | Conservar servicios, componer vistas con ciclo de vida de Frontend; separar depuración |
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
- AppRoot/servicio y Runner sobreviven a la sesión; Canvas de Frontend no retiene referencias a objetos destruidos. Al regresar, reconstruir pantalla desde estado vigente.
- Overlay de transición: propietario propuesto explícito AppRoot, ya persistente. En la futura implementación compondrá un único hijo de presentación persistente con su Canvas y controlador local; no otro singleton. AppRoot conservará también el único EventSystem, compartido por las vistas activas; Frontend no creará uno adicional. El overlay consumirá datos del adaptador, no Fusion directamente, bloqueará interacción con vistas salientes y liberará sus suscripciones al cierre. No guardará referencias a vistas de Frontend descargadas; las vistas nuevas se conectarán al presenter al recrearse. Esta decisión es documental: AppRoot actualmente solo crea servicio y panel temporal; aún requiere implementación, sin duplicar Runner ni servicios.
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
