# AquaVex

Bóveda compartida con Codex. Abrir `docs/` en Obsidian y la raíz del repositorio en Codex. Ambos trabajan sobre los mismos archivos.

- [Tareas y evidencia](TASKS.md) — única fuente de seguimiento.
- [Decisiones aprobadas y diez mockups](DECISIONES.md) — registro de acuerdos y cambios.
- [Dirección artística y paleta](ART_DIRECTION.md)
- [Especificación UI y recursos](UI_ASSET_SPEC.md)
- [GDD v0.2](GDD_AquaVex_v0.2.md) — especificación principal de diseño, mecánicas y alcance. [Versión Word](GDD_AquaVex_v0.2.docx) y [respaldo histórico v0.1](archivo/GDD_AquaVex_v0.1.docx).
- [Reglas para Codex](../AGENTS.md) y [configuración del proyecto](../project.yaml) — fuera de la bóveda, accesibles desde el repositorio.
- [Guía del kit](CODEX-STUDIO.md)

## Estado real

La [iconografía de frontend](UI_ASSET_SPEC.md#iconografía-de-frontend-etapa-261) aplica la familia Híbrido naval equilibrado, aprobada en el commit 24. La etapa 2.6.2.1 comparte el acabado de Cancelar en Modalidad y Salida y alinea Guardar, Consultar controles y ambos retornos con sus familias. Los [perfiles de botón](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-botón) documentan las medidas y excepciones. La revisión visual de esta etapa sigue abierta.

El punto de control en la rama `dev` es `b03b6de — 25 feat: standardize frontend button styles and visual profiles`. La etapa 2.6.2.2 organiza la consulta de controles y separa las marcas del título y el error de Unirse. Los [perfiles de paneles](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-paneles-y-placas) detallan la reutilización y las excepciones. El lobby de desarrollo conserva la selección de modalidad y la confirmación de salida por rol. Los resultados y pendientes figuran en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional).

Photon Fusion 2.1.4 Stable, build 2500, en Host/Client. La evidencia previa de MPPM en TASKS registra sala privada por código, ingreso y reconexión de Client, lobby temporal sincronizado e inicio 1 vs 1 condicionado por equipos y disponibilidad. Host y Client cargaron NavalArena con un barco por jugador e Input Authority individual. Volvieron a la misma sala, limpiaron los barcos y jugaron una segunda ronda con el mismo NetworkRunner. La salida voluntaria de Client conserva la sala. La salida del Host cierra la sesión y devuelve al cliente a Frontend.

El flujo público de creación y unión por código y los Ajustes locales tienen evidencia en Play Mode y Windows x64. En procesos Windows separados se verificaron nombres automáticos y personalizados, replicación por PlayerRef, nombres duplicados, incorporación tardía, salida y reconexión. La ruta pública mantiene el panel temporal IMGUI. La admisión del lobby aplica cupos efectivos de 2, 4 y 6, con reservas de incorporación controladas por el Host. NavalArena sigue fija. La aprobación de los diez mockups cubre el diseño previo a partida. La aprobación visual de la implementación está registrada para el menú principal.

## Próximos objetivos y decisiones pendientes

La estabilización de la etapa 2.3.1 documenta la revisión de builds, el foco del lobby y la recuperación de las salas privadas. La selección regional de Photon para la unión por código requiere una decisión de despliegue. Consulte las pruebas completadas y los casos pendientes en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional).

La etapa 2.3 conserva el [diseño aprobado del commit 20](UI_ASSET_SPEC.md#fidelidad-visual-del-lobby-etapa-227). El lobby real se habilita en desarrollo con `-avLobbyUi`. El [selector de modalidad](UI_ASSET_SPEC.md#selector-de-modalidad-del-lobby-etapa-24) y la confirmación de salida están integrados en esa vista. La activación pública y la separación de IMGUI siguen pendientes, junto con los estados definitivos de conexión y carga y la validación integral en MPPM (AV-01-15 a AV-01-17). AV-01-13 sigue abierta, con evidencia del flujo público y de Ajustes. Las partidas completas 2v2/3v3 se validan en AV-06-14. La pérdida abrupta del Host se verificó en procesos Windows x64. La carga incompleta y la cobertura de desconexión en MPPM requieren pruebas propias. El sorteo necesita un catálogo jugable y validación con más de un mapa. El redimensionado de ventana y los casos de abandono durante combate siguen abiertos según el [GDD §16](GDD_AquaVex_v0.2.md#16-riesgos-decisiones-abiertas-y-control-de-alcance).
