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

La [iconografía de frontend](UI_ASSET_SPEC.md#iconografía-de-frontend-etapa-261) aplica la familia aprobada Híbrido naval equilibrado. La etapa 2.6.1.2 normaliza su composición interna y verifica el centrado de Arena Naval y la escala compartida del pie del lobby. Los [perfiles reutilizables](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-ópticos-del-frontend) y las [mediciones y capturas](Auditorias/UI_UX_Global/02_AUDITORIA_ICONOGRAFIA.md#normalización-óptica-2612) forman parte de la auditoría existente. La revisión visual sigue abierta.

Punto de control en Git, rama `dev`: `22b4f1d — 22 feat: implement multiplayer lobby mode selection modal`. La etapa 2.5 integra la confirmación de salida por rol en el lobby de desarrollo. El [pulido localizado de 2.5.1](UI_ASSET_SPEC.md#pulido-localizado-del-modal-de-salida-etapa-251) cuenta con capturas limpias de ambos roles en Windows y está pendiente de revisión externa. Los resultados y pendientes figuran en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional).

Photon Fusion 2.1.4 Stable, build 2500, en Host/Client. La evidencia previa de MPPM en TASKS registra sala privada por código, ingreso y reconexión de Client, lobby temporal sincronizado e inicio 1 vs 1 condicionado por equipos y disponibilidad. Host y Client cargaron NavalArena con un barco por jugador e Input Authority individual. Volvieron a la misma sala, limpiaron los barcos y jugaron una segunda ronda con el mismo NetworkRunner. La salida voluntaria de Client conserva la sala. La salida del Host cierra la sesión y devuelve al cliente a Frontend.

El flujo público de creación y unión por código y los Ajustes locales tienen evidencia en Play Mode y Windows x64. En procesos Windows separados se verificaron nombres automáticos y personalizados, replicación por PlayerRef, nombres duplicados, incorporación tardía, salida y reconexión. La ruta pública mantiene el panel temporal IMGUI. La admisión del lobby aplica cupos efectivos de 2, 4 y 6, con reservas de incorporación controladas por el Host. NavalArena sigue fija. La aprobación de los diez mockups cubre el diseño previo a partida. La aprobación visual de la implementación está registrada para el menú principal.

## Próximos objetivos y decisiones pendientes

La estabilización de la etapa 2.3.1 documenta la revisión de builds, el foco del lobby y la recuperación de las salas privadas. La selección regional de Photon para la unión por código requiere una decisión de despliegue. Consulte las pruebas completadas y los casos pendientes en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional).

La etapa 2.3 conserva el [diseño aprobado del commit 20](UI_ASSET_SPEC.md#fidelidad-visual-del-lobby-etapa-227). El lobby real se habilita en desarrollo con `-avLobbyUi`. El [selector de modalidad](UI_ASSET_SPEC.md#selector-de-modalidad-del-lobby-etapa-24) y la confirmación de salida están integrados en esa vista. La activación pública y la separación de IMGUI siguen pendientes, junto con los estados definitivos de conexión y carga y la validación integral en MPPM (AV-01-15 a AV-01-17). AV-01-13 sigue abierta, con evidencia del flujo público y de Ajustes. Las partidas completas 2v2/3v3 se validan en AV-06-14. La pérdida abrupta del Host se verificó en procesos Windows x64. La carga incompleta y la cobertura de desconexión en MPPM requieren pruebas propias. El sorteo necesita un catálogo jugable y validación con más de un mapa. El redimensionado de ventana y los casos de abandono durante combate siguen abiertos según el [GDD §16](GDD_AquaVex_v0.2.md#16-riesgos-decisiones-abiertas-y-control-de-alcance).
