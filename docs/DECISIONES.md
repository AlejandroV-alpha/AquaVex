# Decisiones aprobadas de AquaVex

Alcance aprobado: experiencia previa al inicio. La [dirección artística](ART_DIRECTION.md) define identidad, roles de color y tipografía visual. La [especificación UI](UI_ASSET_SPEC.md) detalla composición e integración. El [seguimiento](TASKS.md) registra implementación y pruebas.

| Referencia aprobada | Decisión |
| --- | --- |
| [Menú principal](Mockups/Frontend/01_MenuPrincipal.png) | AquaVex y «Combate naval táctico». Crear sala privada, Unirse con código, Ajustes y Salir. Opciones a la izquierda, acción principal cian y barco protagonista. |
| Lobby privado | Una pantalla dinámica. [Incompleto](Mockups/Frontend/02_LobbyIncompleto.png), [inicial](Mockups/Frontend/02.1_LobbyInicial.png), [preparado desde Host](Mockups/Frontend/02.2_LobbyPreparado.png) y [preparado desde Client](Mockups/Frontend/02.3_LobbyCliente.png). Mostrar el código real, el modo, la ocupación, los participantes y la preparación de la sala. |
| [Ajustes](Mockups/Frontend/03_Ajustes.png) | Tres secciones. Identidad con nombre visible ([2 a 15 caracteres](#nombre-visible)) y botón Guardar; audio con volumen general y porcentaje; y consulta de las asignaciones reales de controles. Nombre y volumen son preferencias locales. Incluye Volver al menú. |
| [Unirse con código](Mockups/Frontend/04_ModalUnirse.png) | Campo de código, Unirse, Cancelar y cerrar. Sala inexistente o código incorrecto se comunica dentro del modal sin cerrarlo. |
| [Seleccionar modalidad](Mockups/Frontend/05_ModalModalidad.png) | Solo el anfitrión cambia modalidad. Tarjetas 1 vs 1, 2 vs 2 y 3 vs 3 muestran respectivamente 1, 2 o 3 barcos por equipo y 2, 4 o 6 jugadores totales. Aplicar confirma una opción distinta y compatible con la ocupación. Las incompatibles se deshabilitan y explican. Cancelar o cerrar conserva la modalidad anterior. |
| Salida de sala | Un modal reutilizable. [Host](Mockups/Frontend/06_ModalSalirSalaHost.png) cierra la sala para todos. [Client](Mockups/Frontend/06.1_ModalSalirSalaCliente.png) solo abandona su plaza. Cancelar, X y Escape conservan la sesión y restauran el foco. |

El verde identifica éxito, conexión confirmada, disponibilidad y confirmación. El rojo indica error, peligro o acción destructiva. El texto funcional se presenta en español. El logotipo y emblema existentes se conservan.

## Reglas del lobby

- La capacidad efectiva, incluido el Host, es de 2/4/6 participantes para 1v1/2v2/3v3, con 1/2/3 por equipo. El Host valida la admisión considerando incorporaciones pendientes. Solo el Host cambia el modo durante el lobby. Una reducción incompatible con el total o los equipos no se aplica. Un cambio efectivo reinicia la disponibilidad de todos y conserva los equipos.
- Cada participante elige su propio equipo. Sin equipo no se puede marcar Listo. Un cambio efectivo de equipo reinicia el estado personal. Quien esté listo puede usar «Cancelar listo», incluido el Host. La corona identifica al Host y «Tú» al jugador local.
- Solo el Host inicia si se cumplen los cupos exactos, la distribución por equipo y la disponibilidad de todos, previa validación del estado de la sala. Mostrar el motivo real del bloqueo. Si la sala está lista, el Client ve «Esperando al anfitrión».
- El Host sortea y sincroniza el mapa al iniciar entre los mapas jugables del catálogo. Con solo NavalArena mostrar «Mapa: Arena Naval». Con varios mapas, mostrar «Mapa: Aleatorio» antes de elegir.
- La salida de Host termina la sesión y devuelve a los clientes al menú con un mensaje. La política también descarta la migración ante una pérdida inesperada. Consultar las reglas completas en el [GDD §§3.6–3.7](GDD_AquaVex_v0.2.md#036-lobby-modalidad-equipos-e-inicio) y la evidencia en [TASKS.md](TASKS.md).

## Tipografía del Frontend

- **Barlow Condensed ExtraBold Italic** para títulos y botones.
- **Barlow Semi Condensed Regular** para textos secundarios, nombres y descripciones.

Distribución del [proyecto Barlow](https://github.com/jpt/barlow/tree/dc2940e2e04ef4ec96c07e23e0f02aefbddd343b) bajo [SIL Open Font License 1.1](../Assets/03_Art/Fonts/Frontend/OFL.txt). La [especificación UI](UI_ASSET_SPEC.md) detalla su uso en TextMeshPro.

## Aprobación visual del menú principal

La implementación visual del menú principal está aprobada. La [referencia oficial](Mockups/Frontend/01_MenuPrincipal.png) rige su composición. El menú usa el [logotipo completo](../Assets/03_Art/UI/Logos/AquaVexLogo.png) y conserva el emblema independiente para otros usos. La aprobación cubre la presentación. Las acciones y la navegación funcional se siguen en [TASKS.md](TASKS.md).

## Códigos de salas privadas

El [GDD v0.2](GDD_AquaVex_v0.2.md) fija el contrato público de ocho hexadecimales autogenerados, validados tras normalizar. El panel técnico conserva los códigos manuales de 4 a 12 letras o números. Consultar [TASKS.md](TASKS.md) para el estado de separación y las pruebas.

## Nombre visible

El nombre visible debe tener entre **2 y 15 caracteres**, inclusive. Bootstrap recupera el nombre de PlayerPrefs o genera y persiste uno válido si falta o es inválido. Ajustes muestra el nombre confirmado y solo Guardar confirma cambios. La personalización es opcional y el borrador se descarta al salir sin guardar.

El nombre confirmado se replica en la entrada existente del lobby, indexada por `PlayerRef`. Se permiten nombres duplicados. El anfitrión valida la solicitud del remitente real y mantiene una alternativa visible mientras falte un nombre de sesión válido. Ajustes permanece fuera de una sesión activa, así que un cambio guardado se usa en la siguiente incorporación.
