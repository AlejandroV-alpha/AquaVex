# AQUAVEX

## Documento de Diseño de Juego (GDD)

- **Género:** combate naval táctico 3D multijugador PvP
- **Versión:** 0.2 — consolidación de decisiones
- **Fecha:** 23 de noviembre de 2026
- **Versión anterior:** [Respaldo histórico v0.1](archivo/GDD_AquaVex_v0.1.docx) (29 de octubre de 2026)
- **Motor:** Unity 6 — proyecto en Unity 6000.5.6f1, URP
- **Red:** Photon Fusion 2.1.4, Host/Client; Photon Voice 2 incorporado al proyecto
- **Plataforma objetivo:** PC (Windows para las pruebas actuales)
- **Producción:** desarrollo individual; alcance controlado; arquitectura modular y SOLID
**Estado del documento:** fuente de diseño consolidada; balance y sistemas no verificados siguen sujetos a pruebas

> **Alcance de esta revisión.** Esta versión conserva el contenido de las 16 secciones del GDD 0.1 y consolida las decisiones posteriores de AquaVex. No confunde un mockup aprobado, una implementación reportada ni una funcionalidad completamente probada. El GDD define **qué debe hacer el juego**; `docs/TASKS.md` registra el avance; `docs/DECISIONES.md` y `docs/ART_DIRECTION.md` detallan decisiones de producto y arte; `docs/UI_ASSET_SPEC.md` describe contratos y recursos de interfaz. Ante discrepancias, documentar la decisión antes de modificar sistemas.

**Leyenda de estado**

- **Acordado:** regla del producto aprobada y vigente.
- **Implementado/probado:** funcionamiento reportado con evidencia específica; no equivale a haber concluido toda la característica.
- **Inicial / por validar:** referencia numérica o comportamiento de balance sujeto a playtests.
- **Pendiente:** no existe cierre suficiente para declararlo definitivo.
- **Herramienta de desarrollo:** comportamiento interno de depuración, no regla de la experiencia del jugador.

---

## 00. Control de documento y cambios

| Campo | Definición vigente |
| --- | --- |
| Nombre comercial | **AquaVex** (reemplaza el título provisional «Combate Naval Táctico») |
| Concepto | Un barco y un dron por jugador; recolección, fabricación y combate PvP por equipos |
| Jugadores | De 2 a 6, en equipos simétricos 1 vs. 1, 2 vs. 2 o 3 vs. 3 |
| Sesiones | Privadas, creadas por el anfitrión, acceso por código generado por el juego |
| Autoridad | Photon Fusion Host/Client; Host como autoridad central de la partida |
| Presentación | UI en español, uGUI + TextMeshPro + Input System; estilo Low Poly Sci-Fi Naval |
| Redes de voz | Photon Voice 2 como dependencia/integración del proyecto; verificar sus funciones por separado |
| Método de trabajo | SOLID pragmático, recursos propios o generados con IA, sin assets gráficos externos |

### Cambios de decisión respecto a v0.1

1. El nombre **AquaVex** es definitivo para el proyecto; «Combate Naval Táctico» permanece solamente como descripción del género.
2. El modo de red ya no es una hipótesis: se trabaja en **Host/Client con Photon Fusion 2.1.4**.
3. Las salas de jugadores se **crean con código autogenerado**; los códigos manuales del panel técnico no son una opción pública de creación.
4. El contrato normal del código se documenta como **8 símbolos hexadecimales** (0–9, A–F). La aceptación de códigos personalizados de 4–12 caracteres alfanuméricos pertenece al entorno de pruebas y debe permanecer separada del formulario público.
5. El anfitrión configura **modalidad**, pero **no selecciona manualmente el mapa**: la elección de mapa es aleatoria, decidida por el Host y sincronizada.
6. El inicio de partida exige **ocupación completa de la modalidad**, composición válida de equipos y **todos los participantes marcados Listo**. Solo el Host puede iniciar.
7. Los nombres de jugador son locales, sin cuentas, de **2 a 15 caracteres**, persistidos con `PlayerPrefs` y replicados a la sesión.
8. La interfaz distingue **Equipo A azul** y **Equipo B naranja**. El Host se identifica visualmente con una **corona**, no con una etiqueta redundante «Host».
9. Existen **cinco mockups de referencia aprobados**: menú principal, lobby, ajustes, unión con código y selección de modalidad. El frontend reutiliza tres fondos base (menú, ajustes y lobby); los modales oscurecen su pantalla de origen.
10. Se separa el progreso técnico comprobado de lo que aún falta: un flujo probado entre dos jugadores no acredita combate, victoria, resultados definitivos ni todas las variantes 3 vs. 3.

> **Regla de cambio:** daño, vida, cadencia, tiempos de vuelo, reaparición, recetas y costos del GDD 0.1 siguen siendo hipótesis iniciales, salvo decisión posterior expresa. Registrar hipótesis, prueba, resultado y ajuste antes de convertirlos en parámetros definitivos.

---

## 01. Visión, promesa y pilares

### Concepto

**AquaVex** es un juego 3D de acción naval táctica competitiva, con partidas privadas para 2–6 participantes. Cada jugador controla un único barco militar y un dron de recolección sin armas. Los equipos intentan destruir los barcos enemigos, mientras administran riesgos, materiales y fabricación de municiones y defensas durante la partida.

La decisión esencial es **combatir y maniobrar con el barco o dejar de pilotarlo para buscar recursos con el dron**. Los materiales transportados no se consolidan hasta entregarse al barco. No existen mejoras permanentes ni progresión de poder entre partidas.

### Pilares

| Pilar | Traducción a juego |
| --- | --- |
| Riesgo y recompensa | El barco queda sin control directo mientras el jugador vuela el dron; la carga se pierde si el dron es destruido. |
| Destreza | Apuntado manual, maniobras, interceptar drones, evitar torpedos y aprovechar el espacio. |
| Economía táctica | Capacidad limitada del dron, recursos comunes, un recurso central disputado y recetas competitivas. |
| Igualdad | Mismo barco inicial, mismas reglas y ausencia de ventaja persistente entre encuentros. |
| Alcance viable | Un modelo principal de barco, drones sin armas, pocas animaciones, sistemas compartidos y dos mapas previstos. |

