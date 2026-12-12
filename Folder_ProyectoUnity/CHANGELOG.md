# CHANGELOG — BANANABOOM

Registro cronológico, con la entrada más reciente arriba. Solo se anotan cambios realmente hechos.
No hay historial anterior documentado: este registro empieza el 2026-12-12.

## Plantilla
```
## AAAA-MM-DD — Título corto
- Autor/IA:
- Tarea (ID del ROADMAP):
- Cambios:
- Archivos modificados:
- Verificación (qué se probó y resultado; si no se probó, decirlo):
- Pendiente o riesgos:
- Commit o rama:
```

## 2026-12-12 — Fase 2: bugs críticos BB-001 y BB-002
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-001 y BB-002 (corregidas, en revisión)
- Cambios:
  - BB-001: `GameManager` persiste entre escenas y `gameEnded` quedaba en `true` tras la primera partida. Ahora el singleton se suscribe a `SceneManager.sceneLoaded` y reinicia `gameEnded = false` en cada carga de escena; se desuscribe en `OnDestroy`.
  - BB-002: `PlayerControler.GroundCheck` solo miraba la capa `Ground` (máscara 64 en los prefabs) y las 13 islas están en `Default`. Se añadió un `else if`: si el rayo por capa no impacta nada, cuenta como suelo un impacto contra geometría estática sólida (`attachedRigidbody == null`, triggers ignorados). El camino por capa, incluidos los `Jumpers`, no cambia.
- Archivos modificados: `Assets/Scrips/Game/GameManager.cs`, `Assets/Scrips/Player/PlayerControler.cs` (conserva BOM y CRLF). Documentos: `ROADMAP.md`, `CHANGELOG.md` y dos líneas de `AI_CONTEXT.md`. No se tocaron escenas, prefabs, `ProjectSettings` ni `Packages`.
- Verificación:
  - Compila sin errores; la consola quedó sin errores ni avisos.
  - **Línea base con el código anterior** (Play Mode desde `Menu`, arnés de 3 partidas que mata a un jugador con `TakeDamage(1000)` y vuelve por `Looby`): partida 1 termina (`Win P2`); partidas 2 y 3 **fallan**, con `gameEnded=True` al empezar y sin pantalla de victoria. Los dos jugadores aparecen con `grounded=False`.
  - **Con la corrección** (mismo arnés): partida 1 `Win P2` y partida 2 `Win P1`, ambas con `gameEnded=False` al empezar; los dos jugadores con `grounded=True` (misma altura que en la línea base).
  - BB-002 en modo Edición, jugador simulado sobre cada isla (pivote 0,2 m sobre la superficie, rayo de 1 m como en los prefabs): **13 de 13 islas** detectadas como suelo con la regla nueva; **0 de 13** con la antigua.
- Pendiente o riesgos:
  - **La partida 3 no se observó.** En una ejecución Play Mode terminó por su cuenta tras la partida 2 y se vació la consola; en otra, el Editor sin foco no avanzó de frame 2. El criterio «3 partidas seguidas» queda sin confirmar; el mecanismo es el mismo que en la partida 2.
  - Las pruebas fueron de estado, no de input real: el salto con teclado o mando y los saltos en cada isla no se probaron en juego.
  - Cambia el criterio de «suelo»: ahora cuenta cualquier collider estático sólido a menos de `distance` (1 m en los prefabs), no solo `Ground`. Sin probar: con 1 m de rayo podría rearmarse el doble salto en el primer metro tras saltar; ya ocurría sobre superficies `Ground`.
  - Alternativa por capas (mover las 13 islas a `Ground`) no aplicada: modifica la escena `GamePlay` y exige autorización.
  - Hallazgo nuevo, sin tocar: los prefabs `Player 2` y `Player 3` están en la capa `Ground`; el rayo por capa puede contar al otro jugador como suelo.
  - El ganador mostrado (`Win P1` / `Win P2`) depende de la asignación de ID de BB-006 (Fase 3); no se tocó.
  - Los cambios de la Fase 1 y 2 siguen sin commit; lo harás tú.
