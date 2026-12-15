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

## 2026-12-14 — CharacterSelect: texto de aviso solapado con la leyenda; BB-009 verificado y BB-013
- Autor/IA: Claude
- Tarea (ID del ROADMAP): arreglo de interfaz de `CharacterSelect` (sin ID; esa escena y sus scripts no están en el ROADMAP) y BB-013. BB-009: solo verificación.
- Cambios:
  - `CharacterSelect.unity`: el objeto `Canvas UI/Aviso` (mensajes 'Pulsa A o haz clic en COMENZAR' y 'Conecta un mando para el jugador 2') se solapaba unos 25 px con la fila de la `Leyenda` (Confirmar, Atrás y los botones A y B). Solo cambió su `anchoredPosition`, de (0, -478) a (490, -490): queda a la derecha de la leyenda, en su misma fila. Sin cambios de tamaño, fuente, texto ni scripts.
  - `BananaProjectile.cs`: campo serializado `lifeTime` (10 s por defecto) y `Destroy(gameObject, lifeTime)` en `Start` (BB-013). Los disparos que impactan no cambian.
  - BB-009: sin cambios de código. `Weapon.OnEnable` ya no rellena la munición; el arreglo ya estaba en el proyecto sin registrar.
- Archivos modificados: `Assets/Scenes/CharacterSelect.unity`, `Assets/Scrips/Armas/Banana/BananaProjectile.cs`, `ROADMAP.md`, `CHANGELOG.md`. Además, una captura de pantalla que Claude generó al diagnosticar dejó `Assets/Screenshots/` (`Screenshots.meta`, `screenshot-20261214-192203.png` y su `.meta`): no forma parte de la tarea y está pendiente de que el usuario autorice borrarla.
- Verificación:
  - `CharacterSelect`: se midieron en el Editor (modo Edición, sin entrar en Play) los límites de los glifos de todos los textos de `Canvas UI`, incluidas las dos variantes del aviso. Antes: 8 solapes texto-texto entre `Aviso` y la leyenda. Después: 0 solapes entre textos y ninguno del aviso sobre imágenes (el aviso ocupa x 192 a 788; la leyenda termina en x 144; sigue dentro del lienzo en 4:3). Escena guardada, consola sin errores ni avisos. **No se vio en Play Mode ni se comprobó a ojo**: la captura de la vista Game no se pudo ver desde esta sesión.
  - `BananaProjectile`: compila (consola sin errores), el campo `lifeTime` existe y `Banana.prefab` lo lee con 10. Se normalizaron los finales de línea (CRLF) y la sangría tras la edición. **No probado en Play Mode.**
- Pendiente o riesgos:
  - Decisión de diseño: `lifeTime` de 10 s (unos 200 m); la arena mide unos 330 m. Ajustable en el componente de `Banana.prefab`.
  - La posición del aviso es una propuesta: la causa de fondo es que la `Leyenda` (ancla abajo a la izquierda) tiene sus hijos con ancla centrada y desplazados 350 px a la derecha de su esquina; no se corrigió para no mover el diseño actual.
  - BB-008 (siguiente tarea P1 pendiente) no se hizo: cambia `Packages/manifest.json`, que requiere autorización, y es el paquete `unity-mcp` con el que se conecta la IA a Unity. F1-01 requiere un commit.
  - `CharacterSelect.unity`, `CharacterSelectController.cs` y `CharacterSelection.cs` no están documentados en `AI_CONTEXT.md` ni en el ROADMAP.
- Commit o rama: sin commit ni push.

## 2026-12-13 — BB-021: validación manual y cierre
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-021 (pasa de `En revisión` a `Hecho`)
- Cambios: solo documentación; se registra la validación del usuario y se cierra la tarea.
- Archivos modificados: `ROADMAP.md`, `CHANGELOG.md` y `AI_CONTEXT.md`.
- Verificación: el usuario probó manualmente y confirmó que todo funciona correctamente (no detalló dispositivos de entrada, resoluciones ni build). Antes, Claude auditó código, conexiones de botones, Build Settings y documentación en modo de solo lectura.
- Pendiente o riesgos: según las posiciones en píxeles del canvas de `Looby`, los botones podrían quedar cortados en resoluciones pequeñas como 1280×720 (cálculo, sin comprobación visual). `Player.prefab` tiene un cambio sin commit ajeno a BB-021; revisarlo por separado.
- Commit o rama: sin commit ni push.

