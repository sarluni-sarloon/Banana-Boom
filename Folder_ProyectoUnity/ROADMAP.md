# ROADMAP — BANANABOOM

Basado en `DIAGNOSTICO_TECNICO.md` (2026-12-12). Prioridad: **P0** bloquea, **P1** alta, **P2** media, **P3** baja.
Estado: `Pendiente`, `En curso`, `En revisión`, `Hecho`. Antes de empezar, anota tu nombre en **Responsable**.

## Fase 1 — Recuperación de estabilidad
| ID | P | Tarea | Listo cuando | Estado | Responsable |
|---|---|---|---|---|---|
| F1-01 | P0 | Revisar `git status` y guardar un punto de partida en Git (con autorización) | Existe un commit base | Pendiente | Usuario |
| F1-02 | P0 | Jugar el flujo completo desde `Menu` y registrar lo que falla | Resultados anotados en `CHANGELOG.md` | En curso | Claude (parcial) |
| BB-019 | P1 | Evitar el error de `SceneMusic` al iniciar en `GamePlay` | Play sin excepción | En revisión | Claude |
| BB-012 | P2 | Corregir la desuscripción de `GestorEscena` | Cada evento carga una sola vez | En revisión | Claude |
| BB-023 | P2 | Quitar eventos de animación sin función | Consola sin esos errores | En revisión | Claude |

> **Notas de la Fase 1 (2026-12-12, Claude)**
> - **F1-01 sin hacer:** `git status` y el commit base los debe lanzar o autorizar el usuario (`AGENTS.md`: sin commit si no se pide). Los 4 archivos cambiados en esta fase están **sin confirmar** en Git.
> - **F1-02 parcial:** solo hay un recorrido automatizado `Menu → Looby → GamePlay → Win P1 → Looby` (eventos, no teclas ni clics). Falta una partida real con jugadores; el detalle está en `CHANGELOG.md`.
> - **BB-023:** se vaciaron los 3 eventos sin función de `mono2 WIN.anim` y `win player 1.anim`. Los «errores `Player1`» del diagnóstico no se pudieron localizar ni confirmar.
> - Las tareas pasan a `Hecho` cuando el usuario las acepte tras probarlas.

## Fase 2 — Bugs críticos
| ID | P | Tarea | Listo cuando | Estado | Responsable |
|---|---|---|---|---|---|
| BB-001 | P0 | Reiniciar el estado de partida | 3 partidas seguidas terminan bien | En revisión | Claude |
| BB-002 | P0 | Corregir la detección de suelo (capas o máscara) | El salto se recupera en todas las islas | En revisión | Claude |

> **Notas de la Fase 2 (2026-12-12, Claude)**
> - **BB-001:** `GameManager` reinicia `gameEnded` en cada carga de escena. Con el código anterior las partidas 2 y 3 no terminaban; tras el cambio, las partidas 1 y 2 terminaron bien en Play Mode. **La partida 3 no se llegó a observar** (el Editor sin foco dejó de avanzar frames). Falta una prueba real de 3 partidas seguidas.
> - **BB-002:** corregido solo en código (`PlayerControler.GroundCheck`): si el rayo por capa no encuentra nada, cuenta como suelo la geometría estática sólida (sin `Rigidbody`, no trigger). Las 13 islas están en la capa `Default`, así que la alternativa por capas habría exigido modificar la escena `GamePlay` (requiere autorización). En modo Edición, 13 de 13 islas son suelo (antes 0 de 13).
> - **Sin probar:** el salto real con teclado o mando (la prueba fue de estado, no de input).
> - **Hallazgo nuevo:** los prefabs `Player 2` y `Player 3` están en la capa `Ground`, así que el rayo por capa puede contar al otro jugador como suelo. No se tocó.
> - Pasan a `Hecho` cuando el usuario las acepte tras probarlas.

