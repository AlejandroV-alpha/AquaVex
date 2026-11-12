# AquaVex — Especificación de recursos UI/UX

Fecha: 12-11-2026. Estado: planificación; no autoriza generación ni implementación.
Fuentes: `AGENTS.md`, `docs/ART_DIRECTION.md`, `docs/TASKS.md` y `docs/GDD_AquaVex_v0.1.docx`, especialmente §§2–3 y 10–16. Jerarquía: GDD (mecánicas y requisitos), ART_DIRECTION.md (autoridad visual absoluta), AGENTS.md (convenciones y arquitectura), TASKS.md (seguimiento y alcance), y esta especificación (aplicación). No redefine decisiones aprobadas.

## 1. Auditoría técnica actual

Inspección estática de archivos y revisión visual del PNG. No se ejecutaron Unity, Play Mode ni pruebas de interacción en esta auditoría. La existencia de código no acredita su funcionamiento actual.

| Área | Evidencia local | Consecuencia |
| --- | --- | --- |
| Motor y paquetes | Unity 6000.5.6f1; URP 17.5.0; uGUI 2.5.0; Input System 1.20.0 en configuración del proyecto | Base elegida: uGUI + TextMeshPro, sin paquetes nuevos |
| TextMeshPro | `TMP_Text.cs`, `TextMeshProUGUI.cs`, `TMP_Settings.cs` y paquete de recursos esenciales presentes dentro de uGUI en PackageCache | API disponible; no se encontraron configuración TMP ni fuentes TMP propias en Assets. No afirmar que esté listo para producción |
| Entrada | `activeInputHandler: 1`; `Assets/InputSystem_Actions.inputactions` contiene UI/Navigate/Submit/Cancel/Point/Click | Preparar un EventSystem con InputSystemUIInputModule; bindings y foco pendientes de prueba real |
| Escenas | Build Settings: Bootstrap, Frontend, NavalArena y SampleScene, en ese orden; Bootstrap primera | Mantener escenas independientes; menú, formularios y lobby pertenecen a Frontend |
| UI serializada | Sin Canvas, EventSystem ni UIDocument identificados en escenas/prefabs propios revisados; `03_Sprites` sin archivos | No hay una interfaz profesional ya construida |
| Presentación actual | `PrivateSessionDebugPanel.OnGUI`, área fija 440 × 650, textos en inglés, búsquedas globales y llamadas RPC directas | Reemplazar presentación; no trasladar este acoplamiento a las nuevas vistas |
| Arranque | AppRoot crea servicio y panel temporal persistentes; abre Frontend | Conservar servicios, componer vistas con ciclo de vida de Frontend; separar depuración |
| Sesión | PrivateSessionController crea Runner raíz con NetworkSceneManagerDefault, SessionMatchManager y PrivateSessionShips | Reutilizar operaciones de conexión y cierre; no duplicar Runner |
| Estado/transiciones | NetworkSessionState persistente mediante Runner.MakeDontDestroyOnLoad; SessionMatchManager solicita cargas Fusion y confirmaciones | UI consume datos, no dirige cargas conectadas ni decide autoridad |
| Resolución | Valores predeterminados 1024 × 768; Web 960 × 600; `resizableWindow: 0`; sin CanvasScaler propio | Valores de configuración, no resolución real observada. Escalado y distintas proporciones pendientes |
| Arte UI | Emblema experimental en `03_Art/UI/Emblems`; gráficos de depuración Photon son de terceros | No reutilizar gráficos Photon como identidad de AquaVex |

Organización: conservar categorías existentes, incluidas `03_Art` y `03_Sprites`; no crear categorías equivalentes ni mover el emblema. Si se producen nuevas imágenes de identidad, reutilizar `03_Art/UI` con subcarpetas descriptivas. Prefabs futuros en `02_Prefabs/UI`; scripts en una subcarpeta funcional adecuada de `01_Scripts`, solo al implementar. No crear carpetas vacías ahora.

## 2. Decisiones de arquitectura UI

