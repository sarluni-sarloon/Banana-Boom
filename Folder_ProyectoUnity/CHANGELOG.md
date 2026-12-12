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