**Modalidades acordadas:** 1 vs. 1, 2 vs. 2 y 3 vs. 3. Cada participante maneja su propio barco. **Victoria:** eliminar todos los barcos rivales. **Duración:** sin temporizador de finalización; ritmo real pendiente de playtests.

---

## 02. Estructura y bucle de partida

| Etapa | Experiencia | Decisión / riesgo |
| --- | --- | --- |
| 1. Acceso y preparación | Crear sala, compartir/ingresar código, entrar al lobby, formar equipos, elegir modalidad, marcar Listo. | Cupos completos y equipo válido antes de comenzar. |
| 2. Contacto | Tomar el barco, maniobrar, reconocer rivales y combatir con el cañón básico. | Exponerse o priorizar recursos. |
| 3. Recolección | Alternar al dron, llegar a islas y recoger hasta 5 unidades. | Barco vulnerable; dron interceptable. |
| 4. Entrega | Volver al barco y descargar materiales de manera automática. | Regresar a tiempo o perder la carga. |
| 5. Fabricación | Abrir tablet, elegir receta y encolar consumibles. | Gastar recursos comunes o ahorrar para armamento avanzado. |
| 6. Escalada | Disputar la isla central y utilizar armas/defensas especiales. | Riesgo elevado por el componente avanzado. |
| 7. Resultado | Destruir al equipo contrario, mostrar resultado y volver al lobby de la misma sala. | Preparar una nueva partida sin recrear la sala. |

**Ritmo inicial por validar:** el componente avanzado aparece por primera vez a los 2:00 minutos; vuelve 90 segundos después de ser recogido. Se propone revelar brevemente posiciones enemigas por radar cada 60 segundos para reducir evasión prolongada. No se establece una duración promedio sin pruebas.

---

## 03. Reglas competitivas, jugadores y sesiones privadas

### 03.1 Reglas de equipos y victoria

- Dos equipos simétricos según modalidad: 1/1, 2/2 o 3/3; exactamente un barco de red por jugador.
- Todos los jugadores comienzan con barco y estadísticas equivalentes, cañón básico ilimitado y sin consumibles especiales iniciales.
- El barco que llega a cero de vida queda eliminado hasta la siguiente partida; no reaparece durante el enfrentamiento.
- El jugador eliminado pasa a espectador de compañeros que continúan activos; la experiencia final del espectador sigue pendiente de completar y verificar.
- Gana el equipo que destruye todos los barcos rivales. Los empates por destrucción simultánea siguen pendientes de regla precisa.
- Sin daño aliado por armas ni colisiones entre compañeros; choques fuertes con islas/rocas sí pueden causar daño.
- No hay tiempo límite de partida. El radar periódico es una herramienta inicial de balance, no una garantía de duración.
- Tras el resultado, los jugadores regresan al lobby de la **misma sala** para otra partida, con estado de disponibilidad reiniciado.

### 03.2 Identidad del jugador