- uGUI + TextMeshPro exclusivamente; sin UI Toolkit, frameworks, contenedor DI ni bus general de eventos.
- FrontendRoot local con Canvas, CanvasScaler, vistas y composición explícita. Un EventSystem activo por instancia; desuscribir eventos al destruir vistas.
- Vistas: componentes de prefabs que muestran datos simples y emiten intención del usuario. No conocen Fusion, RPC, NetworkRunner ni objetos de red.
- FrontendPresenter: coordina acciones y actualiza vistas. FrontendNavigator: pantalla/modal local activo. Evitar un controlador distinto para cada botón.
- Adaptador de presentación junto al servicio: traduce estado/callbacks Fusion a datos simples y comandos de aplicación. Mantener autenticación y validación en autoridad.
- AppRoot/servicio y Runner sobreviven a la sesión; Canvas de Frontend no retiene referencias a objetos destruidos. Al regresar, reconstruir pantalla desde estado vigente.
- Overlay de transición: propietario propuesto explícito AppRoot, ya persistente. En la futura implementación compondrá un único hijo de presentación persistente con su Canvas y controlador local; no otro singleton. AppRoot conservará también el único EventSystem, compartido por las vistas activas; Frontend no creará uno adicional. El overlay consumirá datos del adaptador, no Fusion directamente, bloqueará interacción con vistas salientes y liberará sus suscripciones al cierre. No guardará referencias a vistas de Frontend descargadas; las vistas nuevas se conectarán al presenter al recrearse. Esta decisión es documental: AppRoot actualmente solo crea servicio y panel temporal; aún requiere implementación, sin duplicar Runner ni servicios.
- Cargas de mapa y retorno conectado continúan bajo control del Host mediante Fusion. Navegación local de pantalla no cambia escenas de red.

| Pantalla/estado | Información y acciones en español | Composición principal |
| --- | --- | --- |
| Menú | AquaVex, Crear sala privada, Unirse con código, Ajustes | Emblema, fondo compartido, botones |
| Crear sala | Acción de crear, progreso, código confirmado o error | Formulario y aviso reutilizables |
| Ingreso | Código, validación, Unirse, Volver | TMP_InputField, botón y texto de ayuda |
| Lobby | Código, participantes, Anfitrión, Equipo A/B, modalidad, mapa, Listo/No listo e Iniciar partida | Dos columnas de equipo, tarjetas, resumen de sala |
| Espera | Esperando jugadores; motivo concreto por el que no puede iniciarse | Estado textual e indicador discreto |
| Conexión | Conectando; evitar envíos duplicados | Overlay; no prometer cancelación sin soporte real |
| Carga | Cargando mapa; Esperando participantes | Indicador indeterminado, nunca porcentaje inventado |
| Error/cierre | No se pudo conectar / Sesión cerrada y causa comprensible; Reintentar o Volver al menú | Modal accesible; detalles técnicos fuera de la vista normal |
| Ajustes | Volumen local y controles que realmente existan | Slider y etiquetas; no ofrecer funciones inexistentes |
| Retorno | Estado actual de sala; disponibilidad reiniciada | Reconstrucción del lobby sin cerrar sesión |

La salida voluntaria de Client afecta solo a ese participante; salida de Host termina la sesión y devuelve clientes al menú. No presentar reconexión como recuperación garantizada de partida. Resultados actuales siguen siendo herramienta de prueba, sin ganador real (AV-06-08 pendiente).

## 3. Identidad visual y restricciones

Low Poly Sci-Fi Naval: estética de videojuego 3D, masas angulares amplias, superficies simplificadas, siluetas navales y tecnología discreta; mantener coherencia entre menú, lobby y futura interfaz de combate. Interfaz limpia y táctica, propia de videojuego; evitar tablas administrativas densas, militarismo realista, simulador hiperrealista, cyberpunk genérico y decoración excesiva.

| Semántica oficial | Color | Aplicación |
| --- | --- | --- |
| Base profunda | #101A2B | Fondos y contenedores |
| Interacción | #12BFCB | Foco, selección y acciones destacadas |
| Aliado | #3F82C5 | Identificación aliada contextual |
| Advertencia | #F0A245 | Esperas problemáticas y atención requerida |
| Enemigo/daño/peligro | #E65D60 | Peligro o adversario; nunca decoración arbitraria |

