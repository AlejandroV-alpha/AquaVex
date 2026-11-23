# Decisiones aprobadas de AquaVex

Alcance aprobado: experiencia previa al inicio. La [dirección artística](ART_DIRECTION.md) define identidad, roles de color y tipografía visual. La [especificación UI](UI_ASSET_SPEC.md) detalla composición e integración. El [seguimiento](TASKS.md) registra implementación y pruebas.

| Referencia aprobada | Decisión |
| --- | --- |
| [Menú principal](Mockups/Frontend/01_MenuPrincipal.png) | AquaVex y «Combate naval táctico». Crear sala privada, Unirse con código, Ajustes y Salir. Opciones a la izquierda, acción principal cian y barco protagonista. |
| [Lobby privado](Mockups/Frontend/02_Lobby.png) | Equipos manuales, A azul y B naranja. Mostrar código, modalidad, conexión, contadores, nombres, barco, corona del anfitrión y disponibilidad. Copiar código y salir. Todos pueden alternar Listo/No listo. Solo el anfitrión inicia con cupos llenos, equipos equilibrados y todos listos. Explicar qué falta. Mapa aleatorio al iniciar. |
| [Ajustes](Mockups/Frontend/03_Ajustes.png) | Nombre visible ([2 a 15 caracteres](#nombre-visible)), Guardar y persistencia local con PlayerPrefs, sin cuentas. Volumen general con porcentaje, Consultar controles sin inventar teclas, elección entre avance recto automático y estacionario al desplegar dron, y Volver al menú. |
| [Unirse con código](Mockups/Frontend/04_ModalUnirse.png) | Campo de código, Unirse, Cancelar y cerrar. Sala inexistente o código incorrecto se comunica dentro del modal sin cerrarlo. |
| [Seleccionar modalidad](Mockups/Frontend/05_ModalModalidad.png) | Solo el anfitrión cambia modalidad. Tarjetas 1 vs 1, 2 vs 2 y 3 vs 3 muestran respectivamente 1, 2 o 3 barcos por equipo y 2, 4 o 6 jugadores totales. Aplicar confirma. Cancelar o cerrar conserva la modalidad anterior. |

El verde identifica éxito, conexión estable, disponibilidad y confirmación. El rojo indica error, peligro o acción destructiva. El texto funcional se presenta en español. El logotipo y emblema existentes se conservan.

## Tipografía del Frontend

- **Barlow Condensed ExtraBold Italic** para títulos y botones.
- **Barlow Semi Condensed Regular** para textos secundarios, nombres y descripciones.

Distribución del [proyecto Barlow](https://github.com/jpt/barlow/tree/dc2940e2e04ef4ec96c07e23e0f02aefbddd343b) bajo [SIL Open Font License 1.1](../Assets/03_Art/Fonts/Frontend/OFL.txt). La [especificación UI](UI_ASSET_SPEC.md) detalla su uso en TextMeshPro.

## Aprobación visual del menú principal

La implementación visual del menú principal está aprobada. La [referencia oficial](Mockups/Frontend/01_MenuPrincipal.png) rige su composición. El menú usa el [logotipo completo](../Assets/03_Art/UI/Logos/AquaVexLogo.png) y conserva el emblema independiente para otros usos. La aprobación cubre la presentación. Las acciones y la navegación funcional se siguen en [TASKS.md](TASKS.md).

## Códigos de salas privadas

El [GDD v0.2](GDD_AquaVex_v0.2.md) fija el contrato público de ocho hexadecimales autogenerados, validados tras normalizar. El panel técnico conserva los códigos manuales de 4 a 12 letras o números. Consultar [TASKS.md](TASKS.md) para el estado de separación y las pruebas.

## Nombre visible

El nombre visible debe tener entre **2 y 15 caracteres**, inclusive. Se conserva localmente con PlayerPrefs y se comparte en la sesión según el GDD.
