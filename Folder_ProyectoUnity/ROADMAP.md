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
> - **Actualización (Fase 3):** en una prueba posterior, 3 partidas seguidas desde `Menu` terminaron bien (`Win P2`, `Win P1`, `Win P2`, con `gameEnded=False` al empezar cada una); ver las notas de la Fase 3. Fue automatizada, con `TakeDamage(1000)`, sin una partida jugada. BB-001 sigue `En revisión`.
> - **BB-007 (En revisión, Claude):** `DeathZone` aplica daño continuo y gradual (2,5 de vida por segundo mientras el jugador siga dentro, en pasos de 0,1 s; con 50 de vida, unos 20 s); al salir se detiene, no hay muerte instantánea y el jugador muere solo cuando su vida llega a 0. En `GamePlay`: `fondo` sin `MeshCollider` sólido, con `BoxCollider` trigger de 20 m de grosor (cara superior en y = -2,9; cubre x de -161,8 a 169,5 y z de -115 a 115) y en la capa `Default` (antes `Ground`). A `IslaGE` se le quitó el `DeathZone`; conserva su `MeshCollider` sólido y sigue siendo transitable. Compila, la escena está guardada y la consola quedó sin errores ni avisos. **Sin probar en Play Mode:** falta comprobar la caída real, que `IslaGE` siga transitable y que ninguna superficie transitable quede por debajo de la cara superior del trigger.
> - **BB-005 (SUPERADO: texto histórico; ese cambio de `WeaponManager` ya no está en el código, ver F4-02a):** `WeaponManager.Start` ahora equipa como primera arma la primera con `WeaponData` (en `Player 2` y `Player 3`, los prefabs que usa `GamePlay`, es `BananaGun`); `Punch` sigue en el ciclo de armas pero ya no es la inicial. Solo código, sin tocar prefabs ni escenas. Compila; en modo Edición, ejecutando `Start` sobre ambos prefabs en memoria, la arma inicial fue `BananaGun` y el ciclo siguió `Punch` → `BananaGun`. **Sin probar en Play Mode** (disparo real). `Punch` sigue sin lógica (F4-01); los prefabs `Player 1` y `Player1 1` solo tienen `Punch`, pero ninguna escena los usa.
> - Pasan a `Hecho` cuando el usuario las acepte tras probarlas.

## Fase 3 — Bugs altos
| ID | P | Tarea | Listo cuando | Estado | Responsable |
|---|---|---|---|---|---|
| BB-006 | P1 | Corregir ID de jugador y condición de ganador **juntos** | Gana el superviviente en ambos casos | En revisión | Claude |
| BB-014 | P1 | Asignar dispositivo y esquema a cada jugador | Ambos controlan su personaje | En revisión | Claude |
| BB-007 | P1 | Rehacer las zonas de muerte | Caer elimina de forma fiable | En revisión | Claude |
| BB-005 | P1 | Empezar con `BananaGun` o implementar `Punch` | La primera arma funciona | En revisión (resuelto implementando `Punch`, ver F4-02a) | Claude |
| BB-003 | P1 | Actualizar Build Settings | La build llega a `Win P1` y `Win P2` | En revisión | Claude |
| BB-008 | P1 | Sustituir la ruta local de `unity-mcp` | El proyecto resuelve paquetes en otro equipo | Pendiente | |
| BB-004 | P1 | Recortar `lobby.mp3` y usar `Streaming` | Memoria medida antes y después | En curso (`Streaming` hecho y medido; recorte pendiente) | Claude |

