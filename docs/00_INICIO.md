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

La [iconografía de frontend](UI_ASSET_SPEC.md#iconografía-de-frontend-etapa-261) aplica la familia Híbrido naval equilibrado, aprobada en el commit 24. La etapa 2.6.2.1 comparte el acabado de Cancelar en Modalidad y Salida y alinea Guardar, Consultar controles y ambos retornos con sus familias. Los [perfiles de botón](Auditorias/UI_UX_Global/07_SISTEMA_VISUAL_PROPUESTO.md#perfiles-de-botón) documentan las medidas y excepciones.

La [validación global 2.6.5](Auditorias/UI_UX_Global/12_VALIDACION_GLOBAL_FRONTEND.md) se apoyó en `4f006b7` y registra las dos resoluciones, los casos de persistencia, la prevención de solicitudes duplicadas y la regresión Host/Client. La revisión visual externa fue aprobada y se completaron las dos pruebas nativas pendientes. La base del cierre de 2.7.3 es `26fa5ee` en `dev`.

Photon Fusion 2.1.4 Stable, build 2500, en Host/Client. La evidencia previa de MPPM en TASKS registra sala privada por código, ingreso y reconexión de Client, lobby temporal sincronizado e inicio 1 vs 1 condicionado por equipos y disponibilidad. Host y Client cargaron NavalArena con un barco por jugador e Input Authority individual. Volvieron a la misma sala, limpiaron los barcos y jugaron una segunda ronda con el mismo NetworkRunner. La salida voluntaria de Client conserva la sala. La salida del Host cierra la sesión y devuelve al cliente a Frontend.

El flujo público de creación y unión por código y los Ajustes locales tienen evidencia en Play Mode y Windows x64. En procesos Windows separados se verificaron nombres automáticos y personalizados, replicación por PlayerRef, nombres duplicados, incorporación tardía, salida y reconexión. Desde 2.7.2, LobbyScreen es la interfaz pública e integra el [selector de modalidad](UI_ASSET_SPEC.md#selector-de-modalidad-del-lobby-etapa-24) y la confirmación de salida. IMGUI se reserva para Editor y Development. La admisión aplica cupos efectivos de 2, 4 y 6, con reservas controladas por el Host. NavalArena sigue fija.

La [etapa 2.7.3](UI_ASSET_SPEC.md#estados-de-conexión-y-transición--273) y AV-01-15 se cerraron tras la revisión externa técnica y visual favorable de las tres entregas. La matriz consolidada suma 27/27 casos y EditMode 55/55 pruebas. Se verificaron QuickRejoin, la interrupción durante carga local, el retorno técnico con la misma sesión y el aviso que corresponde al rechazo confirmado en CT-06.

La fase inicial quedó validada hasta NavalArena y la aparición de un barco provisional por PlayerRef a partir de `5c0b5d7`. Las pruebas reales Development se repitieron en 1v1, 2v2 y 3v3, con retorno técnico, segunda ronda y limpieza. Production verificó el ciclo 1v1 y el aislamiento de IMGUI. Consultar `AquaVex_Cierre_Fase_Inicial/Informe.md`. La revisión externa queda pendiente.

## Próximos objetivos y decisiones pendientes

La estabilización de la etapa 2.3.1 documenta la revisión de builds, el foco del lobby y la recuperación de las salas privadas. La selección regional de Photon para la unión por código requiere una decisión de despliegue. Consulte las pruebas completadas y los casos pendientes en [AV-01-14](TASKS.md#experiencia-de-usuario--frontend-profesional).

La [etapa 2.7.4](TASKS.md) validó en Development Windows x64 el ciclo técnico de 2v2 y 3v3 con cuatro y seis conexiones reales, dos rondas y regreso a la misma sala por QA. Ambas modalidades también alcanzaron NavalArena en Production por el flujo público. La aprobación externa y los casos pendientes se registran en la matriz externa `AquaVex_Revision_2.7.4/Matriz.md`. La validación integral en MPPM, incluida la cobertura de carga y desconexión en ese entorno, sigue pendiente en AV-01-17. Las partidas completas 2v2/3v3 se validan en AV-06-14. El sorteo necesita un catálogo jugable y validación con más de un mapa. El redimensionado de ventana y los casos de abandono durante combate siguen abiertos según el [GDD §16](GDD_AquaVex_v0.2.md#16-riesgos-decisiones-abiertas-y-control-de-alcance).