## 2026-12-13 — BB-021: acceso a `Creditos` y regreso al menú
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-021 (pasa a `En revisión`)
- Cambios:
  - `ButtonScene.cs`: `TipoBoton.Creditos` (valor 4, al final del enum) y su `case`, que llama a `SceneEvents.Creditos()`. Los valores 0 a 3 no cambian, así que los botones serializados de `Looby`, `Win P1` y `Win P2` siguen igual.
  - `SceneEvents.cs`: evento `OnCreditos` y método `Creditos()`. `GestorEscena.cs`: suscripción y desuscripción de `OnCreditos` y `CargarCreditos()` (`SceneManager.LoadScene("Creditos")`).
  - `Looby.unity`: botón `Creditos` (clon de `Play` con el sprite `Button-Credits`, tipo `Creditos`, 400×242 en (656, -35)) y botón `VolverMenu` (clon de `Exit`, texto "Volver al menú", tipo `MenuPrincipal`, en (-733,9, -346,1), margen de texto de 16 px). Ambos quedan antes del `Panel` de opciones. Se comprobó que el `OnClick` de cada clon apunta a su propio `ButtonScene` y que los de `Play` y `Exit` no cambiaron.
  - `Creditos.unity`: cámara con fondo de color sólido; `UI Creditos` (`Canvas` Overlay, `ScaleWithScreenSize` 1920×1080) con título, subtítulo "Banana Boom", lista de recursos externos y botón `VolverMenu` (tipo `MenuPrincipal`, mismo estilo que `Exit`); objeto `changeScene` con `GestorEscena`; `EventSystem.firstSelectedGameObject` = `VolverMenu`.
  - Recursos acreditados (de sus archivos de licencia o readme y del `manifest.json`): DOTween (Daniele Giardini, Demigiant), Cartoon FX Remaster FREE (Jean Moreno), Kino Bloom (Keijiro Takahashi, MIT), paquetes de Unity y emojis de muestra de TextMesh Pro (EmojiOne). No se acreditan el skybox, la música ni los efectos de sonido porque no hay autor ni licencia documentados; no se escribió ningún nombre de integrante.
- Archivos modificados: `Assets/Scrips/Scene/ButtonScene.cs`, `Assets/Scrips/Scene/SceneEvents.cs`, `Assets/Scrips/Scene/GestorEscena.cs`, `Assets/Scenes/Looby.unity`, `Assets/Scenes/Creditos.unity`, `ROADMAP.md`, `CHANGELOG.md` y `AI_CONTEXT.md` (una frase del flujo). Sin archivos nuevos en `Assets` ni `.meta` nuevos. `Player.prefab` aparecía modificado a las 15:20 (hora local), antes de esta sesión, y no se tocó.
- Verificación (compilado y probado en Play Mode con clics de UI simulados; no es una prueba con input real):
  - Compila: consola sin errores ni avisos tras recompilar; por reflexión existen `OnCreditos`, `Creditos()` y `CargarCreditos`, y el enum conserva Jugar 0, MenuPrincipal 1, Looby 2, Exit 3, Creditos 4.
  - Play Mode desde `Menu` (Editor con foco): `Menu` → `Looby` (con `SceneEvents.Lobby()`), clic de UI en `Creditos` → `Creditos`, clic en `VolverMenu` → `Menu`, `Menu` → `Looby`, clic en `VolverMenu` de `Looby` → `Menu`, `Menu` → `Looby`, segundo clic en `Creditos` → `Creditos`. Cada cambio de escena fue el esperado.
  - Durante el recorrido: 1 suscriptor por evento (`OnCreditos`, `OnVolverMenu`, `OnLobby`, `OnJugar`, `OnExit`), 1 `AudioManager` tras cada regreso a `Looby`, música `lobby` sonando, 1 `AudioListener` activo en `Creditos`, `VolverMenu` seleccionado en `Creditos`; consola sin errores ni avisos.
  - Capturas de la vista Game (16:9) en Play Mode, guardadas en `Temp/BB021` (fuera de `Assets`): los botones nuevos se ven, el de `Creditos` no se solapa con `Play` y la lista de recursos cabe entera en `Creditos`.
  - El margen de 16 px del texto de ambos `VolverMenu` se añadió después de las capturas y solo se comprobó leyendo la propiedad.
