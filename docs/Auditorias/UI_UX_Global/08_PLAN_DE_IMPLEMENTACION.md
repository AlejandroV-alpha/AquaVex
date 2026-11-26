# Plan incremental

| Fase | Objetivo y componentes | Dependencia | Riesgo | Esfuerzo | Aceptación y evidencia |
| --- | --- | --- | --- | --- | --- |
| 1. Aprobar semántica | Decidir copiar, salida individual y conexión | Revisión de recortes | Bajo | Bajo | Decisión explícita por concepto y muestras nativas |
| 2. Iconos | Adoptar X, cancelación y apagado existentes. Prototipar copiar en geometría | 1 | Bajo–medio | Bajo | Iconos reconocibles con y sin rótulo; mismo raycast y acción |
| 3. Botones | Compartir perfiles de confirmación y navegación donde rindan beneficio | 2 | Medio | Medio | Capturas de los seis estados; no variar hitbox, foco ni tamaño contextual |
| 4. Placas | Compartir recorte, borde y reflexión donde el perímetro coincida | 3 | Medio | Medio | Marcos continuos y decoración acotada. Capturas diferenciales por modal |
| 5. Tokens | Centralizar equivalencias comprobadas de color, fuente y halo | 3–4 | Medio | Medio | Contraste local medido y texto sin corte |
| 6. Regresión | Bootstrap, frontend, 1v1/2v2/3v3, Host y Client, errores y foco | 2–5 | Medio | Medio | Ambas resoluciones, evidencia natural y de sesión real, pruebas EditMode y build Windows |

Indispensable para esta propuesta: resolver Copiar código y preservar la lectura de los estados. Ajustes de halos, puerta de salida, rediseño de ancla y convergencia total de botones son opcionales. No iniciar una migración masiva de widgets. Desplegar cada cambio por pantalla y cotejar el resto antes de compartirlo.

La [validación 2.6.4](05_AUDITORIA_INTERACCION.md#validación-de-interacción-264) registra los casos reproducidos de movimiento y envío procesados por dos rutas y la diferenciación visual de foco. Las rutas especializadas se conservan. La validación integral con cuatro y seis participantes se sigue en AV-06-14.

La fase de regresión visual y funcional se registra en la [validación global 2.6.5](12_VALIDACION_GLOBAL_FRONTEND.md). La activación pública y las sesiones reales de cuatro y seis participantes se mantienen en 2.7.

Cierre de 2.6.5. La revisión visual externa fue aprobada y las pruebas nativas F21 y F22 quedaron verificadas. [Resultados](12_VALIDACION_GLOBAL_FRONTEND.md#resumen-final).
