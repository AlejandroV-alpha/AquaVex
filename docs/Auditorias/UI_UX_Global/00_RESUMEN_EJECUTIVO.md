# Auditoría UI/UX global de AquaVex

**Pendiente de revisión y aprobación.** Base dev, commit `72353c2`, Unity 6000.5.6f1, uGUI 2.5.0, Input System 1.20.0 y URP 17.5.0. Auditoría ejecutada directamente, sin subagentes.

La identidad visual ya es reconocible. El mayor beneficio proviene de corregir la semántica de Copiar código y compartir las geometrías que ya funcionan: cierre, cancelación, advertencia y apagado. La normalización de efectos puede hacerse después mediante perfiles locales.

- [Inventario visual y evidencias](01_INVENTARIO_VISUAL.md)
- [Iconografía y criterios A–F](02_AUDITORIA_ICONOGRAFIA.md)
- [Botones, placas y dependencias](03_AUDITORIA_BOTONES_Y_PANELES.md)
- [Tipografía, color e iluminación](04_TIPOGRAFIA_COLOR_E_ILUMINACION.md)
- [Interacción y accesibilidad](05_AUDITORIA_INTERACCION.md)
- [Matriz de recursos](06_RECURSOS_POR_GENERAR.md)
- [Sistema propuesto](07_SISTEMA_VISUAL_PROPUESTO.md)
- [Plan y regresión](08_PLAN_DE_IMPLEMENTACION.md)
- [Matriz maestra](09_MATRIZ_DE_HALLAZGOS.md)
- [Referencias serializadas](10_REFERENCIAS_SERIALIZADAS.md) y [catálogo de iconos](11_ICONOS_SERIALIZADOS.md)

Se contrastaron [inicio](../../00_INICIO.md), [GDD](../../GDD_AquaVex_v0.2.md), [decisiones](../../DECISIONES.md), [tareas](../../TASKS.md), [especificación](../../UI_ASSET_SPEC.md) y [dirección artística](../../ART_DIRECTION.md). El índice conserva el punto de control 22b4f1d. Git ya registra el commit 23. El cierre técnico de ese commit y la aprobación visual o funcional de todo el flujo son comprobaciones separadas. El inventario registra 71 instancias directas y 39 combinaciones únicas de perfil y fuente. Los overrides y la sustitución dinámica amplían esas cifras. El conteo no representa 71 iconos distintos.

Se usaron using-unity y create-ui para inspección uGUI y Game View, ux-review para semántica y estados, asset-audit para rastrear recursos y guids, y qa-plan para separar evidencia visual, estructura y pruebas de comportamiento.

## Validación global 2.6.5

La [matriz de aceptación de 2.6.5](12_VALIDACION_GLOBAL_FRONTEND.md) consolida los resultados visuales, funcionales y técnicos sobre la base 4f006b7. La revisión visual externa fue aprobada y las dos pruebas nativas pendientes se completaron. La auditoría global queda cerrada. La integración pública del lobby se sigue en 2.7.
