# AquaVex — seguimiento de desarrollo

Fuente principal: [GDD v0.2](GDD_AquaVex_v0.2.md). Las fases siguen el orden del §14. Cada ID es estable; una casilla `[x]` exige implementación y verificación observable. `[DECISIÓN]` y `[BLOQUEADA]` permanecen pendientes hasta resolver su condición. Las cifras del GDD son hipótesis, no balance aprobado. Photon Voice 2 figura en el GDD v0.2; su implementación y validación siguen pendientes. Mantener alcance individual y arquitectura SOLID según §13 y `AGENTS.md`.

Estado inicial (05-11-2026): Unity 6000.5.6f1 y archivos del SDK Fusion presentes; `Assets/00_Scenes/SampleScene.unity` es la única escena propia observada y `Assets/01_Scripts` no contiene scripts. La presencia del SDK no demuestra una funcionalidad jugable. No se ejecutó Unity.

## Fase 1 — Sala privada básica y dos barcos conectados (§§2–3, 13–14)

- [x] AV-01-01 Verificar versión instalada y APIs de Photon Fusion antes de implementar la conexión: Fusion 2.1.4 Stable, build 2500; Host/Client, sesiones y callbacks confirmados en el SDK local (§§0, 13).
- [x] AV-01-02 [DECISIÓN] Confirmar Host/Client como modo de simulación tras probar conexión y estabilidad (§§13, 16). Evidencia: Host/Client adoptado; dos rondas en la misma sala y cierre de Client al salir Host verificados en MPPM.
- [x] AV-01-03 Configurar un `NetworkRunner` para crear una sesión privada con autoridad del anfitrión: Host real, capacidad 6 e `IsVisible=false` verificados con MPPM el 11-11-2026 (§§3, 13).
- [x] AV-01-04 Generar un código corto de sala y validar su ingreso a la sesión correspondiente: código generado `FC966CCF`, unión y reconexión Client satisfactorias el 11-11-2026 (§§3, 13).
- [x] AV-01-05 Permitir que un segundo jugador se una y mostrar ambos participantes en la sala: conteo del panel temporal y `ActivePlayers` verificados en ambas instancias; 2/6, salida a 1/6 y reconexión a 2/6 el 11-11-2026 (§§3, 11).
- [x] AV-01-06 Crear el flujo mínimo menú inicial → lobby → partida para dos jugadores (§§2–3, 11). Evidencia: Bootstrap, Frontend y NavalArena con lobby temporal sincronizado verificados en MPPM.
- [x] AV-01-07 Instanciar exactamente un barco de red por jugador y asignar su autoridad de entrada (§§1, 13). Evidencia: Dos barcos con Input Authority individual, creados solo al completar la carga del mapa.
- [x] AV-01-08 Sincronizar alta y salida de jugadores sin barcos duplicados (§§3, 13). Evidencia: Dos rondas sin duplicados, limpieza al retornar y bloqueo de entradas durante partida verificados.
- [x] AV-01-09 Aplicar una estructura pequeña que separe sesión, reglas, red y presentación, sin capas prematuras. Evidencia: AppRoot, PrivateSessionController, NetworkSessionState y SessionMatchManager separan composición, gestión de sesión, estado replicado y ciclo de partida; transiciones verificadas con MPPM (§13).
- [x] AV-01-10 [DECISIÓN] Si el Host abandona la sala, la sesión termina para todos y los clientes regresan al Frontend. Si un Client abandona voluntariamente, solo sale ese participante; el Host y la sala continúan. Política aprobada sin migración de Host. Evidencia: salidas voluntarias probadas con MPPM. La pérdida abrupta del Host se verificó en procesos Windows x64 en la etapa funcional de AV-01-14. Los modales por rol y la verificación integral permanecen en AV-01-14 y AV-01-17 (§§3, 16).
- [x] AV-01-11 Verificar una sala privada con dos clientes, código válido y un barco visible por jugador (§14, entrega 01). Evidencia: Host y Client en NavalArena con un barco por participante verificados; salas AVARCH03 y AVFINAL4.