- Pendiente o riesgos:
  - Sin probar: clic real con ratón, teclado o mando; tecla real en `Menu` (`PressAnyButtonn`); resoluciones distintas de la 16:9 de la vista Game; una build; y a oído el posible instante de sonido del segundo `AudioManager` al volver a `Looby`.
  - A decidir: el arte `Button-Credits` dice "Credits" en inglés; `Menu` no tiene `SceneMusic`, así que sigue la música de `Looby`; faltan los nombres del equipo y el origen y la licencia del skybox y del audio.
- Commit o rama: sin commit ni push.

## 2026-12-13 — BB-018: HUD por cámara y destello de daño independiente por jugador
- Autor/IA: Claude (continuación del trabajo de otra cuenta, que se interrumpió mientras preparaba las pruebas de resolución)
- Tarea (ID del ROADMAP): BB-018 (pasa a `Hecho`, aceptado por el usuario); cubre también el paso B de BB-017 (destello de pantalla)
- Cambios:
  - **Ya estaba en el proyecto, sin documentar** (sesión anterior; marcas de tiempo del 2026-12-13, hora local: `PlayerControler.cs` 13:35, `UIHitEffect.cs` 13:36, `Player 2.prefab` y `Player 3.prefab` 13:36; no se pudo ejecutar `git` desde el Editor). Esta sesión no modificó scripts, prefabs ni escenas: los revisó, los probó y documentó.
  - `UIHitEffect.cs`: `ShowDamage()` funde la `Image` `damagePanel` hasta alpha 0,4 (0,1 s) y la devuelve a 0 (0,3 s) con DOTween; un golpe seguido de otro reinicia el destello y `OnDisable` lo mata y deja alpha 0.
  - `PlayerControler.cs`: campo `_hitFlash` (`UIHitEffect`); `TakeDamage(float damage, bool showHitEffect = true)` llama a `_hitFlash.ShowDamage()` junto con el `hitEffect` solo si `showHitEffect` es `true`. `DeathZone` ya pasaba `false` (BB-017, paso A), así que el agua no genera destello.
  - `Player 2.prefab` y `Player 3.prefab` (los que usa `GamePlay`): `UICanvas` pasa de `Screen Space - Overlay` con `ConstantPixelSize` (según el diagnóstico) a `Screen Space - Camera` con `worldCamera` = la cámara de su propio jugador y `ScaleWithScreenSize` (referencia 960×1080, ajuste por altura); nuevo hijo `DamageFlash` (`Image` rojo RGBA 1, 0,1, 0,1, 0; anclada a toda la mitad; sin `Raycast Target`) con `UIHitEffect`, enlazado en `_hitFlash`; `Panel`, `WeaponUIManager` y la imagen de arma anclados a la esquina inferior (J1 izquierda, J2 derecha).
  - Decisiones respetadas: la barra de vida `World Space` sobre la cabeza no se tocó y no se añadió ninguna barra de vida en pantalla; no se modificaron controles ni cámaras.
- Archivos modificados en esta sesión: solo `ROADMAP.md` y `CHANGELOG.md`. Los archivos de código y prefabs de la lista anterior ya venían modificados (sin commit).
- Verificación (compilado y probado en Play Mode; no es una partida jugada):
  - Compila: consola sin errores de compilación (no se forzó una recompilación porque no había cambios pendientes). `GamePlay` quedó sin guardar cambios (`isDirty = False`).
  - `GamePlay` en Play Mode con ambos jugadores (ID 1 = `Player 2(Clone)`, ID 2 = `Player 3(Clone)`), solo teclado y ratón, con los tweens avanzados a mano (`Goto` a 0,1 s y 0,4 s) porque el Editor sin foco no avanza frames de forma fiable: golpe a J1 → alpha máximo J1 0,40 y J2 0,00; golpe a J2 → J1 0,00 y J2 0,40; ambos vuelven a 0 a los 0,4 s.
  - Agua: 10 ticks de `TakeDamage(0,25, false)` a cada jugador no crean ningún tween ni cambian el alpha. Dos golpes seguidos a J1 dejan un solo tween vivo.
  - Cada `UICanvas` apunta a la cámara de su propio jugador (J1 con `rect` 0–0,5 y J2 con 0,5–1; escala del canvas 0,667 a 1280×720).
  - Resolución (ventana Game; en cada jugador, el `DamageFlash` cubre exactamente su mitad y `Panel`, `WeaponUIManager` y la imagen de arma quedan dentro de ella): 1280×720 (escala 0,667, lógico 960×1080), 1920×1080 (1,000, 960×1080), 1366×768 (0,711, 960×1080), 1920×1200 16:10 (1,111, 864×1080), 1024×768 4:3 (0,711, 720×1080) y 2560×1080 21:9 (1,000, 1280×1080). La escala coincidió con alto de pantalla / 1080 en todas.
  - Una primera medición en tiempo real salió con valores cruzados (J2 con 0,40 tras golpear a J1): el Editor estaba en pausa y quedaban destellos pendientes de una prueba anterior. Se descartó y se repitió con el método de arriba, sin cruces.
  - **Prueba manual del usuario (2026-12-13):** indicó que BB-018 fue probado con resultados satisfactorios (sin detallar dispositivos ni qué casos probó).
