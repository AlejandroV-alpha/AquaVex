# AQUAVEX

## Documento de Diseño de Juego (GDD)

- **Género:** combate naval táctico 3D multijugador PvP
- **Versión:** 0.2 — consolidación de decisiones (revisión de lobby e identidad)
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
| Autoridad | Photon Fusion Host/Client; Host como autoridad central de la partida; sin migración de anfitrión |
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
7. Los nombres de jugador son locales, sin cuentas, de **2 a 15 caracteres**; se generan automáticamente si falta un nombre válido, se persisten con `PlayerPrefs` y se replican a la sesión.
8. La interfaz distingue **Equipo A azul** y **Equipo B naranja**. El Host se identifica visualmente con una **corona**, no con una etiqueta redundante «Host».
9. Existen **diez mockups de referencia aprobados**: menú principal, cuatro estados del lobby, ajustes, unión con código, selección de modalidad y dos variantes del modal de salida. Se reutilizan tres fondos base; los modales oscurecen su pantalla de origen.
10. Se separa el progreso técnico comprobado de lo que aún falta: las pruebas de identidad y conexión no acreditan combate, victoria, resultados definitivos ni todas las variantes 3 vs. 3.
11. El lobby aplica capacidad efectiva según modalidad (2/4/6), selección manual de equipo, disponibilidad individual y permisos exclusivos del anfitrión; no expulsa ni reasigna jugadores al cambiar modalidad.
12. **No habrá migración de Host.** Su salida cierra la sala para todos; la salida del Client solo afecta su participación.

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