No introducir colores semánticos nuevos ni cambiar los roles oficiales. Se permiten transparencias y variaciones tonales justificadas de la paleta para legibilidad, coherentes con ART_DIRECTION.md; no constituyen otra paleta ni autorizan verde de éxito u otra semántica nueva. Utilizar combinaciones de la paleta, contornos, tamaños, etiquetas e iconos para jerarquía y estados. “Listo” se identifica con marca y texto, no solo color. Equipo A/B usa letra y forma diferenciada; no asignar permanentemente “aliado” a A ni “enemigo” a B, pues depende del jugador local. Validar contraste en la composición final, incluidas transparencias.

Todo texto funcional en español correcto y mediante TMP: Anfitrión, Unirse, Crear sala, Equipo A, Equipo B, Listo, No listo, Iniciar partida y Ajustes. AquaVex conserva su nombre. Nombres técnicos de archivos, clases y propiedades no son etiquetas del jugador; no incrustar textos funcionales en imágenes. Las reglas sobre cadenas técnicas de C# no justifican quitar acentos al contenido visible: resolver la representación de textos respetando AGENTS.md y el español correcto.

## 4. Inventario mínimo y decisión sobre el emblema

No se requiere una imagen por pantalla. Base indispensable: emblema conservado, componentes nativos y pictogramas geométricos. Solo una ilustración nueva aporta valor claro de identidad; producirla después de validar el layout. No generar avatars, tarjetas completas ni fondos diferentes para crear/unirse/lobby.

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
| UI-ART-002 `AquaVexFrontendBackground.png` | Menú; reutilizable recortado en formularios/lobby | Ilustración inequívocamente 3D LOW POLY: barcos futuristas estilizados y angulares, islas de geometría simplificada, océano estilizado de superficies/formas geométricas e iluminación de videojuego estilizado. Colores controlados según ART_DIRECTION. Barco y elementos principales hacia la derecha; espacio visual despejado a la izquierda para controles. Prohibidos fotorealismo, barcos militares realistas, texturas PBR realistas, reflejos metálicos fotográficos, océano hiperrealista y estética de simulador naval. Sin texto, HUD, botones ni emblema incrustados | 2560 × 1440, PNG RGB; alpha no | Sprite Single para Image uGUI, sRGB, clamp, mipmaps y Read/Write desactivados; máximo 4096 para preservar fuente; compresión evaluada visualmente en PC | P1; depende del layout y aprobación de composición. Sin variante móvil ni segundo fondo inicialmente |
| UI-ICON-001 `CreateRoom.png` | Menú/crear; identificar acción | Símbolo geométrico de sala con signo más | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; ImageGen no necesario |
| UI-ICON-002 `JoinCode.png` | Menú/ingreso | Acceso angular con marcas abstractas de código, sin letras rasterizadas | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; no generar variantes de color |
| UI-ICON-003 `Settings.png` | Menú/ajustes | Engranaje geométrico sencillo, contorno uniforme | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio |
| UI-ICON-004 `Host.png` | Tarjetas lobby | Baliza angular de mando, reconocible sin realismo militar | 128 × 128, PNG RGBA; sí | Perfil Icono, Single | P0, dibujado propio; siempre junto a “Anfitrión” |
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
| Tarjeta de jugador | Prefab con nombre/identificador, insignia de Anfitrión, marca del participante local, equipo y disponibilidad | Sin avatar ni tarjeta pintada completa |
| Equipos A/B | Formas distintas, letras TMP y selección contextual | No generar badges con letras integradas |
| Código de sala | Campo TMP, ayuda, validación y selección de texto | No imagen del código ni teclado personalizado |
| Modalidad/mapa | Selectores nativos y nombre de mapa; estado bloqueado durante carga | Sin ilustración por modalidad |
| Loader/espera | Forma radial o segmentos propios, animación mínima y texto | Sin GIF, video ni spritesheet de loader |
| Modales | Panel compartido, mensaje TMP y acciones explícitas | Sin ilustración de error por cada causa |
| Ajustes | Slider/Toggle y etiquetas; volumen local inicialmente | No controles de funciones inexistentes |
| Título AquaVex | TMP junto al emblema, jerarquía tipográfica | No generar otro logo con texto |