- Pendiente o riesgos:
  - Sin probar por Claude: el destello con input real (puño y banana) y una partida jugada por dos personas; el superviviente a pantalla completa (no se midió con la cámara a 1×1 para no tocar las cámaras); una pantalla vertical.
  - `Coco`, `Papaya` y el gorila no llaman a `TakeDamage` y no destellan (ligado a F4-01). El aspecto del destello (alpha 0,4, 0,4 s en total) es un valor de diseño sin ajustar.
  - Restos sin retirar, que requieren autorización: la instancia de `UIHitEffect` en `GamageUI` de `GamePlay` (con `damagePanel` sin asignar, no hace nada) y los dos `Canvas` raíz vacíos. `Player 1` y `Player1 1` no tienen HUD por cámara ni destello, pero ninguna escena los usa.
  - BB-017 sigue en curso: falta confirmar el efecto de golpe (paso A) y el paso C (cambio de arma).
  - Efectos en el Editor: se creó y eliminó un tamaño temporal de la ventana Game (1920×1200); los tamaños `BB018_…` de la sesión anterior siguen en esa lista (ajustes del Editor). Play Mode quedó en pausa.
  - `AI_CONTEXT.md` no se actualizó (el alcance pedido fueron `ROADMAP.md` y `CHANGELOG.md`).
- Commit o rama: sin commit ni push.

## 2026-12-13 — BB-017 (parte de muerte) y BB-018 (`AudioListener`): cámaras, efecto de muerte y transición de victoria
- Autor/IA: Claude (continuación del trabajo de otra cuenta, que se interrumpió a mitad de la prueba de la muerte del jugador 2)
- Tarea (ID del ROADMAP): BB-017 (en curso; la parte de muerte queda hecha) y BB-018 (en curso; solo la parte del `AudioListener`)
- Cambios:
  - **Ya estaba en el proyecto, sin documentar** (sesión anterior; marcas de tiempo del 2026-12-13 entre las 13:03 y las 13:05; esta sesión solo lo revisó): `PlayerControler.cs` (`_isDead`/`IsDead`, `Die`, `Freeze`, `RemoveCamera`, `TakeFullScreen`: el jugador muerto queda inmóvil, invisible y sin controles y conserva su cámara hasta que `GameManager` la retira); `GameManager.cs` (`deathEffectTime` = 1,6 s, `fullScreenTime` = 1 s, corrutina `EndMatch`, reinicio de `gameEnded` en cada `sceneLoaded`, `DontDestroyOnLoad`); `PlayerJoinScript.cs` (la clase `PlayerInitialScript` desactiva el `AudioListener` del jugador 2).
  - `GameManager.cs`: `EndMatch` ahora recorre a los jugadores en dos pasadas: primero `RemoveCamera` en los muertos y después `TakeFullScreen` en los vivos. Antes dependía del orden de `FindObjectsByType` y, según el orden, podía haber dos `AudioListener` activos durante un instante.
  - `DeathZone.cs`: el bucle `DamageOverTime` termina cuando `player.IsDead` (antes seguía ejecutándose cada frame para un jugador muerto hasta cambiar de escena; `TakeDamage` ya lo ignoraba, así que no cambia el comportamiento visible).