- Commit o rama: ninguno (no se hicieron operaciones de Git).

## 2026-12-12 — Fase 1: recuperación de estabilidad (parcial)
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-012, BB-019 y BB-023 (corregidas, en revisión); F1-02 (parcial); F1-01 (no ejecutada)
- Cambios:
  - BB-012: `GestorEscena.OnDisable` desuscribía `CargarJuego` de `OnLobby`; ahora desuscribe `CargarLobby`.
  - BB-019: `SceneMusic.Start` comprueba si `AudioManager.Instance` es nulo; si falta, escribe un aviso y no hace nada.
  - BB-023: `mono2 WIN.anim` (2 eventos) y `win player 1.anim` (1 evento) quedan con `m_Events: []`. Los 3 tenían `functionName` vacío.
- Archivos modificados: `Assets/Scrips/Scene/GestorEscena.cs`, `Assets/Scrips/Audio/SceneMusic.cs`, `Assets/Prefabs/Enemigo/mono2 WIN.anim`, `Assets/Prefabs/Player/win player 1.anim`. Documentos: `ROADMAP.md`, `CHANGELOG.md` y una línea de `AI_CONTEXT.md`.
- Verificación:
  - Compila sin errores; la consola quedó sin errores ni avisos tras recompilar.
  - BB-019, en Play Mode iniciando en `GamePlay`: sin `NullReferenceException`; solo sale el aviso nuevo.
  - BB-012, en Play Mode: tras `Menu → Looby → GamePlay → Win P1 → Looby`, cada evento de `SceneEvents` tiene 1 suscriptor en todos los pasos y al final.
  - BB-023: ambos clips tienen 0 eventos y conservan duración y número de curvas (6). No se vio una pantalla de victoria animándose en ejecución.
  - F1-02, **recorrido automatizado, no una partida jugada**: la navegación se hizo llamando a los mismos eventos que usan los botones, no con teclas ni clics. En `Looby`, `AudioManager` presente y música `lobby` sonando. En Play desde `GamePlay` quedaron confirmados en ejecución BB-014 (`Cannot find matching control scheme for Player 3(Clone)`) y BB-018 (2 `AudioListener`), con solo teclado y ratón. El resto del recorrido no dio errores.
  - Limitación: el Editor casi no avanzó frames entre llamadas, así que no se observó el comportamiento durante la partida (BB-001, BB-002, disparo, gorila, `Win P2`).
  - Escenas: `Menu` y `GamePlay` quedaron sin cambios; `GamePlay` es la escena abierta, como al empezar.
- Pendiente o riesgos:
  - F1-01: falta `git status` y el commit base (decisión del usuario). Estos 4 archivos están sin confirmar en Git.
  - F1-02: falta una partida real con dos jugadores, incluyendo una segunda partida seguida y `Win P2`.
  - BB-023: los «errores `Player1`» del diagnóstico no se localizaron; siguen sin confirmar.
  - BB-019 cambia un comportamiento: si se inicia en `GamePlay`, no habrá música (antes fallaba con excepción).
  - Al empezar el recorrido, `GamePlay` apareció cargada una vez sin que se llamara a `Jugar()` en esa ejecución, junto a un aviso de MCP sobre un comando duplicado. No se repitió al probar de nuevo; se atribuye a la herramienta, sin confirmar.
- Commit o rama: ninguno (no se hicieron operaciones de Git).

## 2026-12-12 — Documentación para trabajar con varias IA
- Autor/IA: Claude
- Cambios: se crearon `AI_CONTEXT.md`, `ROADMAP.md`, `CHANGELOG.md` y `AGENTS.md`.
- Verificación: solo documentación; no se cambió código, escenas, prefabs ni configuración.

## 2026-12-12 — Auditoría técnica
- Autor/IA: Claude (varias sesiones)
- Cambios: se creó `DIAGNOSTICO_TECNICO.md` con 31 hallazgos. Ninguno se corrigió.
- Verificación: auditoría de solo lectura, sin iniciar Play Mode ni generar build.
