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

## 2026-12-12 — `lobby.mp3` en Streaming y comprobación de reproducción doble
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-004 (en curso: `Streaming` hecho, recorte pendiente)
- Cambios:
  - `Assets/Clips/lobby.mp3.meta`: `loadType` de `0` (`DecompressOnLoad`) a `2` (`Streaming`). Es la única línea que cambió (comparado antes y después); el formato (Vorbis), la calidad y la frecuencia no se tocaron. El audio no se recortó ni se reemplazó.
  - Documentación: `ROADMAP.md` (BB-004 y nota en la Fase 3) y esta entrada.
- Archivos modificados: `Assets/Clips/lobby.mp3.meta`, `ROADMAP.md`, `CHANGELOG.md`.
- Verificación (Play Mode desde `Menu`, saltando a `Looby` con `SceneEvents.Lobby()`; Editor sin foco, pausado y avanzado con `Step()`, y luego sin pausa para que el audio arranque; sin mandos ni jugadores):
  - **Antes** (`DecompressOnLoad`): `lobby` 614,5 MB en memoria; memoria total asignada ~1110 MB (reservada 1792 MB).
  - **Después** (`Streaming`): `lobby` 0,2 MB; memoria total asignada ~496 MB (reservada 1193 MB). Diferencia: ~614 MB, que coincide con el clip. El valor `mono` (~700 MB) no cambia de forma significativa: no es el audio.
  - `lobby` sigue `Loaded` y `isPlaying=True` con el tiempo avanzando (7 s en la segunda medición).
  - **Reproducción doble: no ocurre.** Hay 3 `AudioSource`, todos en `AudioManager` (objeto de `Looby`, luego `DontDestroyOnLoad`): `Music` (`lobby`), `Ambient` y `Sfx` (ambos `Ambientselva`). Solo uno reproduce `lobby`. El `AudioSource` con `PlayOnAwake` de la escena es la propia `musicSource`, y `SceneMusic` no vuelve a llamar a `PlayMusic()` porque `musicSource.clip` ya es el mismo clip.
  - Consola sin errores ni avisos antes ni después. Al terminar: Play Mode detenido y `Menu` abierta sin cambios sin guardar.
- Pendiente o riesgos:
  - **Recorte del bucle:** sin hacer (necesita una herramienta de audio, el fragmento a elegir y autorización para reemplazar el asset). Reduciría los 56 MB del archivo en la build; no afecta a la RAM ya recuperada.
  - **Sin probar:** en una build de Windows ni a oído (cortes o retardo al iniciar el streaming, y el bucle de 1 hora al llegar a su fin). Las cifras son del Editor, no de una build.
  - **Observación sin tocar:** `Ambient` y `Sfx` tienen `PlayOnAwake` y ambos reproducen `Ambientselva` a la vez (relacionado con BB-011, no con BB-004).
- Commit o rama: sin commit (no se pidió).

## 2026-12-12 — Build Settings: GUID de `Win P2` corregido y `SampleScene` eliminada
- Autor/IA: Claude (retoma una sesión anterior interrumpida por límite de uso; esa sesión solo había leído)
- Tarea (ID del ROADMAP): BB-003 (en revisión)
- Cambios:
  - Antes de cambiar se buscó carga de escenas por índice en los 94 scripts de `Assets`, en 130 archivos `.unity`, `.prefab`, `.asset`, `.anim` y similares (sin `Packages`, que no tiene scripts): solo hay `SceneManager.LoadScene` por nombre (`GestorEscena`, `GameManager`, `PressAnyButtonn`), sin `buildIndex`. Por eso se aplicó la corrección completa.
  - Lista de escenas reescrita desde sus rutas con `manage_build(action=scenes)`: `Menu`, `Looby`, `GamePlay`, `Win P1`, `Win P2`, `Creditos`, todas habilitadas. Se quitó `SampleScene` (el archivo no existe) y `Win P2` pasó del GUID `a22ff92a…` al real `7a1c710f…`.
  - Índices en build: antes `SampleScene`=0, `Menu`=1, `Looby`=2, `GamePlay`=3, `Win P1`=4, `Win P2`=5, `Creditos`=6; ahora `Menu`=0, `Looby`=1, `GamePlay`=2, `Win P1`=3, `Win P2`=4, `Creditos`=5.
  - Documentación: `ROADMAP.md` (BB-003 de `En curso` a `En revisión` y nota en la Fase 3) y esta entrada.