- Archivos modificados: `Assets/Scrips/Game/GameManager.cs` (solo el método `EndMatch`), `Assets/Scrips/Game/DeathZone.cs` (2 condiciones), `ROADMAP.md` y `CHANGELOG.md`. No se tocaron controles, HUD, prefabs, escenas ni ajustes del proyecto. Se cargaron `GamePlay` y `Menu` en el Editor sin guardar ninguna (el Editor quedó en `Menu`).
- Verificación (revisado, compilado y probado en Play Mode; no es una partida jugada):
  - Compila sin errores ni avisos. No se pudo ejecutar `git` desde el Editor (el repositorio está en la carpeta superior del proyecto), así que el alcance de los cambios previos se dedujo por marcas de tiempo y lectura del código.
  - Play Mode, 3 partidas seguidas cargando `GamePlay` directamente, con la muerte provocada con `TakeDamage(9999)`: (1) muere J2: efecto con las dos cámaras en media pantalla y `Win P1`; (2) muere J1: a los 0,5 s y 1,4 s la cámara del caído sigue activa en 0,5×1,0; a los 1,9 s la cámara del caído está desactivada, J2 está en 1,0×1,0 con su `AudioListener` activo, y a los 3,2 s se carga `Win P2`; (3) muere J2: lo mismo con J1 a pantalla completa. En todos los instantes medidos había exactamente 1 `AudioListener` activo. Al inicio de cada partida: J1 en 0,5×1,0 con su `AudioListener`, J2 en 0,5×1,0 sin él, y un solo `GameManager`.
  - Consola sin errores. Avisos ya conocidos y sin relación: `SceneMusic: no hay AudioManager` (la partida no se inició desde `Looby`), `Cannot find matching control scheme for Player 3(Clone)` y `El jugador 2 no tiene controles` (solo teclado y ratón; BB-014).
  - **Pruebas manuales del usuario (2026-12-13):** confirmó que las correcciones de cámaras, efectos de muerte y transición de victoria funcionan correctamente para ambos jugadores. No indicó con qué dispositivos ni si probó el efecto de golpe.
- Pendiente o riesgos:
  - BB-017 sigue en curso: falta confirmar el efecto de golpe (`hitEffect`, paso A), el paso B (destello con `UIHitEffect`) y el paso C (cambio de arma).
  - BB-018 sigue en curso: falta el HUD por cámara. Diagnóstico y propuesta en `ROADMAP.md` (Notas de la Fase 5); no se implementó nada.
  - Sin probar: el ciclo `Win → Menu → Looby → GamePlay`; muerte simultánea de ambos jugadores (nadie queda a pantalla completa y la pantalla se queda en negro hasta la escena de victoria); el efecto de muerte completo puede durar hasta ~2,5 s y se corta a los 1,6 s.
  - `AI_CONTEXT.md` no se actualizó (el alcance pedido fueron `ROADMAP.md` y `CHANGELOG.md`).
- Commit o rama: sin commit ni push.

## 2026-12-13 — BB-017, paso A: efectos de daño y muerte en ambos jugadores
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-017 (en curso; solo el paso A)
- Cambios:
  - `Player 2.prefab` y `Player 3.prefab`: `PlayerControler.hitEffect` = `CFXR Hit A (Red)` (antes vacío en ambos).
  - `Player 3.prefab`: `PlayerControler._deathEffect` = `CFXR2 Skull Head Alt`, el mismo que ya tenía `Player 2` (antes vacío, el jugador 2 moría sin efecto).
  - `PlayerControler.cs`: `TakeDamage(float damage)` pasa a `TakeDamage(float damage, bool showHitEffect = true)`; el `hitEffect` solo se instancia si `showHitEffect` es `true`. El resto (vida, barra, muerte) no cambia.
  - `DeathZone.cs`: llama a `player.TakeDamage(damagePerSecond * elapsed, false)` y se actualizó el comentario de `damageInterval`. El daño sigue aplicándose cada 0,1 s para que la barra baje con suavidad, pero sin instanciar un efecto por cada paso (habrían sido unos 10 por segundo por jugador dentro del agua, cada uno con su luz puntual y durando 1 s).
  - `Punch` y `BananaProjectile` no se modificaron: usan el valor por defecto y siguen mostrando el efecto en cada impacto.
  - Los asignados son los mismos GUID que ya usaban `Player.prefab` (`hitEffect`) y `Player 2.prefab` (`_deathEffect`). En los prefabs solo cambiaron esas líneas del YAML (no se abrió ningún prefab en el Editor); el `.cs` conservó BOM y finales CRLF.