**Acordado:** no habrá cuentas, registro, perfiles en línea ni autenticación de usuario. Desde `Bootstrap` se recupera el nombre válido guardado en `PlayerPrefs`. Si falta o es inválido, se genera una vez y persiste un nombre como `Jugador-4821`. No se exige personalizarlo para jugar. El nombre visible tiene **2 a 15 caracteres**, según la [decisión aprobada](DECISIONES.md#nombre-visible).

- Ajustes muestra el nombre confirmado como texto editable, no como placeholder; el contador `actual/15` se actualiza al escribir. Guardar confirma el nombre; salir sin guardar descarta el borrador. Se bloquea el carácter 16 y se rechaza íntegramente un pegado excesivo, conservando el valor anterior.
- En la sesión, `LobbyMember.DisplayName` se replica asociado al `PlayerRef` de cada participante. Los nombres duplicados están permitidos; el nombre no es un identificador único. El Host registra su identidad y valida los nombres enviados por los clientes mediante RPC fiable y `RpcInfo.Source`. Se muestra un nombre provisional válido mientras se confirma el dato.
- Ajustes solo se abre fuera de la sesión; el nombre confirmado se usa en la siguiente incorporación. El mismo nombre se mostrará en el lobby definitivo y sobre el barco correspondiente durante el combate; la etiqueta del barco sigue pendiente.

**Evidencia reportada:** persistencia, edición, límites y navegación probados en Windows x64; replicación comprobada en tres procesos, incluyendo incorporación tardía, duplicados, rechazo de nombres inválidos, desconexión y reconexión. No equivale a tener el lobby visual ni las etiquetas de barcos implementados.

### 03.3 Creación normal de sala

1. En el menú, seleccionar **Crear sala privada**.
2. El sistema genera automáticamente un código legible de **8 caracteres hexadecimales** (`0–9` y `A–F`) para la sesión. Ejemplo de formato real: `FC966CCF`.
3. El sistema crea la sesión privada por medio de Photon Fusion, bajo autoridad Host, con capacidad técnica máxima de **6 participantes**, admisión efectiva según modalidad (2/4/6, incluido el Host) y sin aparecer en listados públicos (`IsVisible = false`).
4. Una vez confirmada la creación, mostrar el código para que el anfitrión lo comparta y acceder al lobby.
5. Si el código ya estuviera ocupado, el sistema debe evitar una sala ambigua: reintentar generación o informar un fallo. La prueba controlada de colisión, reintento y agotamiento está registrada en [TASKS.md](TASKS.md#experiencia-de-usuario--frontend-profesional).

**No se ofrece al jugador un campo para elegir un código propio.** Compartir un código permite buscar la sesión, pero no constituye una contraseña fuerte ni reemplaza controles de red.

### 03.4 Unión normal a una sala

1. Elegir **Unirse con código**.
2. Escribir el código recibido; el texto mostrado debe conservar lo introducido por el usuario.
3. Para la búsqueda, el sistema puede ignorar espacios en extremos y normalizar internamente letras a mayúsculas, sin reescribir lo visible.
4. El contrato público debe validar la forma generada: tras normalización, **exactamente 8 caracteres hexadecimales**. Si no coincide, mostrar error de formato sin iniciar una solicitud de conexión.
5. Si el formato es correcto, intentar la unión y distinguir **sala inexistente**, **sala llena/inaccesible** y **error de conexión** cuando exista información suficiente para hacerlo.
6. Evitar intentos simultáneos, permitir corregir el campo y mantener navegación por teclado/ratón, foco y mensajes sin mover los botones.

**Antecedente de implementación:** se informó que el servicio acepta **4–12 caracteres alfanuméricos** y se probó la unión usando `NAVAL7` (Host desde panel de pruebas, Client desde ejecutable). Esa compatibilidad demuestra funcionamiento de la infraestructura, **no cambia el contrato público aprobado**. El formulario normal y las rutas de depuración deben distinguirse para que el panel técnico no dicte reglas del producto. La validación pública y la prueba posterior de `NAVAL7` como código exclusivo del panel técnico están documentadas en [TASKS.md](TASKS.md#experiencia-de-usuario--frontend-profesional).

**Nota sobre los mockups:** los códigos de muestra no sustituyen el contrato público. `FC966CCF` ilustra un formato válido de ocho hexadecimales; `7F3K9D`, presente en referencias anteriores, no es válido. Usar códigos reales en pruebas funcionales.

### 03.5 Herramientas internas de desarrollo

El panel de pruebas puede permitir al Host crear una sesión con código personalizado de **4 a 12 letras o números** para depuración y automatización manual. Es una capacidad **exclusivamente técnica** y no aparecerá como opción normal del menú ni impondrá sus reglas sobre la generación pública. Separar la puerta de entrada pública de las utilidades de pruebas, manteniendo la capacidad de probar escenarios controlados.

### 03.6 Lobby, modalidad, equipos e inicio

**Reglas de diseño vigentes; consolidación técnica y UI definitiva pendientes de verificación.** Un único lobby adaptable a modalidad y rol, sin prefabs independientes por estado.

| Modalidad | Capacidad total (incluye Host) | Equipo A | Equipo B |
| --- | ---: | ---: | ---: |
| 1 vs. 1 | 2 | 1 | 1 |
| 2 vs. 2 | 4 | 2 | 2 |
| 3 vs. 3 | 6 | 3 | 3 |

**Admisión y modalidad**

- El Host valida la capacidad efectiva, incluidas incorporaciones admitidas todavía pendientes de membresía; impedir sobreocupación por solicitudes simultáneas.
- Solo el Host puede cambiar la modalidad durante el lobby. Puede ampliarla; no puede reducirla si el total de jugadores o la ocupación de algún equipo excede la nueva capacidad, considerando conexiones pendientes.
- Las opciones incompatibles se deshabilitan y explican en el modal; el Host valida de nuevo al aplicar. Cancelar, cerrar o seleccionar el modo actual no altera el estado. Un cambio efectivo reinicia Listo para todos. No expulsar ni reasignar automáticamente.

**Equipos y disponibilidad**

- La selección de equipo es manual, también para el Host. Quien aún no seleccionó permanece Sin equipo (`Team == 0`). La vista permite identificar a todos los participantes sin equipo, hasta seis, sin solapamientos.
- Cada jugador solo solicita cambios sobre su propia entrada. El Host comprueba remitente, fase y capacidad. Cambiar efectivamente de equipo reinicia el estado Listo del jugador; solicitar su equipo actual o una opción inválida no altera su estado.
- Todos, incluido el Host, pueden alternar «Estoy listo» y «Cancelar listo». Sin equipo no se puede marcar Listo; el botón se deshabilita. El estado individual es Listo/No listo.

**Inicio y transición**

- Solo el Host puede iniciar, con fase de lobby válida, cupos exactos de la modalidad, todos los participantes activos representados, sin incorporaciones pendientes incompatibles, equipos completos y todos Listo. Revalidar en el Host al iniciar y evitar dobles transiciones.
- El Client no dispone de «Cambiar modo» ni «Iniciar partida». Cuando todos estén listos, muestra «Esperando al anfitrión» como información, no como botón.
- El Host elige el mapa aleatoriamente entre los mapas jugables y sincroniza el resultado antes de cargar. Mientras solo exista `NavalArena`, mostrar «Mapa: Arena Naval»; al disponer de más mapas, usar «Mapa: Aleatorio». No hay selector manual.
- Durante la carga y la partida se bloquean cambios incompatibles de modalidad, equipo y disponibilidad. Tras el resultado se vuelve al lobby de la misma sala, con disponibilidad reiniciada.

**Presentación:** código de sala real, modalidad, ocupación, nombres, equipo, disponibilidad y mapa. Equipo A azul y B naranja, diferenciados además por letras y formas. Corona exclusiva del Host, indicador «Tú» para el jugador local, retrato genérico y silueta naval estándar tintada por equipo. Mostrar cupos disponibles según la modalidad, y una franja de preparación con motivo real del bloqueo o confirmación de sala lista.

### 03.7 Salida, desconexiones y resultados

- **Client:** antes de salir del lobby, abrir confirmación «¿Seguro que quieres salir de la sala?» con descripción «Salirás de esta sala y volverás al menú principal.» y acciones Cancelar/Salir. Al confirmar, desconectar únicamente al cliente, liberar su cupo y regresar al menú. La sesión continúa con el Host.
- **Host:** antes de salir, abrir confirmación «¿Seguro que quieres cerrar la sala?» con descripción «Eres el anfitrión. Si sales, la sala se cerrará para todos los jugadores.» y acciones Cancelar/Cerrar sala. Al confirmar, finalizar la sesión y devolver a los clientes al menú con un mensaje comprensible.
- **No existe migración de Host**, ni voluntaria ni automática. Ante pérdida inesperada del anfitrión, finalizar la sesión y comunicar el motivo; no ofrecer continuidad ficticia.
- Cancelar, X y Escape cierran la confirmación sin desconectar, con restauración de foco. El foco inicial favorece Cancelar; prevenir confirmaciones repetidas. Los dos mockups usan un único modal reutilizable, con textos y acción adaptados al rol.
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
- La escena `NavalArena` existe dentro del flujo técnico actual; el segundo mapa sigue sujeto al avance del roadmap. Mientras sea el único mapa jugable, informar «Mapa: Arena Naval» en el lobby. Mostrar «Mapa: Aleatorio» cuando exista un catálogo de varias opciones realmente jugables. No asumir que ambos escenarios están terminados.

Verificar equidad de tiempo hasta recursos, aparición por bando, tamaño/rendimiento, visibilidad y hasta seis barcos con sus drones potenciales.

---

## 11. Interfaz, estados y experiencia de usuario

### 11.1 Principios de UX

Interfaz de videojuego naval táctico, no panel administrativo. Priorizar acciones visibles, jerarquía clara, lectura a distancia, navegación consistente, español y feedback fiable. La identidad ya definida no debe rediseñarse cada vez que se construye una nueva pantalla.

**Base técnica acordada:** uGUI + TextMeshPro; Input System y `InputSystemUIInputModule`, `CanvasScaler`, un `EventSystem` por instancia; navegación con ratón, Tab, Shift+Tab, Enter y Escape donde corresponda. No UI Toolkit, contenedores DI ni frameworks adicionales sin necesidad.

### 11.2 Pantallas, modales y estados

| Pantalla / estado | Datos y comportamiento |
| --- | --- |
| **Menú principal** | AquaVex, **Crear sala privada**, **Unirse con código**, **Ajustes** y **Salir**. Su diseño visual fue aprobado. |
| **Crear sala** | Progreso, código generado, confirmación o error; sin entrada pública de código personalizado. |
| **Unirse con código** | Título, descripción, campo, error reutilizable, **Cancelar** y **Unirse**; foco y teclado funcionales. |
| **Lobby** | Una pantalla dinámica por modalidad y rol; código real, ocupación, Sin equipo, nombres, corona, Tú, equipos, disponibilidad y estado de inicio. |
| **Selección de modalidad** | Solo Host; 1 vs. 1 / 2 vs. 2 / 3 vs. 3, incompatibles deshabilitadas, Aplicar/Cancelar/X; selección provisional hasta aplicar. |
| **Salida de sala** | Un modal con dos variantes según rol: Host cierra sala; Client sale. Cancelar/X/Escape sin desconectar. |
| **Ajustes** | Nombre confirmado editable (2–15 caracteres), contador dinámico, Guardar, volumen general y consulta de controles realmente existentes. |
| **Conexión / espera** | Mensajes claros, prevenir solicitudes repetidas, causas específicas; sin progreso inventado. |
| **Carga** | «Cargando mapa» / «Esperando participantes», indicador indeterminado. |
| **HUD barco** | Vida, arma, municiones, recarga, defensas, radar y objetivo. |
| **HUD dron** | Carga, alcance, materiales, recolección, retorno y cooldown. |
| **Tablet** | Inventario, recetas, costos y cola. |
| **Espectador** | Aliado observado, cambio de objetivo y estado de partida. |
| **Resultados** | Ganador real y datos básicos; retorno al mismo lobby. |

**Diez mockups vigentes**, bajo `docs/Mockups/Frontend/`. Son referencias de composición, no pantallas independientes ni sustitutos de las reglas funcionales.

| Referencia | Escenario |
| --- | --- |
| [01_MenuPrincipal.png](Mockups/Frontend/01_MenuPrincipal.png) | Menú principal |
| [02_LobbyIncompleto.png](Mockups/Frontend/02_LobbyIncompleto.png) | Sala incompleta, sin equipo y disponibilidad mixta |
| [02.1_LobbyInicial.png](Mockups/Frontend/02.1_LobbyInicial.png) | Host solo, sin equipo |
| [02.2_LobbyPreparado.png](Mockups/Frontend/02.2_LobbyPreparado.png) | Host, sala completa y todos Listo |
| [02.3_LobbyCliente.png](Mockups/Frontend/02.3_LobbyCliente.png) | Client, sala preparada y espera del anfitrión |
| [03_Ajustes.png](Mockups/Frontend/03_Ajustes.png) | Ajustes |
| [04_ModalUnirse.png](Mockups/Frontend/04_ModalUnirse.png) | Unión con código |
| [05_ModalModalidad.png](Mockups/Frontend/05_ModalModalidad.png) | Selector de modalidad sobre lobby |
| [06_ModalSalirSalaHost.png](Mockups/Frontend/06_ModalSalirSalaHost.png) | Confirmación de cierre de sala por Host |
| [06.1_ModalSalirSalaCliente.png](Mockups/Frontend/06.1_ModalSalirSalaCliente.png) | Confirmación de salida por Client |

El mockup general anterior fue sustituido por los cuatro estados del lobby. Usar tres fondos reutilizables (menú, ajustes y lobby), con oscurecimiento contextual detrás de los modales.

**Criterios funcionales por encima de muestras gráficas:** «Estoy listo» deshabilitado sin equipo y sustituido por «Cancelar listo» cuando corresponda; corona solo para el Host; Tú solo para el jugador local; controles exclusivos del Host ocultos al Client; Aplicar deshabilitado para la modalidad vigente o incompatible. La etiqueta «Conexión: Estable» es ilustrativa: usar «Conectado», «Sincronizando…» o «Desconectado» según datos reales; no simular medición de calidad. El mapa y el código deben corresponder al estado real. No corregir estas diferencias duplicando pantallas ni reinterpretando reglas.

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
- Describir bloqueos de inicio («Esperando jugadores», «Selecciona un equipo», «Hay jugadores sin equipo», «No todos están listos») y el estado «Todos los jugadores están listos» sin depender solo de color. Confirmar la copia del código real sin desplazar la interfaz.
- Ante cierre o pérdida del Host, informar a los clientes al regresar al menú; distinguirlo de la salida voluntaria propia y de un error de red cuando sea posible.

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
- El lobby definitivo reutiliza Canvas, EventSystem, recursos y navegación del frontend. Una pantalla y tarjetas de participante reutilizables para ambos equipos; un modal de modalidad y uno de salida adaptable al rol. Los presentadores leen el estado replicado existente (`NetworkSessionState.Members`, `LobbyMember`, `Host`, `TeamSize`); las acciones se validan en la autoridad, no en la vista. Representar los nombres como texto plano en TMP.

### 13.4 Autoridad multijugador

El Host valida **creación/estado de sala**, admisión por modalidad, identidad del remitente y nombre, equipos, disponibilidad, reglas de inicio, cambios de modalidad, mapa elegido, daños, inventarios, recursos, fabricación, eliminaciones y victoria. Los clientes **solicitan** acciones; no establecen resultados definitivos.

Usar `NetworkObject`/`NetworkBehaviour` y propiedades replicadas donde correspondan; RPC para eventos puntuales; temporizadores ligados a ticks para recargas, respawn y cooldown. Diferenciar configuración inmutable (ScriptableObjects) de estado vivo de red. Mantener un barco de red por jugador con la autoridad que corresponda al flujo Host/Client.

### 13.5 Integración comprobada / limitaciones

Se reportó prueba real de creación/unión pública con Host y Client, y pruebas de identidad local en tres ejecuciones Windows x64 desde Bootstrap. La sincronización de nombres fue probada en tres procesos Windows separados: nombre automático y personalizado, incorporación tardía, duplicados con distintos `PlayerRef`, validación autoritativa, salida y reconexión. Compilación, registros y `git diff --check` satisfactorios según los informes. El lobby profesional no fue objeto de esas pruebas visuales.

**MPPM Player 2:** existe antecedente de fallo de carga de `NetworkProjectConfigAsset`; su estado actual debe volver a comprobarse. No invalida las pruebas reales en procesos separados ni sustituye las futuras pruebas de seis jugadores y gameplay.

---

## 14. Alcance, fases y estado del proyecto

### Núcleo jugable / vertical slice

| Orden | Entrega verificable | Situación documental |
| --- | --- | --- |
| 01 | Salas privadas, Host/Client y conexión de 2 jugadores; un barco por jugador | Base de red y contrato público reportados probados; reglas completas de admisión y lobby pendientes |
| 02 | Navegación, cámara, cañón, vida sincronizada, eliminación y resultado real 1 vs. 1 | No dar por completado con una sala funcional |
| 03 | Dron, cambio de control, radio, recolección y entrega | Pendiente de evidencia de integración completa |
| 04 | Tablet, inventario y cola de fabricación | Pendiente de evidencia de integración completa |
| 05 | Cinco municiones especiales, tres defensas, colisiones, recursos avanzados y balance | Pendiente de evidencia de integración completa |
| 06 | Equipos 2 vs. 2 / 3 vs. 3, espectador, radar, victoria y retorno al lobby | UI/flujo planificados; resultado real pendiente |
| 07 | Segundo mapa, pulido, audio, voz, métricas y correcciones de red | Por desarrollar y verificar según `TASKS.md` |

### Estado del frontend al 23-11-2026 (según evidencias reportadas)

- **Menú principal y modal «Unirse con código»:** implementados y refinados; creación/unión pública con código de ocho hexadecimales reportada probada. La ruta técnica `NAVAL7` sigue siendo un antecedente separado.
- **Ajustes e identidad local:** implementados y validados en Windows x64 a 1920 × 1080 y 1366 × 768; nombre automático, persistencia, edición, contador, navegación y volumen.
- **Identidad de sesión:** replicación de nombres mediante `LobbyMember` verificada en tres procesos Windows separados. Etiquetas sobre barcos pendientes.
- **Lobby definitivo y modales:** diez referencias visuales vigentes; reglas adicionales de admisión, modalidad y disponibilidad identificadas para consolidar; UI profesional, modal de modalidad y modal de salida pendientes de implementación y pruebas propias.
- **`AV-01-13`:** permanece abierta hasta cierre explícito de criterios en `docs/TASKS.md`. No cerrar tareas por actualizar el documento.
- **Resultados reales, victoria y mapas restantes:** no declarados completados.
- **Trazabilidad Git:** commit 17 `ad74601` — `17 feat: implement player settings and multiplayer identity sync`, confirmado en rama `dev` según el registro aportado; publicación remota no confirmada. El siguiente commit previsto es 18, sujeto a revisión y autorización.

### Fuera de alcance inicial

Submarinos y combate subacuático; drones armados; intercambio de recursos; barcos de distintas clases; ventajas permanentes, cuentas, clasificación pública y matchmaking automático; daño modular avanzado; reanudar control de un dron abandonado; migración de Host (explícitamente descartada), avatares personalizables y selección de barcos.

---

## 15. Plan de pruebas, aceptación y balance

### 15.1 Pruebas mínimas del flujo privado

1. Crear sala desde interfaz pública y comprobar que el código se **autogenera** con **8 hex**.
2. Verificar que los participantes pueden compartir/introducir el código válido, también en minúsculas o con espacios en extremos sin modificar visualmente el texto.
3. Rechazar vacío, longitud incorrecta, caracteres fuera de `0–9/A–F` y códigos inexistentes con mensajes apropiados, sin iniciar conexión para errores de formato.
4. Repetir Host/Client en procesos Windows separados; verificar identidad automática/personalizada, duplicados, incorporación tardía, rechazo de nombre inválido y limpieza al desconectar/reconectar.
5. Verificar límites de 2/4/6 participantes, admisiones simultáneas, conexiones pendientes, recuperación de cupos y equipos llenos.
6. Probar ampliación/reducción compatible e incompatible de modalidad, reinicio de Listo, selección manual, cambio de equipo y ausencia de reasignación o expulsión automática.
7. Probar Listo/No listo para todos, rechazo sin equipo, inicio exclusivo del Host, condiciones exactas de inicio y ausencia de dobles transiciones.
8. Comprobar mapa real elegido por el Host, replicación y carga consistente; aleatoriedad cuando exista más de un mapa jugable.
9. Probar Cancelar/X/Escape, salida de Client, cierre/pérdida de Host sin migración, error de red y retorno al menú con información clara.
10. Aislar los códigos personalizados de pruebas de la creación pública, sin eliminar las herramientas útiles para depuración.
11. Verificar los cuatro estados del lobby y los dos roles a 1920 × 1080 y 1366 × 768: nombres de 15 caracteres, hasta seis sin equipo, cupos, estados deshabilitados, modales, copia de código, foco, Tab/Shift+Tab/Enter/Escape y ratón. Probar regreso al lobby y segunda partida sin duplicar Runner.
12. Distinguir pruebas automatizadas de pruebas reales de red y de revisión visual; conservar consola, registros y `git diff --check` limpios. No declarar 2v2/3v3 o UI definitiva validados sin evidencia específica.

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
| Alta | Contrato de códigos | Contrato público reportado probado; conservar separación del panel técnico y verificar regresiones/colisiones. |
| Alta | Inicio del lobby | Consolidar admisión efectiva, conexiones simultáneas, modalidad, equipos, disponibilidad e inicio autoritativo; verificar 1v1/2v2/3v3. |
| Alta | Resultado real y regreso | Implementar/verificar victoria por eliminación y retorno correcto a la misma sala. |
| Alta | Autoridad de recursos y crafting | Evitar recolección duplicada, doble consumo y fabricación inconsistente. |
| Alta | Salida del anfitrión | Sin migración: implementar/verificar cierre y notificación a clientes; definir consecuencias en combate. |
| Alta | Combate sin tiempo límite | Medir evasión, duración y riesgo de estrategias interminables. |
| Media | Balance dron/cañón | Validar impactos, tamaño, visibilidad y enfriamiento. |
| Media | Mapa aleatorio | Mostrar mapa real disponible; verificar selección aleatoria y sincronización al ampliar catálogo. |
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
| Código público de sala | 8 caracteres hexadecimales | Regla acordada; contrato público reportado probado |
| Nombre local | 2–15 caracteres, automático y persistente si falta | Implementado y probado según informes |
| Migración de Host | No | Regla acordada; salida del lobby por verificar |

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
- `docs/Mockups/Frontend/`: diez referencias vigentes enumeradas en §11.2; actualizar enlaces a los cuatro estados de lobby en los documentos relacionados.
- `Assets/01_Scripts/Networking/PrivateSessionController.cs`: implementación actual de sesión, a verificar en repositorio.
- `Assets/01_Scripts/UI/Frontend/`: vistas, presentación y navegación de interfaz.
- `Assets/02_Prefabs/UI/Frontend/JoinRoomModal.prefab`: prefab del modal.

### Referencias técnicas (orientativas)

- Photon Fusion 2 — [Connection and Matchmaking](https://doc.photonengine.com/fusion/v2/manual/connection-and-matchmaking/matchmaking).
- Photon Fusion 2 — [NetworkBehaviour](https://doc.photonengine.com/fusion/v2/manual/network-behaviour).
- Photon Fusion 2 — [NetworkObject](https://doc.photonengine.com/fusion/v2/manual/network-object).
- Photon Fusion — [TickTimer](https://doc.photonengine.com/fusion/2-shared/manual/advanced/ticktimer).
- Unity 6 — [ScriptableObject](https://docs.unity3d.com/6000.1/Documentation/Manual/class-ScriptableObject.html).

La versión 0.2 se basa en el GDD 0.1 aportado y en decisiones de producto y reportes de pruebas compartidos hasta el **23 de noviembre de 2026**. La revisión de lobby e identidad incorpora las decisiones, mockups y evidencias reportadas hasta el commit 17 (`ad74601`). No se ha inspeccionado directamente el repositorio local en esta revisión documental.

---

## Anexo D. Registro de revisión y trazabilidad

| Versión | Fecha | Motivo | Revisión |
| --- | --- | --- | --- |
| 0.1 | 2026-10-29 | Diseño inicial de combate naval táctico | Documento original conservado |
| 0.2 | 2026-11-23 | Nombre AquaVex, producto multijugador definido, UI y mockups aprobados, códigos autogenerados, lobby/mapa, arquitectura y estado de pruebas | Consolidación de decisiones sin declarar cerrados pendientes |
| 0.2 (revisión) | 2026-11-23 | Identidad validada, reglas de lobby, roles, capacidad, disponibilidad, salida sin migración y diez mockups | Sincronización Markdown/Word; lobby definitivo aún pendiente |

### Criterios de sincronización tras incorporar esta versión

- Sincronizar `docs/DECISIONES.md`, `docs/UI_ASSET_SPEC.md`, `docs/TASKS.md` y, si corresponde, `docs/ART_DIRECTION.md` con las reglas y diez referencias de esta revisión; actualizar enlaces obsoletos al mockup general del lobby y conservar la configuración de Obsidian.
- Mantener en `docs/TASKS.md` la separación entre contrato público de 8 hex y códigos técnicos de 4–12 alfanuméricos, además de la evidencia real de identidad y los pendientes del lobby. No cerrar `AV-01-13` solo por actualizar documentación.
- No cambiar código, prefabs, escenas o Fusion por el simple hecho de colocar el GDD; la implementación debe planificarse y verificarse aparte.
- Conservar el GDD original v0.1 como antecedente histórico; usar **v0.2** como referencia de diseño más reciente.
