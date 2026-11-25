# Matriz de recursos

| ID | Nombre del recurso | Concepto | Problema actual | Pantallas afectadas | Tipo | Tamaño maestro | Formato | Tintado | Prioridad | Justificación |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| REC-001 | CopyCodeIcon | Portapapeles / duplicar código | Eslabones indican enlace | Lobby | Vector geométrico o malla | 24 × 24 unidades | SVG maestro o perfil C# | Blanco → color contextual | Alta | Dos hojas, una desplazada, reconocibles sin texto |
| REC-002 | LeaveSessionIcon | Abandonar sesión | Apagado puede sugerir cerrar aplicación | Lobby y salida Client | Vector opcional, sujeto a decisión | 24 × 24 unidades | SVG maestro | Blanco | Media | Puerta de tres lados y flecha hacia fuera |
| REC-003 | NetworkConnectionIcon | Conexión establecida | Dos nodos genéricos, sin dirección semántica fuerte | Lobby | Geometría opcional | 24 × 24 unidades | SVG maestro o perfil C# | Blanco | Baja | Evaluar variante de nodos con conector reconocible; sin señal ni calidad simulada |

## Especificación del paquete geométrico

REC-001 requiere una sola variante maestra: retícula 24 × 24, margen de 2 unidades, trazo 2, esquinas 1–1,5, sin relleno salvo solapamiento resuelto por espacio negativo. Hoja posterior arriba a la derecha, hoja anterior abajo a la izquierda. Cada contorno debe conservar al menos dos lados visibles. Área útil aproximada 20 × 20. Comprobar a 24 y 32 px y a su escala de 1366 × 768. No añadir texto, glow ni sombra al maestro. Reutilizar los colores de normal, hover, foco y deshabilitado del botón.

Si se entrega externamente, diseñar por trazados y exportar PNG 128 × 128 RGBA blanco con el mismo margen proporcional. Importar Sprite Single, alpha de origen, Alpha Is Transparency, sRGB, bilinear, clamp, sin mipmaps ni compresión inicialmente. No incorporar dependencia SVG al proyecto para un pictograma. Se puede resolver en LobbyGlyph, evitando un recurso adicional. REC-002 y REC-003 son opcionales previa aprobación del concepto. Ningún hallazgo justifica generar fondos, retrato, barcos o logotipo, ni encargar una lámina de iconos por IA.

## Placas estructurales de Unirse

La etapa 2.6.2.2 incorpora `Assets/03_Art/Sprites/Frontend/Modals/JoinTitlePlateClean.png` (900 × 118) y `Assets/03_Art/Sprites/Frontend/Modals/ModalErrorPlateClean.png` (760 × 73). Ambas mantienen RGBA, geometría, transparencia y el perfil de importación de sus originales. La superficie bajo cada marca se reconstruyó tomando muestras del mismo degradado por fila. La comparación ARGB confirmó identidad fuera de las regiones tratadas. Los PNG originales y sus GUID se conservan. HeadingStripes y ErrorIcon sustituyen las marcas retiradas como imágenes independientes. No quedan recursos pendientes para esta separación.