- Archivos modificados: `Assets/Prefabs/Player/Player 2.prefab` (1 línea), `Assets/Prefabs/Player/Player 3.prefab` (2 líneas), `Assets/Scrips/Player/PlayerControler.cs` (firma de `TakeDamage`, su comentario y la condición del efecto), `Assets/Scrips/Game/DeathZone.cs` (1 llamada y 2 líneas de comentario), `ROADMAP.md` y `CHANGELOG.md`. No se tocó `GamePlay.unity` ni ninguna otra escena.
- Verificación (revisado y compilado; **no probado en Play Mode**):
  - Compila (`scriptCompilationFailed = False`); la firma nueva se leyó por reflexión (`showHitEffect` opcional, valor por defecto `true`).
  - Referencias leídas con la serialización de Unity: en `Player 2` y `Player 3`, `hitEffect` y `_deathEffect` apuntan a los prefabs CFXR indicados (ambos con `CFXR_Effect.clearBehavior` = Destroy); `_healthbar`, `jumpClip` y `_maxHealth` siguen como estaban; 0 scripts perdidos en los dos prefabs.
  - Ningún prefab, escena, asset ni animación tiene un evento serializado que llame a `TakeDamage`, así que el cambio de firma no rompe nada serializado.
  - Consola: sin errores; solo avisos de `unity-mcp` («Port 6400 not released yet after reload») por la recarga de scripts. No se pudo ejecutar `git diff` desde el Editor: el alcance de los cambios se comprobó por las coincidencias exactas del texto reemplazado.
- Pendiente o riesgos:
  - **Falta verlo en Play Mode con input real:** un efecto por golpe y por banana en ambos jugadores; que dentro del agua baje la vida sin efectos repetidos; que ambos jugadores muestren el efecto de muerte; y que el efecto `Hit A` (lleva una luz puntual) no cause caídas de rendimiento con dos jugadores golpeándose. Claude no puede juzgar el aspecto visual.
  - **Decisión de diseño:** el agua ya no muestra efecto de daño, solo la barra de vida. Si se quiere una señal en el agua, hay que añadirla aparte.
  - **Sin hacer de BB-017:** paso B (destello de pantalla, `UIHitEffect`, ligado a BB-018) y paso C (animación de cambio de arma, `WeaponEffects`); requieren confirmar el diseño.
  - `AI_CONTEXT.md` no se actualizó (el alcance pedido fueron `ROADMAP.md` y `CHANGELOG.md`).
- Commit o rama: sin commit ni push.

## 2026-12-12 — Clips de efectos importados y asignados (BB-011, parcial)
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-011 (en curso)
- Cambios:
  - Carpeta nueva `Assets/Clips/SFX/` con 5 WAV aportados por el usuario con su nombre definitivo (PCM de 16 bits, 44,1 kHz): `SFX_Banana_Shoot` (1,10 s, estéreo), `SFX_Banana_Impact` (0,10 s), `SFX_Punch_Swing` (0,17 s), `SFX_Punch_Impact` (0,12 s) y `SFX_Player_Jump` (0,43 s), estos cuatro en mono. Los copió el usuario al proyecto; Unity los importó con los ajustes por defecto, que no se tocaron.
  - `DataBanana.asset`: `fireClip` = `SFX_Banana_Shoot` e `impactClip` = `SFX_Banana_Impact`.
  - `DataPunch.asset`: `fireClip` = `SFX_Punch_Swing` e `impactClip` = `SFX_Punch_Impact`.
  - `Player 2.prefab` y `Player 3.prefab`: `PlayerControler.jumpClip` = `SFX_Player_Jump`.
  - Los cuatro clips de arma van en los `WeaponData` y no en los prefabs porque ahí están sus campos; esos dos assets solo los referencian `Player 2` y `Player 3` (comprobado con las dependencias de los assets), así que el efecto queda limitado a los dos prefabs autorizados. `DataCoco` y `DataPapaya` siguen sin clips.
  - Las claves `fireClip`, `impactClip` y `jumpClip` aún no existían en el YAML (los scripts las añadieron antes y los assets no se habían vuelto a guardar), así que se insertaron como líneas nuevas; no se reemplazó ningún valor existente. Se conservaron los finales CRLF.