Tipografía: decisión pendiente, obligatoria antes de implementar la UI. Inspeccionar fuentes disponibles en el proyecto y recursos/configuración TMP existentes; comprobar procedencia y licencia, glifos españoles (incluidas tildes, ñ, ü y signos ¿¡), números y puntuación; seleccionar una familia coherente con Low Poly Sci-Fi Naval y legible en pantalla. Que una fuente acompañe a TMP no equivale a aprobación. No descargar ni importar fuentes externas sin autorización. Si ninguna cumple o está aprobada, resolver selección, licencia y autorización antes de crear el TMP Font Asset. ImageGen no sustituye una fuente funcional.

Equipos: selección MANUAL, sin asignación ni balanceo automáticos. La UI distinguirá Equipo A y Equipo B, sus participantes, Listo/No listo, Anfitrión y participante local mediante texto y señales visuales. La arquitectura aprobada permite elegir equipo propio; no extenderla a reasignar a otros. Los permisos para cambiar asignaciones de terceros o anular selecciones no están definidos y quedan pendientes. No inventar perfiles, cuentas ni nombres de usuario: resolver cómo mostrar cada participante; hasta aprobar identidad, proponer un identificador de sesión legible y una marca “Tú”, sin tratar PlayerRef como identidad persistente.

Ventana PC: `resizableWindow: 0` describe el estado actual. Decidir si la versión final permitirá redimensionado, en coordinación con AV-07-09 pendiente. No está aprobado cambiar ProjectSettings; probar diferentes resoluciones sigue siendo necesario aunque la ventana no sea redimensionable.

Referencias visuales: se revisó el inventario de imágenes y nombres de referencia/concepto en Assets y docs. No se identificó un conjunto atribuible a las referencias aportadas por el usuario; el emblema experimental no lo sustituye. Queda pendiente que se incorporen o se indiquen las referencias originales y su procedencia para revisión. No inventar rutas, crear sustitutos ni alterar imágenes existentes.

## 7. Orden recomendado de producción

1. Preparar técnicamente uGUI + TMP y resolver tipografía aprobada (AV-01-12); inspección y autorización antes de importar recursos.
2. Construir componentes base reutilizables, navegación local y contratos de presentación; datos de prueba sin Fusion en vistas (AV-01-12).
3. Crear el primer diseño del menú principal con emblema conservado, textos españoles y bloques nativos (AV-01-13).
4. **Punto de aprobación obligatorio:** presentar el menú y obtener revisión/aprobación visual explícita del usuario antes de extender el diseño al resto del Frontend; conservar como evidencia la captura y la versión revisadas junto con las observaciones y la decisión, sin crear documentación duplicada. No continuar automáticamente con todas las pantallas; corregir jerarquía, contraste y coherencia primero.
5. Aprobar específicamente la composición de UI-ART-002 y después producir el fondo mediante ImageGen, en una tarea autorizada. Producir solo pictogramas que aporten claridad.
6. Implementar formularios, ajustes y estados restantes del Frontend usando el lenguaje aprobado (AV-01-13/15).
7. Construir el lobby profesional con equipos manuales, tarjetas, modalidad, mapa y disponibilidad (AV-01-14).
8. Integrar con Photon Fusion exclusivamente mediante el adaptador de presentación, reutilizando servicios y validaciones existentes; sustituir datos de prueba sin cambiar autoridad ni ciclo de sesión.
9. Separar definitivamente IMGUI y las herramientas de prueba de la experiencia normal, conservando capacidad de diagnóstico (AV-01-16).
10. Validar funcionalidad, aspecto y resoluciones con Host/Client y partidas consecutivas (AV-01-17). Ninguna tarea se completa mediante esta especificación.

## 8. Criterios de aceptación visual y técnica

