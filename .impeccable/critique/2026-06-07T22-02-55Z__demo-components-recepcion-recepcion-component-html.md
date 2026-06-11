---
target: "Recepción #/inicio/recepcion (datos reales)"
total_score: 22
p0_count: 1
p1_count: 2
timestamp: 2026-06-07T22-02-55Z
slug: demo-components-recepcion-recepcion-component-html
---
# Crítica de diseño: Recepción (re-ejecución con datos reales — 6 citas pobladas)

## Design Health Score
Total: 22/40

| # | Heurística | Score |
|---|-----------|-------|
| 1 | Visibilidad del estado | 2 |
| 2 | Coincidencia con mundo real | 3 |
| 3 | Control y libertad | 1 |
| 4 | Consistencia | 3 |
| 5 | Prevención de errores | 3 |
| 6 | Reconocimiento sobre memoria | 2 |
| 7 | Flexibilidad y eficiencia | 1 |
| 8 | Estética minimalista | 3 |
| 9 | Recuperación de errores | 2 |
| 10 | Ayuda y documentación | 2 |

## Veredicto Anti-Patrones
Cae en "grillas de tarjetas idénticas" (anti-referencia nombrada en DESIGN.md): 6 tarjetas mismo tamaño, mismo avatar circular azul + inicial, 4 en gris "Finalizada" idéntico. Sistema prefIconos (preferencias) es genuino, no boilerplate. CLI detector: 0 hallazgos (exit 0). Overlay en navegador: dark-glow probable falso positivo (color detectado es el azul de marca correcto sobre fondo claro); overused-font (Roboto 94%) es artefacto de entorno — Inter-roman.var.woff2 falla al decodificar.

## Lo que funciona
1. Anillo verde "En curso" — diferenciación de estado restringida y legible
2. Disciplina de color: rojo solo en íconos de ansiedad/miedo a agujas, sin fugas de índigo
3. Sistema de preferencias del paciente: íconos + tooltip + nota, accionable y humano

## Issues Prioritarios

[P0] Pantalla de solo lectura — confirmado con datos reales, cero acciones posibles
- Por qué: el trabajo entero de recepción requiere salir de esta pantalla
- Fix: botón contextual por tarjeta según estado (Marcar llegada / Cobrar / Ver expediente)
- Comando: /impeccable shape

[P1] Avatares idénticos (4 "R" en círculos azules iguales) rompen reconocimiento rápido
- Fix: variar fondo de avatar por hash de paciente_id dentro de la paleta
- Comando: /impeccable layout

[P1] "Finalizada" domina visualmente sin atenuación real (opacity 0.6 insuficiente)
- Fix: colapsar finalizadas en lista compacta/acordeón, dejar solo ahora/siguiente como tarjetas
- Comando: /impeccable layout

[P2] Dato de prueba "DOCTOR 2" filtrándose a la UI — nota operativa de limpieza de datos
[P2] Tres convenciones de mayúsculas distintas en el mismo campo de nombre
- Fix: normalizar casing en capa de presentación
- Comando: /impeccable clarify

## Persona Red Flags (recepcionista ocupada, paciente esperando)
- No puede actuar desde la pantalla; debe saltar a otro módulo
- Distinguir "Rolando..." x2 o "Ruben Pérez" x3 bajo presión es lento
- No hay señal de estado de flujo (llegó/esperando/en silla/pagó)

## Observaciones Menores
- Ícono corazón rosa fuera de paleta documentada
- Hover invita a clic que no hace nada
- Preferencias repetidas idénticas en citas del mismo paciente el mismo día
- Posible bug de entorno: Inter falla al decodificar, fallback a Roboto

## Preguntas Provocadoras
1. ¿Por qué la pantalla que "viven todo el día" es enteramente de mirar-sin-tocar?
2. ¿Optimiza para registro auditable o para triage en vivo? El diseño actual responde lo primero.
3. ¿Las preferencias deberían generar avisos proactivos antes de que el paciente entre?