- Archivos modificados: `Assets/ScriptableObjects/Weapon/DataBanana.asset` (+2 líneas), `DataPunch.asset` (+2), `Assets/Prefabs/Player/Player 2.prefab` (+1) y `Player 3.prefab` (+1). Nuevos: `Assets/Clips/SFX/` (carpeta, 5 WAV y sus `.meta`). Documentos: `ROADMAP.md`, `CHANGELOG.md`, `AI_CONTEXT.md`.
- Verificación (revisado; **no probado en Play Mode ni a oído**):
  - Los 5 WAV: cabecera RIFF/WAVE y `ffprobe` correctos; el MD5 de cada copia en el proyecto coincide con el del original; sin duplicados (9 `AudioClip` en el proyecto: 4 MP3 y 5 WAV).
  - Leído con la serialización de Unity, no con el texto: en `Player 2` y `Player 3`, `Punch` → `DataPunch` (`FireClip` = `SFX_Punch_Swing`, `ImpactClip` = `SFX_Punch_Impact`), `BananaGun` → `DataBanana` (`FireClip` = `SFX_Banana_Shoot`, `ImpactClip` = `SFX_Banana_Impact`) y `PlayerControler.jumpClip` = `SFX_Player_Jump`. Sin scripts perdidos en los dos prefabs.
  - `git diff`: los dos `.asset` cambian solo en +2 líneas cada uno; en cada prefab solo se añadió la línea `jumpClip` (sus demás cambios sin commitear vienen de la sesión anterior). `Player 1`, `Player2` y `Player1 1` no referencian ningún clip nuevo. El resto de `git status` es el mismo que antes de empezar.
  - Consola: sin errores. Un aviso de Unity sobre `Assets/Prefabs/Player/Player.prefab` ("parece tener conflictos de merge"): ese archivo no está modificado en git (fecha de junio) y no se tocó ni se investigó.
- Pendiente o riesgos:
  - **El audio NO está validado:** falta escuchar que cada clip corresponde a su sonido, probar con input real en Play Mode y comprobar el volumen del control `Sfx`. Claude no puede escuchar audio: las duraciones solo son coherentes con los nombres.
  - La licencia de los 5 clips no se verificó (los eligió el usuario).
  - `SFX_Banana_Shoot` es el único estéreo; no se cambió.
- Commit o rama: sin commit ni push.

## 2026-12-12 — Conexión de los efectos de sonido, sin clips todavía (BB-011, parcial)
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-011 (en curso)
- Cambios:
  - `WeaponData.cs`: campos `fireClip` e `impactClip` y sus propiedades de lectura.
  - `BananaGun.cs`: reproduce `FireClip` al crear el proyectil y le pasa `ImpactClip`.
  - `BananaProjectile.cs`: campo `impactClip`, que suena solo al golpear a un jugador.
  - `Punch.cs`: `FireClip` en `Fire()` e `ImpactClip` en `ApplyHit()`.
  - `PlayerControler.cs`: campo `jumpClip`, que suena en `HandleJump()` solo si el salto ocurre (no en trampolines).
  - `Player 2.prefab` y `Player 3.prefab`: `DataPunch` asignado al `weaponData` de `Punch` (1 línea en cada uno). Sus daño (5), cadencia (0,5) y empuje (15) coinciden con los valores que se usaban.
  - Todas las llamadas usan `AudioManager.Instance.PlaySFX(clip)`, con comprobación de `Instance`; `PlaySFX` ignora clips nulos. No se crearon ni asignaron clips.
- Archivos modificados: los 5 scripts y 2 prefabs citados, `ROADMAP.md`, `CHANGELOG.md`, `AI_CONTEXT.md`.
- Verificación:
  - Compila. Comparados byte a byte antes y después: en scripts y prefabs solo cambian las líneas previstas; se conservan la codificación (incluidos los 2 archivos no UTF-8 y el BOM de `PlayerControler.cs`) y los finales CRLF. Por hashes de `Assets`, `ProjectSettings` y `Packages`, ningún otro archivo cambió.
  - En ambos prefabs: `Punch` → `DataPunch`, `BananaGun` → `DataBanana`, sin scripts perdidos, campos de audio vacíos.
  - Play Mode, con `AudioManager` (desde `Menu`) y sin él (desde `GamePlay`), con métodos invocados desde código: puñetazo 50 → 45, disparo 10 → 9 balas, impacto de banana 5 de daño y salto `jumpCount` 1. Sin errores en consola; solo avisos ya conocidos.
- Pendiente o riesgos:
  - **El audio NO está validado:** con los clips vacíos no suena nada y la prueba solo demuestra que las llamadas no rompen el juego.
  - Conseguir 5 clips con licencia adecuada, asignarlos (`DataBanana`, `DataPunch` y `jumpClip` en los dos prefabs) y probar a oído con input real, incluido el volumen del control `Sfx`.
- Commit o rama: sin commit ni push.