- Archivos modificados: `ProjectSettings/EditorBuildSettings.asset`, `ROADMAP.md`, `CHANGELOG.md`.
- Verificación (solo estática; no se hizo build ni Play Mode):
  - Se leyó `EditorBuildSettings.asset` desde disco tras `AssetDatabase.SaveAssets()`: 6 escenas, todas `enabled: 1`, sin `SampleScene`.
  - Para cada escena, el GUID guardado coincide con el de su `.meta` y con `AssetDatabase.AssetPathToGUID`.
  - La consola no mostró errores nuevos relacionados; solo mensajes previos (`SceneMusic`, BB-014, avisos del MCP).
- Pendiente o riesgos:
  - **Sin probar:** una build de Windows que recorra `Menu → Looby → GamePlay → Win P1 / Win P2`; el criterio del ROADMAP solo se cumple con esa build. Tampoco se observó nunca el fallo que causaba el GUID antiguo.
  - Los índices de build cambiaron; hoy nada depende de ellos, pero cualquier carga por número que se añada en el futuro debe usar los nuevos.
- Commit o rama: sin commit (no se pidió).

## 2026-12-12 — Punch: golpe cuerpo a cuerpo y arma inicial de ambos jugadores
- Autor/IA: Claude (retoma una sesión anterior interrumpida por límite de uso)
- Tarea (ID del ROADMAP): F4-02a (nueva, en revisión); BB-005 (en revisión, ahora resuelto implementando `Punch`)
- Cambios:
  - **Esta sesión no modificó código, escenas ni prefabs:** encontró el trabajo hecho, lo revisó y lo probó, y actualizó documentos. El origen del código se infiere de `git status`, `git diff` y marcas de tiempo (hoy 20:27); no se vio la sesión anterior ni se confirmó quién hizo cada cambio.
  - `Punch.cs` (en `git` con 157 líneas nuevas sin commit; antes solo escribía un log): `Fire()` respeta el cooldown (`WeaponData.FireRate` o 0,5 s), reproduce un puño visual con DOTween y golpea al instante. `HitTargets` usa `Physics.OverlapSphere` (alcance 2 m, arco de ±80° en horizontal, ignora triggers), busca `PlayerControler` en el padre del collider, ignora al dueño y golpea una vez por jugador. `ApplyHit` llama a `Throw()`, aplica un impulso de 15 (`PunchForce`) con algo de elevación y llama a `TakeDamage(5)`; el empuje va antes del daño porque si el golpe mata, `TakeDamage` destruye al jugador. Sin munición ni recarga. Los valores salen de `WeaponData` si existe y, si no, de valores por defecto del código, iguales a `DataPunch.asset`. El puño es una esfera creada en ejecución, sin collider.
  - `WeaponManager.cs`: idéntico al último commit. El cambio de BB-005 de la entrada siguiente (equipar primero la arma con `WeaponData`) ya no está en el código; por eso `Punch`, el primer `Weapon` bajo `ShootPoint` en `Player 2` y `Player 3`, es el arma inicial de ambos jugadores.
  - Prefabs sin cambios: `Punch` no tiene `WeaponData` asignado y `DataPunch.asset` no se usa; funciona con los valores por defecto del código.
  - Documentación: `ROADMAP.md` (F4-02a nueva, F4-01 en curso, BB-005 con su nota histórica marcada como superada), `AI_CONTEXT.md` (Punch en mecánicas, arquitectura y estado; BB-005 corregido; dos trampas nuevas) y esta entrada.