> **Notas de la Fase 3 (2026-12-12, Claude): BB-006 y BB-014**
> - **BB-006 (En revisión):** `PlayerControler.playerID` ahora se lee al usarlo (antes se copiaba en `Awake`, antes de que `PlayerInitialScript` asignara 1 y 2) y `GameManager.PlayerDied` trata el ID recibido como el jugador que murió, así que gana el otro. Ambos cambios van juntos. Probado en Play Mode desde `Menu`, 3 partidas seguidas: muere el ID 1 → `Win P2`; muere el ID 2 → `Win P1`; muere el ID 1 → `Win P2`. `gameEnded` valía `False` al empezar cada partida y los IDs eran 1 y 2. La muerte se provocó con `TakeDamage(1000)` y la navegación con los eventos de `SceneEvents`: **no es una partida jugada**.
> - **BB-014 (En revisión):** `PlayerInitialScript.AsignarDispositivos` reparte esquema y dispositivo. Con 2 mandos: un mando por jugador; con 1 mando: J1 teclado y ratón y J2 el mando; sin mandos: solo J1 con teclado y ratón (y aviso). Probado en Play Mode **solo con 2 mandos virtuales** (`MandoVirtual1` #8 y `MandoVirtual2` #9): el ID 1 (`Player 2(Clone)`) quedó con el #8 y el ID 2 (`Player 3(Clone)`) con el #9, ambos con esquema `Gamepad`, acciones activas y `Move` enlazado solo a su propio mando. Sin el aviso `Cannot find matching control scheme` y con la consola sin errores ni avisos.
> - **Limitaciones de BB-014 (por eso no cumple aún «Ambos controlan su personaje»):**
>   - No se comprobó que cada mando mueva a su personaje: un stick simulado llegó al mando #8, pero la acción `Move` no lo leyó y nadie se movió. Se atribuye al Editor sin foco y en pausa, sin confirmar.
>   - Sin probar las ramas de 1 mando y de teclado y ratón. El aviso `Cannot find matching control scheme for Player 3(Clone)` visto antes con solo teclado y ratón lo emite `PlayerInput` al instanciar y podría seguir apareciendo en esos casos.
>   - Sin probar con teclado, ratón ni mandos físicos, ni la pantalla dividida, ni BB-018 (HUD y `AudioListener`).
> - **Origen del código:** los cambios de BB-006 y BB-014 ya estaban en el proyecto al empezar esta sesión (según las marcas de tiempo; no se confirmó con `git diff`) y no estaban registrados. Esta sesión no modificó código, escenas, prefabs ni ajustes; solo probó y documentó.
> - **Pruebas sin foco:** con `runInBackground=False` el Editor sin foco no avanza frames. Funciona pausar y llamar a `EditorApplication.Step()` (un frame por llamada).
> - **BB-005 (SUPERADO: texto histórico; ese cambio de `WeaponManager` ya no está en el código, ver F4-02a):** `WeaponManager.Start` ahora equipa como primera arma la primera con `WeaponData` (en `Player 2` y `Player 3`, los prefabs que usa `GamePlay`, es `BananaGun`); `Punch` sigue en el ciclo de armas pero ya no es la inicial. Solo código, sin tocar prefabs ni escenas. Compila; en modo Edición, ejecutando `Start` sobre ambos prefabs en memoria, la arma inicial fue `BananaGun` y el ciclo siguió `Punch` → `BananaGun`. **Sin probar en Play Mode** (disparo real). `Punch` sigue sin lógica (F4-01); los prefabs `Player 1` y `Player1 1` solo tienen `Punch`, pero ninguna escena los usa.
> - **BB-003 (En revisión, Claude):** `ProjectSettings/EditorBuildSettings.asset` tenía el GUID de `Win P2` desactualizado (`a22ff92a…`; el real, según su `.meta`, es `7a1c710f…`) y una entrada `SampleScene` deshabilitada cuyo archivo no existe. Se comprobó antes que ningún script, escena ni prefab carga escenas por índice (todo `SceneManager.LoadScene` usa nombre), así que se reescribió la lista de escenas sin conservar índices: `Menu`, `Looby`, `GamePlay`, `Win P1`, `Win P2`, `Creditos` (índices 0 a 5), todas habilitadas y con el GUID igual al de su `.meta`. **Sin probar:** una build de Windows que llegue a `Win P1` y `Win P2`; el efecto real del GUID antiguo en una build nunca se llegó a observar.
> - **BB-004 (En curso, Claude):** `lobby.mp3` (3653 s, 56 MB en disco) pasó de `DecompressOnLoad` a `Streaming` (solo cambió `loadType: 0` → `2` en `lobby.mp3.meta`). Medido en Play Mode (`Menu → Looby`, `Profiler.GetRuntimeMemorySizeLong`): el clip pasó de **614,5 MB a 0,2 MB** y la memoria total asignada de ~1110 MB a ~496 MB. La música sigue sonando. **Falta** el recorte del bucle (reduce el tamaño del archivo en la build, no la RAM) y que el usuario lo pruebe con oído y en una build. No existe reproducción doble: solo suena una fuente con `lobby` (ver `CHANGELOG.md`).
> - Pasan a `Hecho` cuando el usuario las acepte tras probarlas.

## Fase 4 — Recuperación de funcionalidades
Las tareas F4 requieren que el equipo confirme el diseño.

| ID | P | Tarea | Listo cuando | Estado | Responsable |
|---|---|---|---|---|---|
| BB-011 | P2 | Conectar efectos de sonido | Disparo, daño y salto suenan | Pendiente | |
| BB-017 | P2 | Conectar feedback de daño, muerte y cambio de arma | Se ve en ambos jugadores | Pendiente | |
| BB-021 | P2 | Acceso a `Creditos` y regreso al menú | Se navega de ida y vuelta | Pendiente | |
| F4-01 | P2 | Decidir el alcance de Punch, Coco, Papaya y Enredaderas | Decisión escrita | En curso (Punch decidido; faltan Coco, Papaya y Enredaderas) | Usuario |
| F4-02 | P3 | Implementar lo aprobado en F4-01, una tarea por elemento | Probado en Play Mode | Pendiente | |
| F4-02a | P2 | Implementar `Punch`: golpe cuerpo a cuerpo y arma inicial de ambos jugadores | Ambos empiezan con `Punch`, se golpean y se quitan vida; probado en Play Mode | En revisión | Claude |

> **Notas de la Fase 4 (2026-12-12, Claude): Punch (F4-02a)**
> - **Decisión del usuario:** ambos jugadores empiezan la partida con `Punch`, que debe golpear al oponente y quitarle vida. `Punch` no se sustituye por `BananaGun`.
> - **Estado del código** (sin commit; según `git status` y marcas de tiempo, de una sesión anterior interrumpida): `Punch.cs` está implementado y `WeaponManager.cs` es idéntico al último commit, es decir, el cambio de BB-005 que equipaba `BananaGun` primero ya no existe. Por eso `Punch`, primer `Weapon` bajo `ShootPoint` en `Player 2` y `Player 3`, es el arma inicial. Esta sesión no modificó código, escenas ni prefabs: lo revisó, lo probó y actualizó estos documentos.
> - **Comportamiento:** el golpe es instantáneo al pulsar disparo. Detecta con `Physics.OverlapSphere` (alcance 2 m, arco de ±80° en horizontal), solo contra `PlayerControler` distinto del dueño y una vez por golpe; aplica `Throw()`, un impulso de 15 y `TakeDamage(5)`; cooldown 0,5 s; sin munición. Los valores salen de `WeaponData` si existe y, si no, de los por defecto del código (iguales a `DataPunch.asset`, que **no está asignado** en los prefabs). El puño visual es una esfera creada en ejecución con DOTween, sin collider.
> - **Probado en Play Mode** (`Menu → Looby → GamePlay`, Editor sin foco con `EditorApplication.Step()`, solo teclado y ratón): ambos empiezan con `Punch`; 5 de daño por golpe; cooldown; sin impacto fuera de alcance, por detrás ni de lado; 10 golpes matan (50 de vida) y cargan `Win P1` o `Win P2` según quién gane; el estado se reinicia entre partidas; `BananaGun` y el ciclo de armas siguen funcionando; `DeathZone` sigue dañando. **No probado:** pulsar el botón de disparo con input real (se llamó a `Weapon.Fire()`, que es lo que invoca `OnFireWeapon`; el cableado del evento se comprobó), ni una partida jugada por dos personas. Detalle en `CHANGELOG.md`.
> - **Pendiente de decisión:** el empuje (unos 14,5 m/s y ~13 m de desplazamiento por golpe, sin rozamiento) y `knockbackDuration = 1` s (el rival no puede caminar tras cada golpe) son valores de diseño sin ajustar; `Punch` no tiene icono en la interfaz (`DataPunch` no tiene sprite); `Punch` no golpea al gorila.
> - Pasa a `Hecho` cuando el usuario lo acepte tras probarlo.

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