**Acordado:** no habrá cuentas, registro, perfiles en línea ni autenticación de usuario. Al arrancar se recupera el nombre visible guardado en `PlayerPrefs`. Si falta o es inválido, se genera y guarda un nombre con el formato `Jugador-4821`. El jugador puede cambiarlo desde **Ajustes**. El nombre visible debe tener de **2 a 15 caracteres**, según la [decisión aprobada](DECISIONES.md#nombre-visible). La sincronización de ese nombre en la sesión Fusion se incorporará por separado.

### 03.3 Creación normal de sala

1. En el menú, seleccionar **Crear sala privada**.
2. El sistema genera automáticamente un código legible de **8 caracteres hexadecimales** (`0–9` y `A–F`) para la sesión. Ejemplo de formato real: `FC966CCF`.
3. El sistema crea la sesión privada por medio de Photon Fusion, bajo autoridad Host, con capacidad técnica máxima de **6 participantes** y sin aparecer en listados públicos (`IsVisible = false`).
4. Una vez confirmada la creación, mostrar el código para que el anfitrión lo comparta y acceder al lobby.
5. Si el código ya estuviera ocupado, el sistema debe evitar una sala ambigua: reintentar generación o informar un fallo. **Este manejo es requisito de diseño, no prueba de que el caso de colisión ya esté implementado**.

**No se ofrece al jugador un campo para elegir un código propio.** Compartir un código permite buscar la sesión, pero no constituye una contraseña fuerte ni reemplaza controles de red.

### 03.4 Unión normal a una sala

1. Elegir **Unirse con código**.
2. Escribir el código recibido; el texto mostrado debe conservar lo introducido por el usuario.
3. Para la búsqueda, el sistema puede ignorar espacios en extremos y normalizar internamente letras a mayúsculas, sin reescribir lo visible.
4. El contrato público debe validar la forma generada: tras normalización, **exactamente 8 caracteres hexadecimales**. Si no coincide, mostrar error de formato sin iniciar una solicitud de conexión.
5. Si el formato es correcto, intentar la unión y distinguir **sala inexistente**, **sala llena/inaccesible** y **error de conexión** cuando exista información suficiente para hacerlo.
6. Evitar intentos simultáneos, permitir corregir el campo y mantener navegación por teclado/ratón, foco y mensajes sin mover los botones.

**Antecedente de implementación:** se informó que el servicio acepta **4–12 caracteres alfanuméricos** y se probó la unión usando `NAVAL7` (Host desde panel de pruebas, Client desde ejecutable). Esa compatibilidad demuestra funcionamiento de la infraestructura, **no cambia el contrato público aprobado**. El formulario normal y las rutas de depuración deben distinguirse para que el panel técnico no dicte reglas del producto. Cualquier cierre de este ajuste debe documentarse en `TASKS.md`.

**Nota sobre los mockups:** `7F3K9D` es una cadena ilustrativa de interfaz, **no válida** como código autogenerado de 8 caracteres hexadecimales. No usarla como prueba de aceptación del formato público. Usar códigos válidos en pruebas funcionales; conservar el diseño gráfico de los mockups sin reinterpretar sus muestras como reglas.

### 03.5 Herramientas internas de desarrollo

El panel de pruebas puede permitir al Host crear una sesión con código personalizado de **4 a 12 letras o números** para depuración y automatización manual. Es una capacidad **exclusivamente técnica** y no aparecerá como opción normal del menú ni impondrá sus reglas sobre la generación pública. Separar la puerta de entrada pública de las utilidades de pruebas, manteniendo la capacidad de probar escenarios controlados.

### 03.6 Lobby, modalidad, equipos e inicio

- **Un solo lobby adaptable** a 1 vs. 1, 2 vs. 2 y 3 vs. 3; no construir tres lobbies diferentes.
- El lobby enseña el código, los participantes, sus nombres, equipos, disponibilidad, modalidad y mapa cuando corresponda.
- **Equipo A: azul. Equipo B: naranja**; diferenciación adicional por letras/formas, no solo por color.
- El anfitrión se identifica con **corona** sobre su silueta o tarjeta; evitar etiqueta «Host» redundante cuando el diseño ya lo expresa.
- Todos los participantes pueden alternar **Listo/No listo**.
- Solo el Host puede abrir la selección de modalidad y **iniciar la partida**.
- El modal de modalidad ofrece 1 vs. 1, 2 vs. 2 y 3 vs. 3; las opciones incompatibles con el estado actual se muestran deshabilitadas. Tiene **Aplicar** y **Cancelar** y no expulsa jugadores para forzar un modo.
- Para iniciar deben estar **completos los cupos de la modalidad**, haber equipos válidos y estar **todos Listo**. Indicar visualmente por qué no se puede iniciar.
- El mapa **se elige aleatoriamente por el Host y se sincroniza**, en lugar de ofrecer selección manual al jugador. Quedan por verificar el momento exacto de elección y el catálogo efectivo de mapas de la versión jugable.
- Durante la carga se bloquean cambios incompatibles de modalidad y estado; el Host dirige la transición de red.
- Al terminar una partida se reinician estados temporales pertinentes para preparar otra en el mismo lobby.

### 03.7 Salida, desconexiones y resultados

- Si sale voluntariamente un **Client**, su salida afecta su participación; la sesión continúa con el Host mientras las reglas de la sesión lo permitan.
- Si sale el **Host**, la sesión finaliza y los clientes regresan al menú con mensaje comprensible; no prometer migración automática de anfitrión.
- Reingreso a una sala existente puede probarse, pero **reconexión a una partida activa** no se declara recuperación garantizada.
- Desempate, abandono durante el combate, desconexión simultánea y continuidad de resultados requieren especificación/pruebas.
- Los resultados de depuración actuales **no acreditan todavía** una pantalla de victoria real basada en destrucción de barcos (tarea reportada pendiente: `AV-06-08`).

---

## 04. Barcos, control y supervivencia

### Movimiento y cámara

Un solo modelo de barco para todos. Navegación entre arcade y simulación: aceleración y frenado progresivos, inercia moderada, giro suficientemente ágil y tercera persona. El ratón orienta cámara/mira y el cañón apunta dentro de sus límites. El jugador no controla un submarino.

**Al alternar al dron**, el barco queda sin pilotaje manual. El comportamiento central previsto es **avance recto automático, sin decisiones de ruta, giros ni disparos automáticos**; si su estado inicial es detenido, conservarlo sin inventar una aceleración instantánea. La antigua propuesta de ofrecer «estacionario» y «avance recto» como opciones separadas no debe implementarse como un nuevo selector sin decisión expresa. El control vuelve al barco al entregar carga, perder el dron o utilizar retorno de emergencia. El ajuste exacto de inercia/autopiloto se validará con prototipo.

### Vida, daño y colisiones

| Parámetro | Referencia | Estado |
| --- | --- | --- |
| Vida máxima del barco | 1.000 puntos | Inicial / por validar |
| Cañón básico contra barco | 10 daño | Inicial / por validar |
| Daño aliado | Desactivado en armas/embestidas | Acordado |
| Embestida contra rival | Daño según intensidad y umbral | Regla acordada, fórmula pendiente |
| Choque fuerte contra isla/roca | Puede causar daño | Regla acordada, umbral pendiente |
| Kit de reparación | 25 % vida máxima, máximo 2 usos | Inicial / por validar |
| Daño de módulos específicos | No existe por componentes independientes | Acordado |

---

## 05. Armamento ofensivo

El juego incluye **un cañón básico ilimitado** y **cinco armas ofensivas fabricables**. Sumadas a las tres defensas fabricables, hay **ocho tipos de consumibles fabricables**; no confundir ese total con nueve armas especiales. Cada arma ofensiva tiene selección y recarga independientes. Las defensas se activan con controles propios.

| Arma | Función | Daño de referencia | Recarga inicial |
| --- | --- | ---: | ---: |
| Cañón básico (inicial) | Apuntado manual, desgaste de barcos y ataque a drones; munición ilimitada | 10 contra barco | 0,6 s |
| Proyectil perforante | Disparo grande y manual de alto impacto directo | 70 | 2,5 s |
| Torpedo | Recorre la superficie del agua; es esquivable | 150 | 8 s |
| Mina naval | Se coloca en el mar y se activa por cercanía enemiga | 120 | 5 s |
| Misil antibuque pesado | Requiere fijación visual y sigue un objetivo; vulnerable a señuelos | 250 | 12 s |
| Salva de cohetes | Área seleccionada; daño según impactos | Hasta 200 | 10 s |

**Fijación y contrajuego.** Cañón y perforante se apuntan manualmente. El misil requiere mantener el blanco aproximadamente **2 s** y reinicia la fijación si se pierde antes de completar. Los señuelos pueden desviarlo. La salva recompensa posicionamiento y no asegura su daño máximo. El cañón básico puede elevarse para impactar drones: resistencia inicial aproximada de **3 aciertos**.

**Capacidades máximas iniciales**, contando munición disponible y pendiente de fabricación:

| Tipo | Máximo por barco |
| --- | ---: |
| Cañón básico | Ilimitado |
| Proyectil perforante | 10 |
| Torpedo | 4 |
| Mina naval | 3 |
| Misil pesado | 2 |
| Salva de cohetes | 2 |

**Balance:** todos los daños, tiempos, topes y costos requieren pruebas. Las armas avanzadas deben ser potentes, escasas y costosas, sin convertir al cañón básico en irrelevante.

---

## 06. Equipamiento defensivo

Hay **tres defensas consumibles fabricables**, activables con acciones propias sin requerir cambiar el arma ofensiva. Las restricciones de uso simultáneo se verifican durante balance.

| Defensa | Efecto | Límites / contrajuego |
| --- | --- | --- |
| Cortina de humo | Nube temporal que reduce visibilidad del barco | Duración/densidad e interacción con fijación pendientes |
| Señuelo antimisiles | Objetivo falso que intenta desviar misiles guiados | No garantiza inmunidad; alcance y efectividad pendientes |
| Kit de reparación | Recupera hasta 25 % de vida máxima de inmediato | Máximo 2 usos/partida; costo alto; 10 s de fabricación propuestos |

Evitar que la reparación repetida, el humo o eludir combates produzcan encuentros interminables.

---

## 07. Dron de recolección

### Rol y control

Cada jugador posee un dron ligero en tercera persona; vuelo simplificado 3D con avance, retroceso, giro, ascenso y descenso, y límite de altura. **No tiene armas**. El usuario alterna el control entre barco y dron. El barco permanece vulnerable mientras el dron opera.

### Reglas operativas

| Evento | Comportamiento |
| --- | --- |
| Despliegue | Disponible con barco en movimiento o detenido; cámara y entradas pasan al dron. |
| Alcance | Radio máximo desde la posición vigente del barco: puede regresar, no alejarse más. Magnitud pendiente. |
| Recolección | Aproximarse, presionar botón y mantenerse casi inmóvil durante un tiempo. Alejarse interrumpe. |
| Capacidad | 5 unidades combinando materiales; el raro ocupa inicialmente una plaza. |
| Entrega normal | Al volver al radio del barco, descargar automáticamente y restablecer su control. |
| Retorno de emergencia | Recuperar inmediatamente el barco sacrificando dron y **toda la carga**. |
| Destrucción | Perder carga y volver al barco; aproximadamente 15 s de enfriamiento antes de otro dron. |
| Dron contra cañón | Aproximadamente 3 impactos básicos para destruirlo; por balancear. |
| Colisión entre enemigos | Si es suficientemente fuerte, **ambos drones se destruyen** y pierden carga. |
| Colisión aliada | Sin daño entre drones del mismo equipo. |

**Tiempos de recolección iniciales:** común **4 s/unidad** y avanzado **6 s/unidad**. **Enfriamiento de 15 s** acordado para destrucción/retorno de emergencia; tras entrega normal, la ausencia de cooldown sigue siendo **propuesta por validar**. Umbral de velocidad de colisiones y radio de vuelo por definir.

---

## 08. Materiales, recursos y economía

| Material | Tipo | Usos previstos |
| --- | --- | --- |
| Metal | Común | Perforantes, torpedos, minas y reparación |
| Combustible | Común | Torpedos, misiles, cohetes y defensas |
| Componentes electrónicos | Común | Guiado, señuelos, munición avanzada y reparaciones |
| Componente militar avanzado | Raro | Obligatorio para misil pesado y salva de cohetes |

**Aparición acordada y parámetros iniciales:** puntos fijos en las islas; materiales comunes mixtos; reaparición común **30 s** tras recolección (inicial). La isla central concentra el componente avanzado: **una unidad por aparición**. Primera aparición a **2:00 min**, siguiente **90 s** después de recogerlo (valores iniciales). Aviso a todos al aparecer; su localización general es conocida y disputable por ambos equipos.

Los recursos pueden ser recogidos por cualquier participante elegible; un mismo punto **no puede otorgar material dos veces simultáneamente**. La carga del dron es provisional. Los materiales entregados se almacenan en un inventario **individual del barco**, inicialmente sin límite global, sin compartir ni comerciar con compañeros. El inventario se reinicia cada partida.

---

## 09. Tablet, inventario y fabricación

El jugador abre una **tablet** para consultar inventario, recetas, costos, cola y progreso. La fabricación es ligera y se integra al combate, no constituye un sistema de progreso persistente.

1. Seleccionar una receta y verificar recursos y topes del producto.
2. Descontar materiales al **encolar** el objeto.
3. Fabricar **secuencialmente**, un producto a la vez.
4. Continuar procesando al cerrar la tablet, navegar o combatir.
5. Añadir el resultado al inventario al terminar; iniciar automáticamente el siguiente pedido.
6. Mantener validación autoritativa para evitar doble consumo, duplicaciones y fabricación no autorizada.

### Recetas de referencia (NO son balance definitivo)

| Consumible | Metal | Combustible | Electrónica | Avanzado | Resultado |
| --- | ---: | ---: | ---: | ---: | --- |
| Proyectil perforante | 2 | — | — | — | 1 proyectil |
| Torpedo | 2 | 2 | — | — | 1 torpedo |
| Mina naval | 2 | — | 1 | — | 1 mina |
| Misil pesado | 2 | 2 | 2 | 1 | 1 misil |
| Salva de cohetes | 2 | 2 | 1 | 1 | 1 salva |
| Cortina de humo | 1 | 1 | — | — | 1 uso |
| Señuelo antimisiles | — | 1 | 1 | — | 1 uso |
| Kit de reparación | 3 | 2 | 2 | — | 1 uso |

La munición lista y la pendiente de cola cuentan juntas para respetar los topes por tipo. No superar dos reparaciones por partida. **Pendiente:** tiempos de cada receta, capacidad de cola, cancelación y reembolso; si se abre la tablet mientras el barco se mueve, precisar el comportamiento de entradas sin introducir automatización extra.

---

## 10. Mapas y composición espacial

Dos mapas previstos que comparten reglas, barco, dron, arsenal y economía; no deben adquirir mecánicas exclusivas injustificadas.

| Mapa | Intención | Diseño |
| --- | --- | --- |
| **Arena Naval** | Primer prototipo, contacto frecuente | Compacto, islas próximas, canales y rutas de dron cortas |
| **Archipiélago Abierto** | Más navegación y posicionamiento | Mar amplio, islas dispersas y rutas; respetar alcance de drones |

- Spawn de equipos en extremos opuestos, equilibrados, con aliados cercanos.
- Isla central entre equipos, con punto raro disputado.
- Varias fuentes comunes por isla; no una sola por isla.
- Cobertura, línea de visión y distancias compatibles con barco/dron sin choques involuntarios excesivos.
- Radar enemigo breve cada **60 s** como hipótesis inicial.
- **Selección de mapa:** aleatoria y centralizada en el **Host**, replicada antes de cargar la partida. El jugador no elige mapa manualmente.
- La escena `NavalArena` existe dentro del flujo técnico actual; el segundo mapa sigue sujeto al avance del roadmap. No asumir que ambos escenarios están terminados.

Verificar equidad de tiempo hasta recursos, aparición por bando, tamaño/rendimiento, visibilidad y hasta seis barcos con sus drones potenciales.

---

## 11. Interfaz, estados y experiencia de usuario

### 11.1 Principios de UX

Interfaz de videojuego naval táctico, no panel administrativo. Priorizar acciones visibles, jerarquía clara, lectura a distancia, navegación consistente, español y feedback fiable. La identidad ya definida no debe rediseñarse cada vez que se construye una nueva pantalla.

**Base técnica acordada:** uGUI + TextMeshPro; Input System y `InputSystemUIInputModule`, `CanvasScaler`, un `EventSystem` por instancia; navegación con ratón, Tab, Enter y Escape donde corresponda. No UI Toolkit, contenedores DI ni frameworks adicionales sin necesidad.

### 11.2 Pantallas, modales y estados

| Pantalla / estado | Datos y comportamiento |
| --- | --- |
| **Menú principal** | AquaVex, **Crear sala privada**, **Unirse con código**, **Ajustes** y **Salir**. Su diseño visual fue aprobado. |
| **Crear sala** | Progreso, código generado, confirmación o error; sin entrada pública de código personalizado. |
| **Unirse con código** | Título, descripción, campo, error reutilizable, **Cancelar** y **Unirse**; foco y teclado funcionales. |
| **Lobby** | Código, participantes y nombres, corona del Host, equipos azul/naranja, modalidad, disponibilidad y comienzo. |
| **Selección de modalidad** | Solo Host; 1 vs. 1 / 2 vs. 2 / 3 vs. 3, inválidas deshabilitadas, **Aplicar/Cancelar**. |
| **Ajustes** | Nombre local de **2 a 15 caracteres**, volumen y controles realmente existentes. |
| **Conexión / espera** | Mensajes claros, prevenir solicitudes repetidas, causas específicas; sin progreso inventado. |
| **Carga** | «Cargando mapa» / «Esperando participantes», indicador indeterminado. |
| **HUD barco** | Vida, arma, municiones, recarga, defensas, radar y objetivo. |
| **HUD dron** | Carga, alcance, materiales, recolección, retorno y cooldown. |
| **Tablet** | Inventario, recetas, costos y cola. |
| **Espectador** | Aliado observado, cambio de objetivo y estado de partida. |
| **Resultados** | Ganador real y datos básicos; retorno al mismo lobby. |

**Cinco mockups aprobados como referencias de composición:** menú, lobby, ajustes, unión por código y selección de modalidad. Son patrones de experiencia visual; los textos de ejemplo y los estados ficticios del mockup **no sustituyen reglas del juego**. Usar tres fondos reutilizables (menú, ajustes y lobby), con oscurecimiento contextual detrás de modales.

### 11.3 Modal «Unirse con código»

El modal conserva su marco angular, biseles, paleta, tipografía, X y logotipo integrados, barra de título, descripción, campo y botones. Los refinamientos visuales recientes se aceptaron en su **estado inicial**; los cambios funcionales deben preservar el diseño.

- El placeholder «Código de sala» aparece cuando está vacío y desenfocado; foco y cursor no se superponen con el placeholder.
- El texto que el jugador escribe permanece visualmente intacto y centrado; la normalización ocurre al buscar.
- La franja de error se oculta de inicio y reserva espacio para no mover botones al aparecer.
- Errores de formato distintos de sala inexistente y errores de conexión.
- Apertura/cierre con X, Cancelar y Escape; navegación con Tab/Enter y restauración de foco.
- Validación visual de referencia a **1920 × 1080** y **1366 × 768**, desde `Bootstrap`.
- El estado inicial y las pruebas reportadas de ingreso/error no equivalen por sí solas al cierre de toda la tarea `AV-01-13`.

### 11.4 Mensajes esenciales

- «Ingresa un código de sala»; «El código no tiene el formato esperado»; «La sala no existe o el código es incorrecto»; mensaje separado para conexión fallida. Texto exacto adaptable sin cambiar la distinción semántica.
- «Material militar avanzado disponible»; «Dron destruido / desplegable en X s»; «Fabricación completada».
- «Objetivo fijado» / «Fijación interrumpida»; «Barco destruido»; victoria/derrota.
- Describir bloqueos de inicio («Faltan jugadores», «No todos están listos», etc.) sin depender solo de color.

### 11.5 Entrada y accesibilidad

Teclado + ratón inicialmente. Entradas separadas para navegar, apuntar, disparar, seleccionar arma, desplegar/retornar dron, abrir tablet y defensas. Asignaciones exactas y soporte de mando **pendientes**, conforme a pruebas de ergonomía. Conservar foco, contraste, targets interactivos razonables y mensajes accesibles por texto.

---

## 12. Dirección artística, audiovisual e identidad

**Dirección oficial:** **Low Poly Sci-Fi Naval**: siluetas de barcos legibles, grandes planos angulares, superficies simplificadas, detalles tecnológicos discretos y ambiente naval fantástico coherente. Evitar hiperrealismo, militarismo fotográfico, cyberpunk genérico, ornamento excesivo y animaciones costosas. Priorizar producción viable individual, pocos recursos propios y animaciones indispensables.

### Paleta semántica principal

| Rol | Hexadecimal | Uso |
| --- | --- | --- |
| Base profunda | `#101A2B` | Paneles, fondos y contenedores |
| Interacción | `#12BFCB` | Foco, selección, contornos activos |
| Equipo A / aliado contextual | `#3F82C5` | Azul para identificación de equipo/aliado según contexto |
| Acento cálido / Equipo B | `#F0A245` | Naranja del equipo B y advertencias según contexto, con distinciones adicionales |
| Peligro / daño / enemigo contextual | `#E65D60` | Daño, errores y peligro; **no usar rojo para identificar de forma permanente al Equipo B** |

El verde identifica estados positivos según la [dirección artística](ART_DIRECTION.md). Complementarlo con texto, iconos y contraste. Las asignaciones «aliado»/«enemigo» dependen del jugador local; el equipo A no es siempre «mi equipo».

**Fondos:** reutilizar los de menú, ajustes y lobby. Los modales usan el fondo asociado atenuado. **Recursos:** gráficos/modelos propios o generados mediante IA, sin incorporar assets externos de terceros. No usar gráficos de depuración Photon como identidad del juego. Conservar la organización y los recursos existentes; no regenerar logotipos aprobados sin motivo.

**Audio y VFX previstos:** disparos diferenciados para seis armas ofensivas, impactos, estelas, daño, explosión de dron y alertas de misil, radar y fabricación; humo legible y mezcla clara. Photon Voice 2 es parte de la integración técnica, pero **su comportamiento de voz en sala/partida debe verificarse** antes de declararlo funcionalidad completa.

---

## 13. Arquitectura técnica: Unity, Fusion y SOLID

### 13.1 Herramientas y escenas

| Elemento | Definición |
| --- | --- |
| Editor | Unity 6000.5.6f1 (URP) |
| Networking | Photon Fusion 2.1.4, Host/Client |
| Voz | Photon Voice 2.63.0 instalado al sincronizar esta documentación; funcionalidad por verificar |
| UI | uGUI + TextMeshPro + Input System |
| Flujo principal | `Bootstrap → Frontend → NavalArena → Frontend` |
| Escena auxiliar | `SampleScene` para desarrollo/pruebas; no reemplaza el flujo de usuario |
| Organización | Scripts funcionales en `Assets/01_Scripts`, prefabs en `Assets/02_Prefabs`, arte existente en `Assets/03_Art`, documentación en `docs/` |

`Bootstrap` inicializa la aplicación/servicios; `Frontend` presenta menú, ingreso, lobby y ajustes; `NavalArena` representa la escena principal jugable del prototipo. El **Host** controla cambios de escenas conectadas. No crear una escena por cada modal ni duplicar `NetworkRunner`.

### 13.2 Contratos entre capas

| Capa | Responsabilidad | Ejemplos de módulos / contratos |
| --- | --- | --- |
| Dominio / reglas | Vida, daño, límites, costos, victoria y formato de códigos | Reglas y validaciones independientes de Canvas y Fusion |
| Gameplay | Movimiento, cámaras, colisiones, acciones de barco y dron | BoatMotor, DroneMotor, ResourceView |
| Red | Autoridad, estado replicado, entradas sincronizadas, cargas | NetworkRunner, NetworkBehaviour, SessionMatchManager |
| Presentación | Vistas, mensajes, navegación y acciones de usuario | FrontendNavigator, FrontendModal, JoinRoomModalView, Presenters |
| Configuración | Datos de armas, recetas y balance | ScriptableObjects, ajustes de partida |

Los nombres de ejemplo indican responsabilidades lógicas; **no son una orden de crear clases que no hagan falta**. Aplicar SOLID de forma pragmática: funciones pequeñas, baja dependencia, composición, interfaces donde haya sustituciones reales, `/// <summary>` por función conforme a las convenciones del proyecto. Evitar «clase dios», servicio global nuevo o DI genérico innecesario.

### 13.3 Separación de UI y red

- Las **vistas** muestran datos sencillos y emiten intención. No conocen `NetworkRunner`, RPC ni propiedades de NetworkObjects.
- Los **presentadores/navegadores** transforman intención en comandos de aplicación, actualizan UI y gestionan pantallas/modales locales.
- Un adaptador junto al servicio transforma estado Fusion en datos mostrables; la autoridad verifica solicitudes.
- `AppRoot`, servicios y Runner persisten según diseño; el Canvas de `Frontend` no conserva referencias a objetos de escena destruidos.
- Cargas conectadas, regreso de partida y autoridad no deben depender de pulsaciones directas en vistas.
- El panel de depuración IMGUI/`OnGUI` queda separado de la experiencia final; puede existir solo para pruebas.

### 13.4 Autoridad multijugador

El Host valida **creación/estado de sala**, equipos, reglas de inicio, cambios de modalidad, mapa elegido, daños, inventarios, recursos, fabricación, eliminaciones y victoria. Los clientes **solicitan** acciones; no establecen resultados definitivos.

Usar `NetworkObject`/`NetworkBehaviour` y propiedades replicadas donde correspondan; RPC para eventos puntuales; temporizadores ligados a ticks para recargas, respawn y cooldown. Diferenciar configuración inmutable (ScriptableObjects) de estado vivo de red. Mantener un barco de red por jugador con la autoridad que corresponda al flujo Host/Client.

### 13.5 Integración comprobada / limitaciones

Se reportó prueba real de Host en Editor y Client en compilación Windows, con dos participantes e ingreso mediante código normalizado. También se informó compilación Windows satisfactoria y verificación `git diff --check`. **MPPM Player 2** continúa fallando por carga de `NetworkProjectConfigAsset`; registrar incidencia sin afirmar que invalida la prueba real Host/Client. El fallo de MPPM no autoriza a omitir las pruebas posteriores de seis jugadores ni de gameplay.

---

## 14. Alcance, fases y estado del proyecto

### Núcleo jugable / vertical slice

| Orden | Entrega verificable | Situación documental |
| --- | --- | --- |
| 01 | Salas privadas, Host/Client y conexión de 2 jugadores; un barco por jugador | Base de red reportada probada; contrato público de códigos a alinear |
| 02 | Navegación, cámara, cañón, vida sincronizada, eliminación y resultado real 1 vs. 1 | No dar por completado con una sala funcional |
| 03 | Dron, cambio de control, radio, recolección y entrega | Pendiente de evidencia de integración completa |
| 04 | Tablet, inventario y cola de fabricación | Pendiente de evidencia de integración completa |
| 05 | Cinco municiones especiales, tres defensas, colisiones, recursos avanzados y balance | Pendiente de evidencia de integración completa |
| 06 | Equipos 2 vs. 2 / 3 vs. 3, espectador, radar, victoria y retorno al lobby | UI/flujo planificados; resultado real pendiente |
| 07 | Segundo mapa, pulido, audio, voz, métricas y correcciones de red | Por desarrollar y verificar según `TASKS.md` |

### Estado del frontend al 23-11-2026 (según evidencias reportadas)

- **Menú principal:** composición visual aprobada.
- **Modal «Unirse con código»:** composición visual aprobada; placeholder, foco, mensajes y validaciones probadas en Play Mode según el informe de Codex, a **1920 × 1080** y **1366 × 768**.
- **Sesión con dos participantes:** probada entre Editor/Windows; el test con `NAVAL7` usó un **código técnico personalizado**, no demuestra que el contrato público de 8 hex ya esté aplicado.
- **`AV-01-13`:** permanece **pendiente** hasta que el equipo cierre explícitamente sus criterios en `docs/TASKS.md`.
- **Lobby, ajustes y selección de modalidad:** diseños de referencia aprobados, no equivalentes por sí mismos a implementaciones funcionales terminadas.
- **Resultados reales/condición de victoria y mapas restantes:** no declarados completados.

### Fuera de alcance inicial

Submarinos y combate subacuático; drones armados; intercambio de recursos; barcos de distintas clases; ventajas permanentes, cuentas, clasificación pública y matchmaking automático; daño modular avanzado; reanudar control de un dron abandonado; sistemas sofisticados de migración de Host no prometidos.

---

## 15. Plan de pruebas, aceptación y balance

### 15.1 Pruebas mínimas del flujo privado

1. Crear sala desde interfaz pública y comprobar que el código se **autogenera** con **8 hex**.
2. Verificar que los participantes pueden compartir/introducir el código válido, también en minúsculas o con espacios en extremos sin modificar visualmente el texto.
3. Rechazar vacío, longitud incorrecta, caracteres fuera de `0–9/A–F` y códigos inexistentes con mensajes apropiados, sin iniciar conexión para errores de formato.
4. Confirmar Host en Editor y Client en Windows con dos jugadores; repetir al salir/regresar sin estado fantasma.
5. Verificar límites de 2/4/6 participantes, elección de modalidad y distribución válida de equipos.
6. Probar Listo/No listo para todos; Inicio exclusivo del Host, solo con cupos completos y todos listos.
7. Comprobar mapa decidido aleatoriamente por el Host, replicado y carga consistente.
8. Probar pérdida de Host, salida de Client, error de red y retorno al frontend sin promesas falsas de reconexión.
9. Aislar los códigos personalizados de pruebas de la creación pública, sin eliminar las herramientas útiles para depuración.
10. Verificar layout, navegación, foco, errores, 1920 × 1080 y 1366 × 768; consola y referencias de componentes.

### 15.2 Pruebas mínimas de juego

1. 1 vs. 1 con latencia artificial; destruir un barco mientras su jugador controla el dron.
2. Dos drones intentando tomar el mismo recurso: una única concesión autorizada.
3. Colisiones fuertes/leves entre drones rivales, aliados e islas.
4. Fabricar mientras se navega/dispara y bajo desconexión: sin duplicar recursos ni productos.
5. Alcanzar topes de munición con cola pendiente y de 2 kits de reparación.
6. Lanzar misil, cancelar fijación, disparar, usar señuelo e introducir latencia.
7. Repetir partidas en la misma sala y verificar reinicio de materiales, municiones y disponibilidad.
8. Jugar 3 vs. 3 consecutivo para observar latencia, rendimiento, legibilidad y sincronización.

### 15.3 Hipótesis y métricas

| Pregunta | Medición | Parámetro revisable |
| --- | --- | --- |
| ¿Se usan los drones? | Viajes, entregas, pérdidas, tiempo en control | Capacidad, tiempos, alcance |
| ¿Vale la pena fabricar? | Consumibles creados/usados, bajas por especiales | Recetas, daños, cola |
| ¿Se prolongan combates? | Duración mediana/p90, evasión | Radar, reparación, islas |
| ¿El cañón frustra? | Precisión, derribos de dron, daño/min | Cadencia, daño, hitboxes |
| ¿Son justos los mapas? | Tiempo a recursos, victorias por lado | Cobertura, spawn, escala |
| ¿Es estable la red? | Latencia, pérdida, replicación, doble consumo | Autoridad, ticks, feedback |
| ¿Se disputa la isla central? | Visitas, enfrentamientos, muertes y obtención del raro | Respawn, costos avanzados |

El registro de balance debe incluir **hipótesis → evidencia → cambio → nuevo resultado**, no solo números cambiados sin medición.

---

## 16. Riesgos, decisiones abiertas y control de alcance

| Prioridad | Tema | Estado / acción requerida |
| --- | --- | --- |
| Alta | Contrato de códigos | Alinear el formulario público a 8 hex autogenerados, preservando panel de pruebas aislado; verificar colisiones. |
| Alta | Inicio del lobby | Comprobar ocupación exacta, todos Listo, equipos válidos y Host único para iniciar. |
| Alta | Resultado real y regreso | Implementar/verificar victoria por eliminación y retorno correcto a la misma sala. |
| Alta | Autoridad de recursos y crafting | Evitar recolección duplicada, doble consumo y fabricación inconsistente. |
| Alta | Salida del anfitrión | Cerrar sesión y devolver clientes con mensajes; definir resultados si sucede durante partida. |
| Alta | Combate sin tiempo límite | Medir evasión, duración y riesgo de estrategias interminables. |
| Media | Balance dron/cañón | Validar impactos, tamaño, visibilidad y enfriamiento. |
| Media | Mapa aleatorio | Confirmar catálogo elegible, momento de selección y sincronización entre clientes. |
| Media | Economía/recetas | Confirmar costos, tiempos de creación, cola máxima y cancelación/reembolso. |
| Media | Drone autopiloto / vuelo | Cerrar detalles de estado inicial, radio, retorno normal, altura y choque. |
| Media | Defensas | Efectividad de humo/señuelo y límites de reparación. |
| Media | Empate, espectador, abandonos | Definir casos límite y replicación de resultados. |
| Media | MPPM | Investigar carga de `NetworkProjectConfigAsset` en Player 2; no bloquear pruebas Editor/Windows si estas funcionan. |
| Media | Voz | Determinar canales, controles y validación real de Photon Voice. |
| Baja | Controles finales | Ajustar teclas, ergonomía, eventualmente gamepad si se aprueba. |

**Política de alcance:** antes de sumar nuevas mecánicas, demostrar que **combate naval + dron + recursos + fabricación** genera decisiones interesantes en 1 vs. 1. El desarrollo es individual: preferir calidad verificable a multiplicar mapas, armas, animaciones o dependencias.

---

## Anexo A. Matriz de parámetros iniciales

| Parámetro | Referencia | Estado |
| --- | --- | --- |
| Barco: vida | 1.000 puntos | Balance inicial |
| Cañón básico | 10 daño a barco; 0,6 s | Balance inicial |
| Dron: resistencia | ~3 impactos de cañón | Balance inicial |
| Dron: carga máxima | 5 unidades | Balance inicial |
| Recolección común / rara | 4 s / 6 s | Balance inicial |
| Cooldown por pérdida de dron | ~15 s | Balance inicial |
| Reaparición común | 30 s | Balance inicial |
| Recurso raro: inicio / reaparición | 2:00 min / 90 s | Balance inicial |
| Raro por aparición | 1 en isla central | Regla acordada; ritmo por medir |
| Radar | Cada 60 s; revelación breve | Balance inicial |
| Fijación misil pesado | ~2 s sin perder blanco | Balance inicial |
| Reparación | 25 % vida, máximo 2 usos | Balance inicial |
| Fabricación del kit | 10 s | Balance inicial |
| Participantes | Hasta 6, modalidades exactas 2/4/6 | Regla acordada |
| Código público de sala | 8 caracteres hexadecimales | Regla acordada; contrato UI por alinear |
| Nombre local | 2–15 caracteres | [Decisión aprobada](DECISIONES.md#nombre-visible) |

---

## Anexo B. Glosario

| Término | Definición |
| --- | --- |
| **Partida** | Enfrentamiento terminado al destruir todos los barcos de un equipo. |
| **Sala / lobby** | Sesión privada que reúne a participantes entre partidas. |
| **Host** | Anfitrión con autoridad de red central para reglas y transiciones. |
| **Client** | Participante conectado cuya UI solicita acciones a la autoridad. |
| **Código de sala** | Identificador corto autogenerado para localizar una sesión; no es credencial segura. |
| **Código personalizado técnico** | Identificador que el panel de pruebas permite asignar para escenarios controlados, sin ofrecerlo al jugador. |
| **Carga del dron** | Material aún no entregado al barco y que puede perderse. |
| **Consumible** | Munición/defensa fabricable que se agota al usarla. |
| **Cola de fabricación** | Recetas aprobadas que se procesan de forma secuencial. |
| **Fijación** | Mantener un objetivo en la mira para habilitar misil guiado. |
| **Autoridad de estado** | Instancia de simulación que admite y replica cambios válidos. |
| **Vertical slice** | Versión pequeña e integrada que demuestra el núcleo del juego. |

---

## Anexo C. Documentos relacionados y fuentes

### Archivos del proyecto

- `AGENTS.md`: normas de desarrollo y colaboración.
- `docs/TASKS.md`: ejecución, evidencias y criterios de cierre; no sustituir por este GDD.
- `docs/DECISIONES.md`: acuerdos y cambios de producto.
- `docs/ART_DIRECTION.md`: reglas de arte y dirección visual.
- `docs/UI_ASSET_SPEC.md`: contrato visual, recursos y arquitectura de frontend.
- `docs/Mockups/Frontend/`: mockups aprobados; `04_ModalUnirse.png` para unión con código.
- `Assets/01_Scripts/Networking/PrivateSessionController.cs`: implementación actual de sesión, a verificar en repositorio.
- `Assets/01_Scripts/UI/Frontend/`: vistas, presentación y navegación de interfaz.
- `Assets/02_Prefabs/UI/Frontend/JoinRoomModal.prefab`: prefab del modal.

### Referencias técnicas (orientativas)

- Photon Fusion 2 — [Connection and Matchmaking](https://doc.photonengine.com/fusion/v2/manual/connection-and-matchmaking/matchmaking).
- Photon Fusion 2 — [NetworkBehaviour](https://doc.photonengine.com/fusion/v2/manual/network-behaviour).
- Photon Fusion 2 — [NetworkObject](https://doc.photonengine.com/fusion/v2/manual/network-object).
- Photon Fusion — [TickTimer](https://doc.photonengine.com/fusion/2-shared/manual/advanced/ticktimer).
- Unity 6 — [ScriptableObject](https://docs.unity3d.com/6000.1/Documentation/Manual/class-ScriptableObject.html).

La versión 0.2 se basa en el GDD 0.1 aportado y en decisiones de producto y reportes de pruebas compartidos hasta el **23 de noviembre de 2026**. Las rutas locales de Windows y el estado exacto del último commit deben confirmarse en el repositorio; no se han inspeccionado desde esta entrega.

---

## Anexo D. Registro de revisión y trazabilidad

| Versión | Fecha | Motivo | Revisión |
| --- | --- | --- | --- |
| 0.1 | 2026-10-29 | Diseño inicial de combate naval táctico | Documento original conservado |
| 0.2 | 2026-11-23 | Nombre AquaVex, producto multijugador definido, UI y mockups aprobados, códigos autogenerados, lobby/mapa, arquitectura y estado de pruebas | Consolidación de decisiones sin declarar cerrados pendientes |

### Criterios de sincronización tras incorporar esta versión

- Registrar en `docs/DECISIONES.md` la regla pública de **8 hex autogenerados** y la excepción del panel técnico.
- Mantener en `docs/TASKS.md` la diferencia entre validación actual de **4–12 alfanuméricos** y contrato final público. No cerrar `AV-01-13` solo por actualizar documentación.
- No cambiar código, prefabs, escenas o Fusion por el simple hecho de colocar el GDD; la implementación debe planificarse y verificarse aparte.
- Conservar el GDD original v0.1 como antecedente histórico; usar **v0.2** como referencia de diseño más reciente.