- Archivos modificados en esta sesión: `ROADMAP.md`, `AI_CONTEXT.md`, `CHANGELOG.md`.
- Verificación (Play Mode desde `Menu → Looby → GamePlay`; Editor sin foco, juego pausado y avanzado con `EditorApplication.Step()`; solo teclado y ratón, sin mandos; jugadores colocados a mano cerca uno del otro para cada prueba y golpes lanzados con `Weapon.Fire()`):
  - **Arma inicial:** en 3 partidas, J1 y J2 empiezan con `Punch` activo y `BananaGun` inactivo.
  - **Daño:** J1 golpea a J2 a 1,2 m: 50 → 45; J1 no pierde vida. J2 golpea a J1 (partida inversa): 50 → 45 → … → 0 en 10 golpes, de 5 en 5.
  - **Cooldown:** un segundo `Fire()` inmediato no hace daño; tras el cooldown (unos 0,44 s de juego en la medición) sí (45 → 40).
  - **Alcance y arco:** sin impacto a 4 m, por detrás (1,2 m) ni de lado (1,2 m); sí a 1,8 m.
  - **Muerte y victoria:** J1 mata a J2 (10 golpes en total sobre 50 de vida): J2 se destruye y se carga `Win P1`. J2 mata a J1 en 10 golpes: se carga `Win P2`. `gameEnded` valía `False` al empezar cada partida (3 partidas seguidas en la sesión; BB-001/BB-006 vuelven a verse bien, pero con muertes provocadas por golpes lanzados desde código, no jugadas).
  - **Otras armas y daño:** el ciclo `Punch → BananaGun → Punch` (replicando los pasos de `OnNextWeapon` por reflexión) deja una sola arma activa; `BananaGun` baja la vida de J2 de 50 a 45. `DeathZone` (`fondo`): J1 pierde ~2,25 HP/s dentro (el valor configurado es 2,5) y deja de perder al salir.
  - **Empuje:** tras un golpe, velocidad horizontal máxima de 14,55 m/s y unos 13 m de desplazamiento en 1,6 s.
  - **Cableado de entrada:** en `Player 2(Clone)` y `Player 3(Clone)` el evento de disparo llama a `WeaponManager.OnFireWeapon` (y los de cambio y recarga a sus métodos).
  - **Consola:** sin errores de script; avisos conocidos de BB-014 (sin mando) y mensajes internos `JobTempAlloc` que probablemente vienen de pausar y avanzar frames con `Step()`, sin confirmar. Un error `MissingReferenceException` salió de mi propio script de prueba (tocar un jugador destruido), no del juego.
  - Al terminar: Play Mode detenido, `Menu` abierta sin cambios sin guardar, `git status` con los mismos archivos que al empezar más los 3 documentos.
- Pendiente o riesgos:
  - **Sin probar:** pulsar el botón de disparo con input real (teclado, ratón o mando) y una partida jugada por dos personas en pantalla dividida. Con este equipo J2 no tiene dispositivo (BB-014), así que su golpe solo se probó llamando a `Fire()`.
  - **Diseño sin decidir:** el empuje (~13 m por golpe, sin rozamiento) puede lanzar al rival fuera de la isla de un solo golpe; con `knockbackDuration = 1` s el rival no puede caminar tras cada golpe (por código, sin medirlo en una partida). Se ajustan con `PunchForce` (en `WeaponData`) o `defaultPunchForce`, y `knockbackDuration` en los prefabs.
  - `Punch` no tiene icono en la interfaz (`WeaponUI` recibe un sprite nulo; `DataPunch` no tiene sprite) y no golpea al gorila.
  - Asignar `DataPunch` al `Punch` de los prefabs `Player 2` y `Player 3` es opcional y requiere autorización (prefabs).
  - Observación sin relación con Punch: la munición de `BananaGun` se leyó en 10 justo tras disparar por primera vez; probablemente `Weapon.Start()` la rellena el primer frame tras activarse (relacionado con BB-009), sin confirmar.
  - Los cambios de Punch y de las fases anteriores siguen sin commit; lo harás tú.
- Commit o rama: ninguno (no se hicieron operaciones de Git de escritura; solo `git status`, `log` y `diff` de lectura).