- Identidad Low Poly Sci-Fi Naval coherente; no fotorealismo, cyberpunk genérico, texturas metálicas realistas ni plantilla administrativa. Arte original o IA, sin assets prefabricados externos.
- Paleta y roles oficiales, con transparencias/variaciones tonales justificadas. Objetivos de diseño: 4.5:1 para texto funcional y 3:1 para controles/señales esenciales frente a colores adyacentes. Son criterios de aceptación propuestos, no certificación de accesibilidad; medir la composición final y no asumir que cualquier combinación de la paleta cumple.
- Usar texto, icono o forma además del color para equipo, foco, Listo/No listo, error y selección. Estado deshabilitado legible; indicar por qué no se puede iniciar.
- CanvasScaler propuesto: Scale With Screen Size, referencia 1920 × 1080 y ajuste inicial 0.5, sujeto a pruebas; anchors y layouts, no coordenadas fijas para todas las resoluciones. Estos valores no se han aplicado.
- Diseñar menú con columna de acciones y zona de identidad; lobby con equipos y resumen de sala. Orden de lectura estable, acción principal inequívoca, confirmaciones y errores junto a su contexto.
- Texto funcional propuesto de al menos 20 píxeles a escala de referencia; títulos y controles diferenciados. No reducir automáticamente hasta volver ilegible para acomodar textos.
- Sin recortes en 1024 × 768, 1280 × 720, 1920 × 1080 y 2560 × 1440; comprobar 21:9 mediante layout/recorte, sin estirar ilustraciones ni emblema.
- Foco visible y orden de Tab coherente; Enter confirma solo la acción prevista, Escape cierra el modal apropiado. No interrumpir escritura del código con navegación de otro control.
- Bloquear solicitudes duplicadas mientras se conecta; comunicar espera y errores recuperables. No inventar porcentajes, cancelación ni reconexión garantizada.
- Nada de RPC/Fusion en vistas; sin nueva escena por pantalla, Runner adicional ni cambios de SDK para presentar UI.
- Compartir materiales/sprites; desactivar Raycast Target en decoración; evitar actualizaciones de tarjetas sin cambios de datos, layouts reconstruidos continuamente y transparencias superpuestas innecesarias. Medir antes de añadir atlas o dividir Canvas.
- Emblema conservado con mismo archivo y GUID; no se aprueba definitivamente por estar importado. Pruebas a 64, 128 y 256 píxeles y sobre fondos claros/oscuros de la paleta, sin corregir el original en esta entrega.

Contraste calculado para colores sRGB sólidos y opacos, mediante luminancia relativa y (Lmáx + 0.05)/(Lmín + 0.05): cian/base 7.75:1; azul aliado/base 4.33:1; cian/azul aliado 1.79:1. El azul aliado sobre base no alcanza 4.5:1 para texto funcional; cian sobre azul aliado tampoco alcanza 3:1. Registrar para cada variación tonal su color base, uso y motivo de legibilidad, sin crear otro rol semántico. Transparencias, fondos ilustrados, estados y variaciones tonales requieren medición propia; corregir superficie, tono o jerarquía sin alterar semántica. Estos cálculos no validan una pantalla todavía inexistente.

## 9. Plan de validación y límites

1. Inventario: verificar dimensiones, alpha, Sprite Single, bordes, licencias/procedencia y glifos TMP de cada recurso producido. Confirmar que no hay texto funcional incrustado.
2. Revisión visual: capturas de menú, ingreso, lobby, espera, carga, error, cierre y ajustes; contrastes y consistencia con ART_DIRECTION. Aprobar el emblema por separado.
3. Entrada: mouse/teclado, foco, Tab/Enter/Escape, pegado de código, código inválido, doble clic y error de conexión. No declarar compatible gamepad sin probarlo y aprobar su alcance.
4. MPPM real: crear/unir, equipos A/B manuales, Ready y bloqueo/habilitación de inicio; ambos cargan NavalArena, retornan a misma sala, Ready reiniciado y segunda partida con mismo Runner.
5. Salidas: Client voluntario conserva sala del Host; Host voluntario cierra Client y vuelve al menú con mensaje español. Pérdida abrupta, timeout de carga y 2vs2/3vs3 requieren pruebas específicas adicionales, no inferirlas del caso 1vs1.
6. Resoluciones: matriz indicada, textos españoles largos, seis tarjetas y escalado; seis tarjetas simuladas prueban layout, no seis peers reales.
7. Rendimiento: observar CPU UI, reconstrucciones, memoria de texturas y legibilidad durante carga; registrar mediciones de la ejecución real, sin presupuestos inventados.

Limitaciones de esta entrega: no hay prueba viva de Canvas, foco, importación nueva, contraste medido sobre pantallas renderizadas ni rendimiento; no se generaron recursos. Las referencias visuales originales no se identificaron en el inventario local; su incorporación o localización sigue pendiente. Se usaron la documentación oficial del proyecto y el PNG existente. Los residuos de transparencia del emblema se anotan como observación visual, sin edición. Las versiones/dependencias y parámetros son evidencia de archivos, no comprobación de un build desplegado.
