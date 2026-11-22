# AquaVex

Bóveda compartida con Codex. Abrir `docs/` en Obsidian y la raíz del repositorio en Codex. Ambos trabajan sobre los mismos archivos.

- [Tareas y evidencia](TASKS.md) — única fuente de seguimiento.
- [Decisiones aprobadas y cinco mockups](DECISIONES.md)
- [Dirección artística y paleta](ART_DIRECTION.md)
- [Especificación UI y recursos](UI_ASSET_SPEC.md)
- [GDD v0.1](GDD_AquaVex_v0.1.docx) — mecánicas y alcance. Para el flujo previo a partida, aplicar las decisiones posteriores enlazadas arriba cuando el GDD difiera.
- [Reglas para Codex](../AGENTS.md) y [configuración del proyecto](../project.yaml) — fuera de la bóveda, accesibles desde el repositorio.
- [Guía del kit](CODEX-STUDIO.md)

## Estado real

Photon Fusion 2.1.4 Stable, build 2500, en Host/Client. La evidencia previa de MPPM en TASKS registra sala privada por código, ingreso y reconexión de Client, lobby temporal sincronizado e inicio 1 vs 1 condicionado por equipos y disponibilidad. Host y Client cargaron NavalArena con un barco por jugador e Input Authority individual. Volvieron a la misma sala, limpiaron los barcos y jugaron una segunda ronda con el mismo NetworkRunner. La salida voluntaria de Client conserva la sala. La salida del Host cierra la sesión y devuelve al cliente a Frontend.

El código actual conserva IMGUI, el estado replicado de sala y las transiciones de Fusion. NavalArena está fijada en el prototipo y el fin de ronda usa un control de prueba sin ganador. Esta revisión contrastó código, historial y evidencia previa, sin repetir MPPM. Los mockups representan diseño aprobado. La interfaz profesional, el sorteo de mapa, los resultados reales y la partida de combate completa siguen pendientes. La capacidad de seis no acredita pruebas de 2 vs 2 o 3 vs 3.

## Próximos objetivos y decisiones pendientes

Consultar [AV-01-12 a AV-01-17](TASKS.md#experiencia-de-usuario--frontend-profesional) para construir y validar el Frontend. Consultar AV-06-14 para modalidades mayores. Quedan por probar pérdida abrupta de conexión y recuperación ante carga incompleta. Pendientes de decisión: familia tipográfica y licencia, longitud definitiva del código, redimensionado de ventana PC y detalles de implementación de la selección aleatoria de mapas.