## 2026-12-12 — BB-005: la primera arma es BananaGun
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-005 (en revisión)
- Cambios:
  - Causa: en `Player 2` y `Player 3` (los prefabs que instancia `GamePlay`) el primer `Weapon` bajo `ShootPoint` es `Punch`, sin `WeaponData` y con `Fire()` que solo escribe un log; `WeaponManager.Start` equipaba siempre el primero de la lista.
  - `WeaponManager.cs`: tras construir la lista circular, avanza hasta la primera arma con `weaponData != null` antes de equiparla. `Punch` se mantiene en el ciclo de armas (cambio, icono y demás sin tocar).
- Archivos modificados: `Assets/Scrips/Armas/Weapon/WeaponManager.cs`, `ROADMAP.md`, `AI_CONTEXT.md`, `CHANGELOG.md`. No se modificaron prefabs ni escenas.
- Verificación: compila y la consola sin errores ni avisos. En modo Edición, ejecutando `Start` por reflexión sobre `Player 2` y `Player 3` cargados en memoria (sin guardar), la arma inicial fue `BananaGun` y quedó activa; el ciclo siguió `Punch` → `BananaGun`. **No se probó en Play Mode** (disparo real con input).
- Pendiente o riesgos:
  - `Punch` sigue en el ciclo y sigue sin hacer nada si el jugador cambia a él (decisión F4-01 / BB-009).
  - `Player 1` y `Player1 1` solo contienen `Punch`; ninguna escena los usa. Si se usaran, no habría arma con datos y se equiparía `Punch`.
  - Comprobar en Play Mode que el jugador dispara al empezar y que el icono de `BananaGun` aparece en la interfaz.
- Commit o rama: sin commit (no solicitado).

## 2026-12-12 — BB-007 (precisión): daño del agua continuo, no por bloques
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-007 (en revisión)
- Cambios:
  - `DeathZone.cs`: el daño por bloques (5 cada 2 s) se sustituyó por daño continuo. La corrutina acumula `Time.deltaTime` y cada `damageInterval` (0,1 s) llama a `TakeDamage(damagePerSecond * tiempoAcumulado)`, de modo que el ritmo no depende de los FPS. Campos nuevos: `damagePerSecond` (2,5, mismo ritmo medio de antes: ~20 s con 50 de vida) y `damageInterval` (0,1; con 0 se aplica en cada frame). Se eliminaron `damagePerTick` y `tickInterval`.
  - Se conserva: `OnTriggerExit` detiene el daño, el contador de colliders evita daño doble y el jugador muere solo cuando `PlayerControler.TakeDamage` deja la vida en 0.
  - Sin cambios en `GamePlay` (`fondo`, `IslaGE`) ni en otros scripts.
- Archivos modificados: `Assets/Scrips/Game/DeathZone.cs`, `ROADMAP.md`, `AI_CONTEXT.md`, `CHANGELOG.md`.
- Verificación: compila (campos nuevos cargados, los antiguos ya no existen) y la consola sin errores ni avisos. **No se probó en Play Mode.**
- Pendiente o riesgos:
  - Cada `TakeDamage` instancia el `hitEffect` del jugador (asignado en `Player 1` y `Player`). Con pasos de 0,1 s salen unos 10 efectos por segundo; si se ve excesivo, subir `damageInterval` o hacer que `PlayerControler` no instancie el efecto con daño por tiempo (otro sistema, no tocado).
  - Confirmar en Play Mode que la barra baja de forma suave, que se detiene al salir y que el jugador muere al llegar a 0.
- Commit o rama: sin commit (no solicitado).

## 2026-12-12 — BB-007 (corrección): el agua vuelve a hacer daño progresivo
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-007 (en revisión)
- Cambios:
  - `DeathZone.cs`: se quitó la muerte instantánea (`TakeDamage(float.MaxValue)`) y el `HashSet`. Ahora una corrutina por jugador aplica `damagePerTick` (5) cada `tickInterval` (2 s) mientras siga dentro; `OnTriggerExit` la detiene. Un contador de colliders evita aplicar daño doble si el jugador tiene varios colliders dentro. La muerte ocurre solo cuando `PlayerControler.TakeDamage` deja la vida en 0.
  - Los valores 5 y 2 s salen de `DIAGNOSTICO_TECNICO.md` (BB-007): el script anterior no estaba disponible y no había datos serializados en la escena. Si el original usaba otros valores, se ajustan en el Inspector de `fondo`.
  - Sin cambios en `GamePlay`: se conservan `fondo` (trigger de 20 m, capa `Default`, sin `MeshCollider`) e `IslaGE` (sin `DeathZone`, `MeshCollider` sólido).
