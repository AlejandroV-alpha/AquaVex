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

Punto de control en Git, rama `dev`: `b437f8a — 19 feat: enforce authoritative multiplayer lobby rules`. El avance posterior de la etapa funcional del lobby y su evidencia figuran en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional).

Photon Fusion 2.1.4 Stable, build 2500, en Host/Client. La evidencia previa de MPPM en TASKS registra sala privada por código, ingreso y reconexión de Client, lobby temporal sincronizado e inicio 1 vs 1 condicionado por equipos y disponibilidad. Host y Client cargaron NavalArena con un barco por jugador e Input Authority individual. Volvieron a la misma sala, limpiaron los barcos y jugaron una segunda ronda con el mismo NetworkRunner. La salida voluntaria de Client conserva la sala. La salida del Host cierra la sesión y devuelve al cliente a Frontend.

El flujo público de creación y unión por código y los Ajustes locales tienen evidencia en Play Mode y Windows x64. En procesos Windows separados se verificaron nombres automáticos y personalizados, replicación por PlayerRef, nombres duplicados, incorporación tardía, salida y reconexión. El lobby actual los presenta en el panel temporal IMGUI. La admisión del lobby aplica cupos efectivos de 2, 4 y 6, con reservas de incorporación controladas por el Host. NavalArena sigue fija. La aprobación de los diez mockups cubre el diseño previo a partida. La aprobación visual de la implementación está registrada para el menú principal.

## Próximos objetivos y decisiones pendientes

Las etapas 2.2 a 2.2.7 aportan la composición visual, los tres recursos gráficos definitivos y el pulido de escala, jerarquía y legibilidad. Los cuatro estados cuentan con capturas a dos resoluciones desde la previsualización exclusiva del Editor. La composición general, los recursos, la cabecera, los paneles de equipos, el mapa y la geometría de los botones están aprobados. La especificación 2.2.7 ajusta la geometría, la escala y la distribución actualizadas. Queda para aprobación externa con [medidas y evidencias](UI_ASSET_SPEC.md#fidelidad-visual-del-lobby-etapa-227). La integración pública de la vista en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional) requiere aprobación antes de iniciar la etapa 2.3. El selector de modalidad y la confirmación de salida por rol quedan para etapas posteriores. Siguen pendientes los estados definitivos de conexión y carga, la separación de IMGUI y la validación integral en MPPM (AV-01-15 a AV-01-17). AV-01-13 sigue abierta, con evidencia del flujo público y de Ajustes. Las partidas completas 2v2/3v3 se validan en AV-06-14. La pérdida abrupta del Host se verificó en procesos Windows x64. La carga incompleta y la cobertura de desconexión en MPPM requieren pruebas propias. El sorteo necesita un catálogo jugable y validación con más de un mapa. El redimensionado de ventana y los casos de abandono durante combate siguen abiertos según el [GDD §16](GDD_AquaVex_v0.2.md#16-riesgos-decisiones-abiertas-y-control-de-alcance).