### Experiencia de usuario — Frontend profesional

Diseño del Frontend aprobado en [DECISIONES.md](DECISIONES.md) y respaldado por [diez mockups](GDD_AquaVex_v0.2.md#112-pantallas-modales-y-estados). Punto de control `49651c2`. La identidad replicada se incorporó en `ad74601`. La evidencia del menú, las salas públicas, Ajustes y los nombres replicados se conserva en AV-01-13. El lobby definitivo y la validación integral siguen pendientes.

Aplicar exclusivamente `docs/ART_DIRECTION.md`: Low Poly Sci-Fi Naval, paleta y colores semánticos existentes, coherencia entre menú, lobby y futura UI de combate; combinar color con iconografía, formas y señales visuales. Usar solo recursos propios o generados con IA; no redefinir la dirección artística (§§11–12).

Conservar Bootstrap, Frontend y NavalArena independientes. Menú y lobby son pantallas de Frontend, sin escenas adicionales. La UI no contiene lógica de Photon Fusion; conservar sesión y NetworkRunner durante las transiciones. Respetar SOLID y `AGENTS.md`, sin abstracciones ni sistemas innecesarios (§13).

- [ ] AV-01-12 Implementar una base de interfaz modular y componentes reutilizables, separando presentación, navegación y lógica de networking (§§11, 13).
- [ ] AV-01-13 Implementar el menú principal con crear sala privada, ingresar mediante código y acceder a ajustes (§11). Avance verificado: menú visual uGUI/TMP desde Bootstrap en Play Mode, 1920 × 1080, 1366 × 768 y 16:10. Pulido visual y logotipo oficial cotejados con el mockup mediante captura Full HD a 1x. Se verificaron referencias de sprites, TMP y botones, y el acceso al panel de pruebas con retorno al menú. Se verificó el refinamiento por capas de los botones en 1920 × 1080 y 1366 × 768. La presentación está [aprobada](DECISIONES.md#aprobación-visual-del-menú-principal). En el cierre se repitió el arranque desde Bootstrap y el recorrido menú → panel de pruebas → menú con consola sin errores ni advertencias. Modal «Unirse con código» verificado desde Bootstrap a 1920 × 1080 y 1366 × 768: apertura, escritura, Tab, cierre por Cancelar/Escape y retorno al menú. Se revisó el refinamiento visual con el mockup en ambas resoluciones. Se verificaron los márgenes de la cabecera, el espaciado y el campo con y sin foco en Play Mode a 1920 × 1080 y 1366 × 768. Se cotejaron la X y el logotipo ajustados con el mockup. Se comprobó el cierre con X, Cancelar y Escape, el retorno del foco y la escritura de la muestra ilustrativa 7F3K9D. En ambas resoluciones se verificó la franja de error mediante una vista previa local sin desplazar los botones. La franja queda oculta al iniciar y la aprobación visual del modal sigue pendiente. La unión reutiliza la validación del servicio. En Play Mode desde Bootstrap se verificaron los mensajes para código vacío, corto, largo y con caracteres no permitidos. Photon devolvió GameNotFound para un código válido sin sala y la franja se mostró sin desplazar los botones. Unión real verificada con Host en el Editor y Client en una compilación Windows temporal, con el código en minúsculas y espacios externos y dos jugadores visibles en ambos paneles. Auditoría de formato: se conserva el rango de 4 a 12 letras o dígitos porque el panel de pruebas permite crear salas con un código manual. El código generado por defecto tiene 8 caracteres hexadecimales. Se creó NAVAL7 desde el Editor y se verificó la unión desde el modal del ejecutable Windows con minúsculas y espacios externos, con dos jugadores en ambos paneles. Player 2 de MPPM volvió a fallar al cargar NetworkProjectConfigAsset, por lo que esa variante sigue pendiente. Contrato público verificado en Play Mode y en la compilación Windows: el botón de creación generó 034FE33F y el Client del Editor ingresó con minúsculas y espacios externos. El modal rechazó vacío, NAVAL7 y 1234567G antes de conectar. Photon devolvió GameNotFound para 1234ABCD y se mostró la franja correspondiente. El panel de depuración creó NAVAL7. Se comprobó interacción con ratón, Enter y Escape. Verificación final de salas: con un Host Windows activo, se forzó el mismo código desde el Editor. Photon devolvió GameIdAlreadyExists y el Editor confirmó solo una sala nueva con el segundo código. Cuatro propuestas del código ocupado produjeron una sola solicitud a Photon y un aviso de agotamiento. Una SocketException de red inalcanzable inyectada antes de StartGame, después de crear el Runner, mostró el error de conexión en español. Enter y doble clic durante la espera no duplicaron el intento; el servicio quedó sin Runner ni operación en curso. Escape volvió al menú y el reintento con el código normalizado conectó con el Host original y mostró dos jugadores. Se corrigió y volvió a probar la persistencia del aviso de creación al abrir el modal. Se retiró la instrumentación y la recompilación final quedó sin errores ni advertencias. En Play Mode se verificó por Unity CLI el límite público de ocho caracteres, minúsculas visibles, borrado, pegado con espacios exteriores y rechazo completo del pegado demasiado largo. Se comprobó que TMP procesa Enter como fin de edición y que su evento de envío llega al servicio. Sigue pendiente la aprobación visual del modal.
  - Ajustes locales implementados y verificados desde Bootstrap en Play Mode. Capturas cotejadas con el mockup a 1920 × 1080 y 1366 × 768. El nombre admite 2 y 15 caracteres y conserva el último valor guardado ante entradas de 1 y 16. Tras reiniciar Play Mode se recuperaron el nombre y el volumen guardados. Con una fuente de prueba se midieron silencio al 0 % y salida al 50 % y al 100 %. Se verificaron las asignaciones de interfaz, el clic, Tab, Enter, Escape y la restauración del foco. Compilación Windows x64 sin errores ni advertencias. El ejecutable Windows recuperó el nombre y el volumen tras cerrarlo y abrirlo de nuevo. En el refinamiento se cotejaron el campo centrado, los iconos y el espaciado en Play Mode desde Bootstrap a 1920 × 1080 y 1366 × 768. Se comprobó el estado vacío, con nombre y con error; la escritura se detiene en 15 caracteres, el pegado que excede el límite conserva el texto previo y una selección se puede reemplazar mediante un pegado válido. También se repitió la navegación con ratón, Tab, Enter y Escape y la restauración del foco. La revisión de márgenes confirmó en Play Mode desde Bootstrap, a 1920 × 1080 y 1366 × 768, que ayuda y error comparten una línea bajo el campo sin desplazar Guardar. Se comprobaron borde de error, corrección del nombre, límite de 15, rechazo completo del pegado excesivo, volumen al 0 %, 50 % y 100 %, y navegación con restauración del foco. En el ajuste fino desde Bootstrap se revisaron las capturas normales y de error a 1920 × 1080 y 1366 × 768, el centrado de 0 %, 5 %, 50 %, 80 % y 100 %, la separación del tirador en los extremos y la regresión de guardado, mínimo de 2, límite de 15 y rechazo del pegado excesivo. En la regresión de teclado, Game View reprodujo la pérdida de Tab al editar y se añadió su ruta de eventos al presentador de Ajustes. Con entrada de escritorio se observó avance de Tab a 1366 × 768 y apertura de Controles por ratón, regreso con Enter y Escape, y apertura y cierre del modal de unión a 1920 × 1080. La prueba del controlador pasó el orden de Tab/Shift+Tab y ambos retornos de foco a 1920 × 1080. También pasaron guardado, rechazo de entradas inválidas y volumen. La secuencia automatizada por inyección de teclas no completó Shift+Tab. La compilación Windows reprodujo que Tab dejaba el cursor activo y que Enter y Escape podían perderse. Con la ruta de teclas corregida, se verificaron directamente desde Bootstrap la entrada por ratón, el foco inicial, la edición del nombre, el avance y retroceso de un control por Tab y Shift+Tab, Guardar y Consultar controles con Enter, Escape de Controles a Ajustes y luego al menú, y el retorno del foco a Consultar al reabrir con Enter. Se confirmó la reapertura de Ajustes con ratón y la recuperación del nombre guardado. Enter desde el menú tras volver no reabrió Ajustes, por lo que esa activación y el foco exacto del botón en el menú siguen sin confirmación directa en Windows. La corrección final confirmó en Windows que Ajustes seguía seleccionado y activo al volver, pero Enter se filtraba por el botón inicial Unirse con código. Se verificaron la primera apertura con Flecha abajo y Enter desde Bootstrap y tres reaperturas con Enter tras volver dos veces con Escape y una con Volver al menú. Se comprobaron también Tab, Shift+Tab, ratón, guardado del nombre, consulta de controles y apertura y cierre del modal de unión. En Play Mode a 1920 × 1080 y 1366 × 768, tres ciclos por resolución confirmaron selección activa y una sola activación por Enter. La compilación Windows x64, la consola y Player.log se revisaron sin errores. En Play Mode desde Bootstrap se verificó que, sin preferencia previa, se genera y persiste un nombre antes de abrir Ajustes. Se comprobó recuperación de valores inválidos, preservación de valores válidos, reinicios con nombre automático y personalizado, descarte del borrador al cerrar, validación de 0/1/2/15 caracteres, bloqueo del 16 y rechazo íntegro del pegado excesivo. El contador coincidió con el texto y se cotejó junto al mensaje largo en capturas a 1920 × 1080 y 1366 × 768. Pasaron las comprobaciones automatizadas de navegación y volumen. Se restauraron las preferencias originales del Editor. En Windows x64, tres ejecuciones desde Bootstrap confirmaron el nombre automático persistido antes de abrir Ajustes, su recuperación tras reiniciar, el guardado y recuperación del personalizado y el descarte del borrador al cerrar. Se comprobaron 0/1/2/15 caracteres, bloqueo del 16, pegado excesivo sin alterar el texto y corrección del error. Se revisaron ayuda, contador y mensajes a 1920 × 1080 y 1366 × 768 sin recortes ni solapamientos. Se verificaron Tab, Shift+Tab, Enter, Escape, ratón, consulta de controles y persistencia del volumen. La aprobación visual de la implementación de Ajustes queda pendiente. La identidad del lobby se verificó en procesos Windows x64 separados mediante Photon Fusion. Con un Host de nombre automático, un Client con nombre personalizado y un tercer participante tardío con el mismo nombre personalizado se comprobaron las réplicas por PlayerRef, los duplicados, el rechazo de solicitudes de nombre inválidas y la retirada de la entrada al salir. Al reconectar desde otro proceso se recuperó el nombre de PlayerPrefs y se registró con un nuevo PlayerRef. Quedan pendientes el lobby visual definitivo y la etiqueta del barco.
- [ ] AV-01-14 Implementar el lobby profesional con código de sala, participantes, equipos manuales, modalidad, mapa, disponibilidad y controles del anfitrión (§§3, 11).
  - Etapa funcional. El Host admite 2/4/6 con un máximo técnico de 6, reserva cada incorporación hasta su registro o vencimiento y valida la modalidad, el equipo, la disponibilidad y el inicio. Las solicitudes de equipo y Listo actúan sobre el remitente de Fusion. Los motivos de bloqueo quedan accesibles al panel IMGUI y al futuro lobby. NavalArena sigue como único mapa disponible.
  - Unity EditMode: 32 casos aprobados, incluidos cupos, reservas simultáneas, transferencia de reserva a miembro, caducidad, modalidad, equipo y condiciones de inicio. En Windows x64 se verificaron cupos efectivos 2/4/6, exceso rechazado, competencia por la última plaza, incorporaciones tardías y cinco clientes simultáneos después de corregir un doble conteo. Se comprobaron nombres válidos y duplicados, controles de Host/Client, cambios válidos y rechazados, disponibilidad, transición 1v1 a NavalArena y regreso a la sala. Se comprobó salida voluntaria del Client y reutilización de la plaza. Al interrumpir un Client de una sala 3v3 llena, el Host retiró su entrada a los ~10 s. Photon Cloud tardó más en liberar su plaza y permitió reutilizarla después de devolver temporalmente `GameIsFull`.
  - Cierre en Windows x64: Host voluntario devolvió a cinco clientes al Frontend. Tras corregir un Runner que seguía activo al perder el Host, se repitió la caída abrupta. El Client regresó al menú con aviso, sin Runner activo, y pudo crear otra sala pública para un nuevo Client. El cierre ocurrió al detectar el timeout de transporte (~10 s).
  - Play Mode desde Bootstrap, vía Unity CLI: se invocaron los botones uGUI para abrir/cerrar el modal de unión y abrir Ajustes, se leyó un nombre válido y se regresó al menú. La prueba fue automatizada. La compilación final Windows x64 y la consola de Unity registraron 0 errores y 0 advertencias tras retirar la instrumentación temporal. Quedan pendientes la vista definitiva, el selector y los modales de salida, la ejecución integral con MPPM, validación de teclado/ratón con la UI definitiva y las partidas completas de AV-06-14.
- [ ] AV-01-15 Implementar estados visuales de conexión, espera, carga, errores y transiciones entre lobby y partida con feedback claro (§§2, 11). Usar estados reales de sesión y carga, sin calificar la calidad de conexión sin mediciones.
- [ ] AV-01-16 Sustituir el panel temporal IMGUI por la interfaz definitiva; mantener las herramientas de depuración separadas de la experiencia normal del jugador (§§11–13).
- [ ] AV-01-17 Validar el flujo completo Host/Client con MPPM: interacción, sincronización, estados visuales y distintas resoluciones de pantalla (§§11, 14). Cubrir los cuatro estados del lobby, cupos y cambios incompatibles, las dos salidas con cancelación y restauración de foco, pérdida del Host sin migración, y retorno con el mismo Runner. La evidencia de salida voluntaria y del prototipo 1v1 no cubre el flujo definitivo.

## Fase 2 — Combate naval y resultado 1 vs. 1 (§§3–6, 11, 13–14)

- [ ] AV-02-01 Crear el único modelo funcional de barco compartido por ambos jugadores, con estadísticas iniciales equivalentes (§§1, 3–4).
- [ ] AV-02-02 Implementar aceleración, frenado, inercia y giro configurables bajo simulación de red (§§4, 13).
- [ ] AV-02-03 Añadir cámara de tercera persona orientada con mouse y mira coherente con la torreta (§§4, 11).
- [ ] AV-02-04 Limitar la rotación del cañón y dirigir el apuntado manual hacia la mira (§§4–5).
- [ ] AV-02-05 Implementar el cañón básico con munición ilimitada y recarga independiente por ticks (§§3, 5, 13).
- [ ] AV-02-06 Aplicar impactos y daño al barco solo desde la autoridad de simulación (§§3–5, 13).
- [ ] AV-02-07 Sincronizar vida, destrucción del barco y bloqueo de control tras eliminación (§§3–4, 13).
- [ ] AV-02-08 Declarar victoria 1 vs. 1 cuando se destruye el único barco rival (§§3, 13).
- [ ] AV-02-09 Mostrar HUD mínimo de vida, arma, recarga y resultado de partida (§11).
- [ ] AV-02-10 Impedir daño aliado en armas y colisiones, conservando daño ambiental previsto (§§3–4).
- [ ] AV-02-11 [DECISIÓN] Definir el resultado de destrucción simultánea (§§3, 16).
- [ ] AV-02-12 Verificar con dos clientes movimiento, cámara, disparos, vida replicada, eliminación y ganador (§14, entrega 02).

## Fase 3 — Dron, recolección y entrega (§§2, 4, 7–8, 11, 13–14)

- [ ] AV-03-01 Implementar despliegue de un dron sin armas por jugador y transferencia de cámara/entrada (§§1, 7).
- [ ] AV-03-02 Implementar vuelo 3D, ascenso, descenso, giro y límite de altura configurables (§7).
- [ ] AV-03-03 Mantener el barco estacionario o en avance recto según opción del jugador, sin giro ni disparo automático (§§4, 7).
- [ ] AV-03-04 Restringir el alejamiento del dron al radio relativo a la posición actual del barco (§7).
- [ ] AV-03-05 Representar puntos fijos de metal, combustible y electrónica en islas accesibles (§§8, 10).
- [ ] AV-03-06 Recolectar por interacción dentro del radio mientras el dron permanece prácticamente quieto; interrumpir al alejarse (§7).
- [ ] AV-03-07 Limitar la carga mixta del dron a cinco unidades y mostrarla en HUD (§§7, 11).
- [ ] AV-03-08 Aceptar una sola recolección por punto desde la autoridad y programar su regeneración (§§8, 13).
- [ ] AV-03-09 Entregar automáticamente la carga al entrar al radio del barco y transferirla al inventario individual (§§7–8).
- [ ] AV-03-10 Guardar el dron y devolver cámara/controles al barco tras la entrega normal (§7).
- [ ] AV-03-11 Implementar retorno de emergencia: recuperar barco, sacrificar dron y perder toda la carga (§7).
- [ ] AV-03-12 Permitir destruir un dron enemigo con cañón; perder carga y aplicar enfriamiento de redespliegue (§§5, 7).
- [ ] AV-03-13 [DECISIÓN] Fijar la regla de enfriamiento tras entrega normal frente a pérdida/retorno de emergencia (§§7, 16).
- [ ] AV-03-14 Verificar con dos clientes alcance, recolección exclusiva, carga, entrega, pérdida y cambio de control (§14, entrega 03).

## Fase 4 — Tablet, inventario y primer consumible (§§8–9, 11, 13–14)

- [ ] AV-04-01 Mantener materiales entregados en inventario individual del barco, sin intercambio ni límite total (§8).
- [ ] AV-04-02 Mostrar materiales, recetas, costos y progreso de cola en la tablet (§§9, 11).
- [ ] AV-04-03 [DECISIÓN] Definir si la navegación continúa mientras la tablet está abierta (§16).
- [ ] AV-04-04 Configurar recetas y valores de balance fuera de la lógica, comenzando con un consumible sencillo (§§9, 13).
- [ ] AV-04-05 Validar recursos y tope del consumible antes de aceptar una solicitud de fabricación (§9).
- [ ] AV-04-06 Descontar materiales una sola vez al encolar bajo autoridad de simulación (§§9, 13).
- [ ] AV-04-07 Fabricar una unidad por vez, continuar con la tablet cerrada e iniciar automáticamente el siguiente elemento (§9).
- [ ] AV-04-08 Entregar el producto al inventario al concluir y avisar al jugador (§§9, 11).
- [ ] AV-04-09 [DECISIÓN] Definir tiempos por receta, tamaño de cola y cancelación/reembolso (§§9, 16).
- [ ] AV-04-10 Verificar en dos clientes costos, cola secuencial, uso del consumible y ausencia de consumo/producción duplicados (§14, entrega 04).

## Fase 5 — Arsenal, defensas, colisiones y recurso avanzado (§§4–10, 12–15)

- [ ] AV-05-01 Implementar selección de arma activa y recarga independiente; disparar solo la seleccionada (§5).
- [ ] AV-05-02 Implementar proyectil perforante de apuntado manual y su capacidad máxima de 10, contando cola (§§5, 9).
- [ ] AV-05-03 Implementar torpedo direccional esquivable y su capacidad máxima de 4, contando cola (§§5, 9).
- [ ] AV-05-04 Implementar mina de proximidad contra barcos enemigos y su capacidad máxima de 3, contando cola (§§5, 9).
- [ ] AV-05-05 Implementar fijación visual de misil, reiniciarla al perder objetivo y mostrar su estado (§§5, 11).
- [ ] AV-05-06 Implementar misil guiado tras fijación y su capacidad máxima de 2, contando cola (§§5, 9).
- [ ] AV-05-07 Implementar salva dirigida a una zona, daño según impactos y capacidad máxima de 2, contando cola (§§5, 9).
- [ ] AV-05-08 Implementar cortina de humo consumible con activación independiente del arma (§6).
- [ ] AV-05-09 Implementar señuelo consumible que pueda desviar misiles sin garantizar inmunidad (§§5–6).
- [ ] AV-05-10 Implementar kit de reparación sin superar vida máxima ni dos usos por partida (§§4, 6, 9).
- [ ] AV-05-11 Incorporar las ocho recetas de referencia del GDD como datos ajustables, sin tratarlas como balance final (§9).
- [ ] AV-05-12 Generar recurso militar avanzado solo en la isla central, una unidad por aparición, con aviso global (§§2, 8, 11).
- [ ] AV-05-13 Exigir componente avanzado para fabricar misil pesado y salva de cohetes (§§8–9).
- [ ] AV-05-14 Aplicar daño por embestida a enemigos y por impacto fuerte con islas/rocas; ignorar colisiones aliadas para daño (§§3–4).
- [ ] AV-05-15 Destruir drones enemigos en choque suficientemente fuerte, sin destruir aliados ni por contacto leve (§7).
- [ ] AV-05-16 [DECISIÓN] Definir umbrales y fórmula de choque de barcos/drones y superficies (§§4, 7, 16).
- [ ] AV-05-17 [DECISIÓN] Precisar humo frente a fijación, alcance/efectividad del señuelo y restricciones de activación (§§6, 16).
- [ ] AV-05-18 Verificar bajo autoridad munición, recargas, defensas, colisiones, recurso raro y ausencia de duplicaciones (§§13–15).

## Fase 6 — Equipos, espectador, radar y retorno al lobby (§§2–3, 10–11, 13–15)

- [ ] AV-06-01 Permitir al anfitrión escoger modalidad 1 vs. 1, 2 vs. 2 o 3 vs. 3 y sortear el mapa al iniciar (§§3, 11).
- [x] AV-06-02 Mostrar código, participantes, equipos, mapa y estado de listo en el lobby (§§3, 11). Evidencia: Lobby temporal sincronizado con codigo, participantes, Host, equipos manuales, modo, mapa y disponibilidad verificado.
- [x] AV-06-03 Validar inicio de 1 vs. 1: un jugador en Team A y otro en Team B, ambos Ready. Start permanece deshabilitado hasta cumplir ambas condiciones y se habilita al cumplirlas; verificado mediante MPPM. La validación final de 2 vs. 2 y 3 vs. 3 queda en AV-06-14 (§3).
- [ ] AV-06-04 Asignar puntos de inicio equilibrados con aliados próximos y rivales en extremos opuestos (§10).
- [ ] AV-06-05 Extender victoria por eliminación de todos los barcos rivales para 2 vs. 2 y 3 vs. 3 (§3).
- [ ] AV-06-06 Permitir al eliminado observar barcos aliados vivos y cambiar objetivo (§§3, 11).
- [ ] AV-06-07 Mostrar revelación breve y periódica de barcos enemigos en radar/HUD (§§3, 10–11).
- [ ] AV-06-08 Mostrar resultados básicos y regresar automáticamente al lobby de la misma sala. Retorno implementado y verificado; pantalla temporal sin ganador, resultados reales pendientes (§§2–3, 11).
- [ ] AV-06-09 Reiniciar vida, materiales, municiones, mejoras temporales y estados por partida (§§1, 8, 15).
- [x] AV-06-10 Permitir al anfitrión configurar y comenzar otra partida en la misma sala (§3). Evidencia: Segunda partida en la misma sala con el mismo Runner en ambos peers verificada.
- [ ] AV-06-11 [DECISIÓN] Definir reglas de desconexión, inactividad, inicio incompleto y espectador sin aliados vivos (§§3, 16).
- [ ] AV-06-12 Integrar Photon Voice 2 para voz entre participantes de la sala; verificar su versión/API instalada antes de usarla.
- [ ] AV-06-13 Espacializar voz por proximidad 3D con distancia configurable y mute; probar desde barco, dron y espectador.
- [ ] AV-06-14 Verificar partida completa 2 vs. 2 y 3 vs. 3, radar, espectador, reinicio y retorno a la misma sala (§14, entrega 06). Verificar 4 y 6 participantes reales; las pruebas previas de 1v1 y de identidad con tres procesos no cubren estas partidas.

## Fase 7 — Segundo mapa, pulido y pruebas finales (§§1–2, 5–7, 9–16)

- [ ] AV-07-01 Completar Arena Naval compacta con islas, canales, cobertura, spawns y recursos equilibrados (§10).
- [ ] AV-07-02 Crear Archipiélago Abierto con rutas alternativas y alcance útil del dron, sin reglas exclusivas (§10).
- [ ] AV-07-03 [DECISIÓN] Ajustar tamaño de mapas, alcance/altura del dron, cobertura y spawns mediante pruebas (§§10, 16).
- [ ] AV-07-04 Implementar HUD de barco, dron, tablet, espectador y avisos restantes definidos en §11.
- [ ] AV-07-05 Crear siluetas y señales visuales originales para distinguir barcos/equipos a media distancia (§12).
- [ ] AV-07-06 Crear VFX originales diferenciados para seis armas, impactos, daño, dron y humo legible (§12).
- [ ] AV-07-07 Crear audio original y mezcla clara para armas, fijación, misil entrante, radar, daño crítico y fabricación (§12).
- [ ] AV-07-08 [DECISIÓN] Validar en pruebas la dirección artística documentada en `docs/ART_DIRECTION.md` junto con modelos, animaciones, música, idioma y accesibilidad detallada (§§12, 16).
- [ ] AV-07-09 [DECISIÓN] Validar PC como plataforma objetivo y esquema teclado/mouse; evaluar gamepad solo si se aprueba (§§0, 11, 16).
- [ ] AV-07-10 Probar 1 vs. 1 con latencia artificial y destrucción del barco mientras se controla el dron (§15).
- [ ] AV-07-11 Probar dos drones sobre un punto, choques enemigos/aliados/superficies y umbrales de velocidad (§15).
- [ ] AV-07-12 Probar fabricación navegando/disparando, desconexión durante cola y topes de munición/reparación (§15).
- [ ] AV-07-13 Probar fijación cancelada, misil/señuelo bajo latencia y repetición de partidas con reinicio completo (§15).
- [ ] AV-07-14 Medir latencia, pérdidas, desincronización y dobles consumos; corregir fallos reproducibles (§15).
- [ ] AV-07-15 Medir duración mediana/p90, evasión, uso de drones, entregas y efectividad de fabricación (§§2, 15).
- [ ] AV-07-16 Medir precisión/daño del cañón y derribo de drones; ajustar vida, daño y cadencia provisionales (§§4–5, 7, 15–16; anexo A).
- [ ] AV-07-17 Medir visitas/disputas por isla central y ajustar tiempos/recetas de recursos y fabricación (§§8–9, 15; anexo A).
- [ ] AV-07-18 Comparar tiempos a recursos, victorias por lado, visibilidad y refugios en ambos mapas (§§10, 15).
- [ ] AV-07-19 Medir y ajustar velocidad, alcance, carga, recolección, cooldown, radar, reparación, fijación y defensas provisionales (§§4–10, 15; anexo A).
- [ ] AV-07-20 Jugar sesiones consecutivas 3 vs. 3 y revisar rendimiento, carga de red y legibilidad con barcos/drones (§§10, 15).
- [ ] AV-07-21 Registrar por cada ajuste hipótesis, observación, cambio y resultado; revisar estrategias dominantes (§§0, 2, 15–16).
- [ ] AV-07-22 Confirmar que la primera versión excluye submarinos, drones armados, intercambio, clases de barco, progresión, matchmaking público, daño por componentes y recuperación de drones abandonados (§14).