- Archivos modificados: `Assets/Scrips/Game/DeathZone.cs`, `ROADMAP.md`, `AI_CONTEXT.md`, `CHANGELOG.md`.
- Verificación: compila (tipo `DeathZone` cargado con los campos nuevos) y la consola sin errores ni avisos. Revisado el YAML de `GamePlay`: un solo `DeathZone` (en `fondo`), `fondo` trigger en capa 0. **No se probó el daño en Play Mode:** el Editor sin foco no avanzó frames (`runInBackground` desactivado) y no se cambió esa configuración.
- Pendiente o riesgos:
  - Probar en Play Mode: caer a `fondo` baja la vida de 5 en 5 cada 2 s, muere solo al llegar a 0 y el otro jugador gana; `IslaGE` sigue transitable.
  - Confirmar los valores originales de daño con el equipo.
- Commit o rama: sin commit (no solicitado).

## 2026-12-12 — BB-007: zonas de muerte
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-007 (en revisión)
- Cambios:
  - `DeathZone.cs` reescrito: al entrar un jugador llama a `TakeDamage(float.MaxValue)` (muerte inmediata) y un `HashSet<PlayerControler>` evita matar dos veces al mismo jugador. Se eliminaron la corrutina de daño continuo y los campos `damagePerTick` y `tickInterval`.
  - `GamePlay`, objeto `fondo`: quitado el `MeshCollider` sólido; el `BoxCollider` trigger pasa de grosor 0 a 20 m en mundo (cara superior en y = -2,9, igual que antes); capa `Ground` → `Default` para que `GroundCheck` ya no lo cuente como suelo. Se conservan `MeshFilter`, `MeshRenderer` y `DeathZone`.
  - `GamePlay`, objeto `IslaGE`: quitado el componente `DeathZone`; su `MeshCollider` sólido (no trigger) no se tocó.
- Archivos modificados: `Assets/Scrips/Game/DeathZone.cs`, `Assets/Scenes/GamePlay.unity`.
- Verificación: compila y la consola quedó sin errores ni avisos. Se revisó el YAML guardado de `GamePlay`: queda un solo `DeathZone` (en `fondo`), `fondo` es trigger sin `MeshCollider` y `IslaGE` conserva su `MeshCollider` no trigger. **No se probó en Play Mode.**
- Pendiente o riesgos:
  - Probar en Play Mode que caer a `fondo` elimina al jugador y da la victoria al otro, y que `IslaGE` sigue siendo transitable.
  - Comprobar que ninguna superficie transitable queda por debajo de y = -2,9 y que nada dependía de que `fondo` fuera `Ground`.
  - `DeathZone.cs` estaba en una codificación que no era UTF-8 (BB-025); se reescribió en UTF-8 sin acentos.
  - Los datos antiguos `damagePerTick` y `tickInterval` ya no existen en el script.
- Commit o rama: sin commit (no solicitado). No se pudo ejecutar `git status` desde esta sesión.

## 2026-12-12 — Fase 3: verificación de BB-006 y BB-014
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-006 y BB-014 (en revisión); observación adicional sobre BB-001
- Cambios:
  - **Esta sesión no modificó código, escenas, prefabs, Build Settings, importadores ni ajustes**: solo verificó y documentó.
  - Los cambios de código ya estaban en el proyecto y no estaban registrados. Por las marcas de tiempo (no confirmado con `git diff`) son de una sesión anterior:
    - BB-006: `PlayerControler.playerID` es una propiedad que lee `PlayerID` al usarla (antes se copiaba en `Awake`, antes de que `PlayerInitialScript` asignara 1 y 2). `GameManager.PlayerDied` recibe el ID del jugador que murió: si es 1 carga `Win P2`, si no `Win P1`. Los dos cambios van juntos.
    - BB-014: `PlayerInitialScript.AsignarDispositivos` suelta los dispositivos que `PlayerInput` tomó al instanciar y los reparte: 2 o más mandos, un mando por jugador; 1 mando, J1 teclado y ratón y J2 el mando; sin mandos, solo J1 con teclado y ratón y un aviso.