## 2026-12-12 — Fuente `Sfx` sin clip y `PlaySFX(AudioClip)` (BB-011, parcial)
- Autor/IA: Claude
- Tarea (ID del ROADMAP): BB-011 (en curso: pasos 1 y 2 hechos; **la conexión de efectos de sonido sigue pendiente**)
- Cambios:
  - `Assets/Scenes/Looby.unity`: en la fuente `Sfx` del `AudioManager` (grupo `Sfx`), `m_Resource` pasó de `Ambientselva` a `{fileID: 0}` y `m_PlayOnAwake` de `1` a `0`. Son las únicas 2 líneas que cambiaron (edición de texto, comparada línea a línea antes y después); las fuentes `Music` y `Ambient` no se tocaron.
  - `Assets/Scrips/Audio/AudioManager.cs`: nueva `PlaySFX(AudioClip clip)`, que sale sin hacer nada si `sfxSource` o `clip` son nulos y si no llama a `sfxSource.PlayOneShot(clip)`. `PlaySFX()` sin parámetros se dejó como estaba (usa `sfxSource.clip`, ahora nulo).
  - Documentación: `ROADMAP.md` (BB-011 de `Pendiente` a `En curso` y nota en la Fase 4), `AI_CONTEXT.md` (arquitectura de audio, BB-011 en problemas conocidos y una trampa nueva) y esta entrada.
  - **No se conectó ningún efecto** a disparo, daño ni salto; `PlayerControler`, `BananaGun` y `Punch` no se modificaron.
- Archivos modificados: `Assets/Scenes/Looby.unity`, `Assets/Scrips/Audio/AudioManager.cs`, `ROADMAP.md`, `CHANGELOG.md`, `AI_CONTEXT.md`.
- Verificación (compila sin errores; Play Mode desde `Menu`, saltando de escena con `SceneEvents` y avanzando frames con `Step()`; Editor sin foco; sin mandos):
  - **Fuentes en `Looby`:** `Music` = `lobby` (suena, bucle), `Ambient` = `Ambientselva` (suena, bucle), `Sfx` = sin clip y sin sonar. En total suena 1 `lobby` y 1 `Ambientselva` (antes sonaban 2 `Ambientselva`).
  - **Cambio de escena:** en `GamePlay` la música pasa a `GamePlay(Instrumental)` y la ambientación sigue sin reiniciarse (su tiempo continúa: ~28 s en `GamePlay`, ~34 s en `Win P1`, ~41 s al volver a `Looby`); `Sfx` sigue en silencio. Al volver a `Looby` la música vuelve a `lobby` y quedan 1 `lobby` y 1 `Ambientselva` sonando.
  - **`PlaySFX(AudioClip)`:** con `null` no lanza excepción ni suena nada; con `ClipWin` pone `Sfx.isPlaying` en verdadero sin cambiar `sfxSource.clip` (sigue nulo) y `StopSFX()` lo detiene; con `sfxSource` nulo (objeto temporal inactivo) no lanza excepción. Estas llamadas de prueba no se dejaron en el código.
  - **Re-entrada a `Looby`:** el segundo `AudioManager` aparece (6 fuentes en total durante ese frame, 2 `AudioManager`), y al avanzar un frame se destruye: queda 1 `AudioManager`, 3 fuentes, y sigue siendo el original (mismo id de fuente). La fuente `Sfx` del duplicado ya no tiene clip.
  - **Consola:** sin errores. Avisos: los conocidos de BB-014 (`Cannot find matching control scheme…`, `El jugador 2 no tiene controles…`) y uno de Unity sobre leer `time` de la fuente `Sfx` sin clip, causado por mi propia sonda de prueba, no por el juego.
  - Al terminar: Play Mode detenido y `Menu` abierta sin cambios sin guardar.
- Pendiente o riesgos:
  - **Conectar los efectos** (disparo, daño, salto) y conseguir los clips: no hay ningún efecto de sonido en el proyecto. Requiere autorización para tocar `PlayerControler` y las armas.
  - **Sin confirmar a oído:** el `AudioManager` duplicado de cada re-entrada a `Looby` vive un frame con `Music` y `Ambient` en `PlayOnAwake`; podría producir un chasquido o un instante de sonido. En el Editor sin foco `isPlaying` no sirvió para decidirlo (tampoco marcaba las fuentes vigentes como sonando). Se arreglaría fuera de este alcance (por ejemplo, evitando que el duplicado arranque sus fuentes); hay que escucharlo o probar una build.
  - **`PlaySFX()` sin parámetros** queda sin uso y con clip nulo; conviene retirarla o cambiarla cuando se conecten los efectos.
- Commit o rama: sin commit (no se pidió).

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