## Fase 3 — Bugs altos
| ID | P | Tarea | Listo cuando | Estado | Responsable |
|---|---|---|---|---|---|
| BB-006 | P1 | Corregir ID de jugador y condición de ganador **juntos** | Gana el superviviente en ambos casos | Pendiente | |
| BB-014 | P1 | Asignar dispositivo y esquema a cada jugador | Ambos controlan su personaje | Pendiente | |
| BB-007 | P1 | Rehacer las zonas de muerte | Caer elimina de forma fiable | Pendiente | |
| BB-005 | P1 | Empezar con `BananaGun` o implementar `Punch` | La primera arma funciona | Pendiente | |
| BB-003 | P1 | Actualizar Build Settings | La build llega a `Win P1` y `Win P2` | Pendiente | |
| BB-008 | P1 | Sustituir la ruta local de `unity-mcp` | El proyecto resuelve paquetes en otro equipo | Pendiente | |
| BB-004 | P1 | Recortar `lobby.mp3` y usar `Streaming` | Memoria medida antes y después | Pendiente | |

## Fase 4 — Recuperación de funcionalidades
Las tareas F4 requieren que el equipo confirme el diseño.

| ID | P | Tarea | Listo cuando | Estado | Responsable |
|---|---|---|---|---|---|
| BB-011 | P2 | Conectar efectos de sonido | Disparo, daño y salto suenan | Pendiente | |
| BB-017 | P2 | Conectar feedback de daño, muerte y cambio de arma | Se ve en ambos jugadores | Pendiente | |
| BB-021 | P2 | Acceso a `Creditos` y regreso al menú | Se navega de ida y vuelta | Pendiente | |
| F4-01 | P2 | Decidir el alcance de Punch, Coco, Papaya y Enredaderas | Decisión escrita | Pendiente | |
| F4-02 | P3 | Implementar lo aprobado en F4-01, una tarea por elemento | Probado en Play Mode | Pendiente | |

## Fase 5 — Mejoras y optimización
| ID | P | Tarea | Estado | Responsable |
|---|---|---|---|---|
| BB-009 | P2 | No rellenar munición al cambiar de arma | Pendiente | |
| BB-013 | P2 | Dar tiempo de vida a los proyectiles | Pendiente | |
| BB-018 | P2 | HUD por cámara y un solo `AudioListener` (junto con BB-014) | Pendiente | |
| BB-010 | P2 | Simplificar la cola del gorila y sus logs | Pendiente | |
| BB-015 | P2 | Validar NavMesh y persecución | Pendiente | |
| BB-020 | P2 | Perfilar y simplificar colliders | Pendiente | |
| BB-016 | P2 | Archivar assets sin uso y revisar scripts perdidos | Pendiente | |
| BB-022 | P3 | Ajustar la fuerza de caída | Pendiente | |
| BB-024 | P3 | Ignorar la colisión con el collider correcto | Pendiente | |
| BB-025 | P3 | Convertir scripts a UTF-8 | Pendiente | |
| BB-026 | P3 | Ordenar nombres (con autorización) | Pendiente | |
| BB-027 | P3 | Limpiar `Debug.Log` | Pendiente | |
| BB-028 | P3 | Revisar paquetes sin uso | Pendiente | |
| BB-029 | P3 | Separar sensibilidad de ratón y stick | Pendiente | |
| BB-030 | P3 | Añadir `README` y tests básicos | Pendiente | |
| BB-031 | P3 | Actualizar el UML | Pendiente | |

## Fase 6 — Pruebas finales
| ID | P | Prueba | Estado | Responsable |
|---|---|---|---|---|
| F6-01 | P0 | 3 partidas seguidas, ganando cada jugador | Pendiente | |
| F6-02 | P0 | Dos jugadores con sus dispositivos en pantalla dividida | Pendiente | |
| F6-03 | P1 | Salto, trampolines, caídas, armas y gorila | Pendiente | |
| F6-04 | P1 | Build de Windows en un equipo limpio | Pendiente | |
| F6-05 | P2 | Profiler: memoria, física y scripts | Pendiente | |