- Archivos modificados: ninguno de código. Documentos: `ROADMAP.md`, `CHANGELOG.md` y `AI_CONTEXT.md`. Archivos de código revisados: `PlayerJoinScript.cs`, `PlayerControler.cs`, `GameManager.cs`, `PlayerID.cs`, `SceneEvents.cs`, `GestorEscena.cs`.
- Verificación:
  - Estado previo: Play Mode ya detenido; `Menu` abierta y sin cambios. `Assembly-CSharp.dll` compilado a las 4:10 p. m. con `AsignarDispositivos` incluido; `isCompiling=False`. Había 2 mandos virtuales conectados (`MandoVirtual1` #8 y `MandoVirtual2` #9), además de teclado y ratón.
  - **BB-014, asignación (Play Mode, 2 mandos):** el ID 1 (`Player 2(Clone)`) quedó con el mando #8 y el ID 2 (`Player 3(Clone)`) con el #9; esquema `Gamepad` en ambos, `user.valid=True`, acciones activas y `Move` enlazado solo a su mando (`MandoVirtual1` y `MandoVirtual2`). Sin el aviso `Cannot find matching control scheme`; consola sin errores ni avisos. Los esquemas de `PlayerInput.inputactions` son `Gamepad` y `Keyboard&&Mouse`, los que usa el código.
  - **BB-006 (Play Mode, 3 partidas seguidas desde `Menu` → `Looby` → `GamePlay`):** muere el ID 1 → `Win P2`; muere el ID 2 → `Win P1`; muere el ID 1 → `Win P2`. En cada partida los IDs eran 1 y 2 y `gameEnded` valía `False` al empezar. Consola sin errores ni avisos. Muerte provocada con `TakeDamage(1000)` y navegación con los eventos de `SceneEvents`: **no es una partida jugada**.
  - **BB-001 (observación):** las mismas 3 partidas seguidas terminaron bien, lo que cubre la partida 3 que quedó sin observar. Sigue en revisión: fue automatizado, sin input real.
  - Cómo se avanzó: `runInBackground=False` y el Editor sin foco no avanza frames. Se pausó el juego y se avanzó con `EditorApplication.Step()`, un frame por llamada. No se cambió ningún ajuste.
  - **Movimiento con entrada simulada: no concluyente.** Se puso el stick izquierdo del mando #8 a (0, 1) con `QueueStateEvent`; el dispositivo lo reflejó, pero `Move.ReadValue` y `moveInput` de `PlayerControler` siguieron en 0 y ningún jugador se movió en horizontal (ni con `InputSystem.Update()` forzado). Se atribuye a la combinación de Editor sin foco y en pausa, sin confirmar; no se probó que cada mando mueva a su personaje.
  - Al terminar: Play Mode detenido; `Menu` abierta, sin cambios sin guardar.
- Pendiente o riesgos:
  - **BB-014:** falta probar con entrada real que cada jugador se mueva con su dispositivo, las ramas de 1 mando y de teclado y ratón, y la pantalla dividida con dos jugadores a la vez. Con 1 mando o ninguno, el aviso `Cannot find matching control scheme` lo emite `PlayerInput` al instanciar y puede seguir apareciendo; se vio en una ejecución anterior con solo teclado y ratón, sin saber con qué versión del código.
  - **BB-006:** falta una partida real con dos jugadores (muerte por daño de armas o caída, no por `TakeDamage`). Se depende de que `PlayerInitialScript` asigne 1 y 2 tras `Instantiate`; cambiarlo sin revisar `PlayerDied` invierte el ganador.
  - BB-018 (HUD por cámara y un solo `AudioListener`) no se midió en `GamePlay` con los dos jugadores ya creados.
  - Los cambios de las Fases 1, 2 y 3 siguen sin commit; lo harás tú.
- Commit o rama: ninguno (no se hicieron operaciones de Git).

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
