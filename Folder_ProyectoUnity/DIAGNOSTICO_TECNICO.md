# DIAGNÓSTICO TÉCNICO — BANANABOOM

> **Auditoría de solo lectura** del proyecto Unity `BANANABOOM` (también aparece como *Banana Boom* y, en un `Debug.Log`, como *banana bugs*).
> Fecha de la auditoría: **2026-12-12**.
> Este documento está pensado como **contexto técnico para cualquier IA o desarrollador** (Claude, ChatGPT, Gemini, Codex, etc.) que continúe el proyecto sin perder información.
> **Ningún script, escena, prefab, paquete ni ajuste del proyecto fue modificado.** El único archivo creado es este documento.

---

## 0. Ficha del proyecto

| Dato | Valor | Cómo se obtuvo |
|---|---|---|
| Nombre de producto | `BANANABOOM` (company `DefaultCompany`, versión `0.1.0`) | ProjectSettings |
| Unity | `6000.0.56f1` (Unity 6.0) | `ProjectVersion.txt` |
| Render pipeline | URP `17.0.4` (asset `PC_RPAsset`) | Editor |
| Espacio de color | Linear | Editor |
| Plataforma activa | Windows Standalone 64-bit, backend Mono | Editor |
| Input | Input System `1.14.2`; `Active Input Handling = Both` (valor 2, funcionan `Input` legacy e Input System) | ProjectSettings |
| Ruta local del proyecto | `C:\Users\USER\Desktop\Banana-Boom\Folder_ProyectoUnity` | Editor |
| Repositorio Git | **En la carpeta padre** `Banana-Boom/.git` (no en la raíz de Unity). Remoto: `https://github.com/sarluni-sarloon/Banana-Boom.git`, rama `master`. El único registro del reflog es un `clone` del 2026-06-09 | Lectura de `.git` |
| Otras carpetas del repo | `Folder_DiagramaClases/` (`BananaBoom2.mdj` de StarUML + `UCL2.png`): diagrama de clases con la intención de diseño | Lectura de archivos |
| Tipo de juego (inferido) | Juego **local de 2 jugadores con pantalla dividida**, en 3D con vista en tercera persona, arena de islas flotantes, armas con proyectiles (banana), un gorila NPC que persigue y empuja, zonas de daño y trampolines | Inferido del código y las escenas |
| Último trabajo visible | Un ícono de arma se llama `Captura de pantalla 2025-12-06 140002` → el trabajo activo llegó al menos hasta **diciembre de 2025** | Inferido (indicio, no prueba) |

> Nota sobre fechas de archivos: todos los `.cs` tienen fecha de modificación `2026-06-08` porque el repositorio se **clonó** el 2026-06-09. **No** indican cuándo se escribió cada script.

---

## 1. Metodología, alcance y límites (LEER ANTES DE CONFIAR EN EL DOCUMENTO)

### 1.1 Qué se hizo
La auditoría se hizo con el **Editor de Unity abierto** y la escena `GamePlay` ya cargada, usando consultas de **solo lectura**:

- Lectura completa del código fuente de los 33 scripts propios (`Assets/Scrips/**`).
- Lectura de YAML de escenas (sin abrirlas) para contar GameObjects, scripts usados y eventos de botones.
- Inspección de valores serializados de prefabs y de la escena activa con `SerializedObject` (solo lectura).
- Consultas a `AssetDatabase` (dependencias, assets huérfanos), `ProjectSettings`, `manifest.json` y lista de paquetes.
- `Physics.Raycast` en **modo Edición** contra la geometría ya cargada (para saber sobre qué caen los puntos de aparición).
- Lectura de la consola del Editor y de `.git` (rama, reflog).

### 1.2 Qué NO se hizo (límites reales)
- **No se entró en Play Mode.** Nada de lo descrito como «funciona» fue visto ejecutándose.
- **No se hizo ninguna build** ni se probó en dispositivo.
- **No se ejecutaron tests** (no existen tests propios) ni se usó el Profiler.
- No se abrieron ni guardaron escenas (la escena activa `GamePlay` tenía `isDirty = false` antes y después).
- Las cifras de memoria/rendimiento son **estimaciones teóricas**, no mediciones.
- No se analizó el contenido visual de `UCL2.png`; del `.mdj` solo se extrajeron nombres de clases y operaciones.
- El buffer de la consola del Editor mostró **0 errores y 1 warning** (de código de terceros) al momento de leerlo, pero ese buffer puede no incluir historial anterior.

### 1.3 Niveles de evidencia usados en este documento
| Etiqueta | Significado |
|---|---|
| **E1** | Verificado leyendo código o archivos de configuración (texto exacto). |
| **E2** | Verificado consultando el Editor: valores serializados reales, jerarquía, raycast en modo Edición, dependencias de AssetDatabase. |
| **E3** | **Hipótesis razonable que requiere Play Mode o Build** para confirmarse. No se presenta como hecho. |

Cuando este documento dice **«implementado»** significa «el código/configuración existe y es coherente», **no** «probado en ejecución».

### 1.4 Severidades
| Icono | Severidad | Criterio |
|---|---|---|
| 🔴 | Crítica | Rompe el bucle de juego o impide jugar/rejugar. |
| 🟠 | Alta | Afecta mucho a jugabilidad, builds o colaboración; o es una bomba latente en lógica central. |
| 🟡 | Media | Defecto o funcionalidad incompleta con impacto acotado; deuda que conviene resolver pronto. |
| 🔵 | Baja | Higiene, convenciones, cosmética o riesgo menor. |

---

> **Actualización al completar el documento:** las secciones 3 a 13 se redactaron volviendo a ejecutar las consultas. La consola mostraba entonces errores y un warning de una ejecución previa en Play Mode (BB-014, BB-019, BB-023); esta auditoría no inició Play Mode.

## 2. Resumen ejecutivo

**Estado general:** el proyecto **compila** (`scriptCompilationFailed = False`) y tiene el **esqueleto completo de un juego** (Menú → Lobby → Partida → Pantalla de victoria → Menú). Hay **un solo arma realmente funcional** (BananaGun), un enemigo NPC (gorila), zonas de daño, trampolines y audio con mezclador. Sin embargo hay **31 hallazgos** (2 críticos, 7 altos, 13 medios, 9 bajos; BB-014 subió a alta por la evidencia de consola), y varias funcionalidades de diseño están **comentadas, vacías o sin conectar**.

### 2.1 Semáforo por área
| Área | Estado | Comentario breve |
|---|---|---|
| Compilación | 🟢 | Sin errores de compilación; 1 warning en código de terceros (CFXR). |
| Bucle de partida (Menú→Win) | 🔴 | La **segunda partida no terminaría** (BB-001) y hay una entrada de escena obsoleta en Build Settings (BB-003). |
| Movimiento / salto | 🔴 | El `GroundCheck` solo reconoce la capa `Ground` y los puntos de aparición están sobre capa `Default` (BB-002). |
| Combate / armas | 🟠 | Solo BananaGun funciona; Punch es un stub; Coco y Papaya están comentadas (BB-005, BB-009). |
| IA del gorila | 🟠 | Lógica completa pero ineficiente y ruidosa en logs (BB-010); NavMesh no validable sin Play (BB-015). |
| Zonas de muerte | 🟠 | Una `DeathZone` es inoperante y la otra tiene grosor 0 y daño lento (BB-007). |
| Audio | 🟡 | Hay música y sliders, pero **ningún SFX** y un clip de 1 hora (BB-004, BB-011). |
| UI / HUD | 🟡 | Barra de vida e ícono de arma; no hay contador de balas ni feedback de daño conectado. |
| Controles / multijugador local | 🟠 | Ambos prefabs arrancan con esquema `Gamepad`; la consola registró un jugador sin esquema (BB-014). |
| Configuración / paquetes | 🟠 | `manifest.json` con ruta absoluta local (BB-008); varios paquetes sin uso (BB-028). |
| Higiene del repositorio | 🟡 | 75 MB de assets sin referencia, prefabs legacy con scripts perdidos (BB-016). |
| Rendimiento | ❓ | **No medido.** Riesgos identificados estáticamente (BB-004, BB-010, BB-020). |

### 2.2 Los 10 hallazgos más importantes (orden recomendado de atención)
1. **BB-001** 🔴 `GameManager.gameEnded` nunca se reinicia y el objeto es `DontDestroyOnLoad`: tras la primera partida, las siguientes no detectan la muerte.
2. **BB-002** 🔴 El `GroundCheck` solo mira la capa `Ground`; ambos *spawns* aterrizan en objetos de capa `Default` → `isGrounded` falso, el contador de saltos no se reinicia.
3. **BB-003** 🟠 Build Settings: el GUID de `Win P2` no coincide con el real, y `SampleScene` apunta a un archivo inexistente.
4. **BB-006** 🟠 El ID del jugador se lee en `Awake` antes de asignarse; el ganador sale correcto solo porque **dos errores se compensan**.
5. **BB-007** 🟠 Zonas de muerte: `IslaGE` no es trigger (nunca dispara) y `fondo` tiene grosor 0 y mata en ~20 s.
6. **BB-004** 🟠 `lobby.mp3` dura ~1 hora, 57 MB, `DecompressOnLoad` (≈ 640 MB de RAM estimados).
7. **BB-005** 🟠 El ciclo de armas incluye `Punch` (no hace nada) y existen armas comentadas.
8. **BB-008** 🟠 `manifest.json` contiene `file:C:/Users/USER/Downloads/...` (no portable).
9. **BB-009** 🟡 Cambiar de arma rellena la munición (exploit).
10. **BB-010** 🟡 Cola de persecución del gorila: reconstruye la cola y escribe logs **cada frame**.

> Ninguna de estas correcciones se aplicó. Ver el plan ordenado en la sección 12.

---

## 3. Arquitectura y flujo

`Menu` (cualquier tecla) → `Looby` (Jugar / Salir, sliders de audio) → `GamePlay` → `Win P1` o `Win P2` (botón) → `Looby`.

- **Navegación:** `ButtonScene` → eventos estáticos de `SceneEvents` → `GestorEscena` → `SceneManager.LoadScene`. `PressAnyButtonn` y `GameManager` cargan escenas directamente.
- **Persistentes (`DontDestroyOnLoad`):** `GameManager` (nace en `GamePlay`) y `AudioManager` (nace en `Looby`).
- **Aparición:** `PlayerInitialScript` (archivo `PlayerJoinScript.cs`) instancia `Player 2.prefab` como jugador 1 y `Player 3.prefab` como jugador 2, avisa al gorila con `transPlayer` y apaga la cámara de escena.
- **Armas:** `WeaponManager` recorre una lista circular propia (`CircularList`) de hijos `Weapon`; los datos vienen de `WeaponData` (ScriptableObject).
- **IA:** `GorillaAI` con `NavMeshAgent`, 5 puntos de patrulla y una cola de persecución propia (`QueuePersecution`).

## 4. Escenas, prefabs y GameObjects

| Escena | GameObjects | Componentes propios |
|---|---|---|
| Menu | 8 | `GestorEscena`, `PressAnyButtonn` |
| Looby | 42 | `AudioManager`, `SceneMusic`, `SliderAudioController`, `GestorEscena`, 2 `ButtonScene` |
| GamePlay | 198 | `GameManager`, `GestorEscena`, `GorillaAI`, `PlayerInitialScript`, `SceneMusic`, `UIHitEffect` |
| Win P1 / Win P2 | 13 / 12 | `GestorEscena`, `SceneMusic`, `ButtonScene` |
| Creditos | 3 | ninguno |

- Prefabs de jugador activos: `Player 2` y `Player 3`. Sin uso desde el build: `Player`, `Player 1`, `Player1 1`, `Coconut`, `Papaya` (`Player2.prefab` no tiene componentes relevantes).
- En `GamePlay` no se detectaron componentes con script perdido.

## 5. Scripts

33 archivos en `Assets/Scrips` (Armas, Audio, Camera, Game, Gorilla, Player, Scene, SO, UI). `CoconutProjectile`, `PapayaBomb` y `Enredaderas` están **completamente comentados**. `Punch.Fire()` solo escribe un log. `CoconutCurve`, `WeaponEffects` y `DebugPhysics` no forman parte del bucle de juego verificado.

## 6. Controles y cámaras

Acciones de `PlayerInput.inputactions` (8 conectadas en ambos prefabs):

| Acción | Gamepad | Teclado y ratón |
|---|---|---|
| Move | stick izquierdo | WASD |
| Look | stick derecho | ratón |
| Jump / Run | sur / este | espacio / Shift |
| Disparar / Recargar | RB / LB | clic izquierdo / R |
| Arma siguiente / anterior | RT / LT | E / Q |

- `PlayerInputManager` en `GamePlay`: máximo 2, unión manual, `SplitScreen = true`. Los jugadores se crean con `Instantiate`.
- Cada prefab trae su `Camera` (rect completo en el prefab), `AudioListener` y `CameraController` (tercera persona, sin Cinemachine; inclinación -40° a 60°).

## 7. Físicas, colliders y NavMesh

- Gravedad -9.81, paso fijo 0.02 s, todas las capas colisionan entre sí.
- `GamePlay`: 168 colliders (162 `Default`, 6 `Ground`); 159 `MeshCollider` (138 no convexos).
- Jugador: `Rigidbody` masa 1, rotación congelada, interpolado, detección continua; `MeshCollider` convexo. `GroundCheck`: rayo de 1 m desde el pivote, solo capa `Ground`.
- Trampolines: 6 objetos `Jumperw` (trigger, tag `Jumpers`).
- NavMesh cargada: 80 vértices; los 5 puntos de patrulla están a 1.1 m o menos de ella.

## 8. Audio y UI

| Clip | Duración | Importación |
|---|---|---|
| `lobby.mp3` | 3653 s | DecompressOnLoad (unos 614 MB en PCM, estimado) |
| `GamePlay(Instrumental).mp3` | 157 s | DecompressOnLoad |
| `ClipWin.mp3` | 137 s | DecompressOnLoad |
| `Ambientselva.mp3` | 59 s | DecompressOnLoad |

Mezclador con grupos Master, Music, Sfx y Ambient, y sus 4 parámetros expuestos coinciden con `AudioData`. HUD: barra de vida (WorldSpace) e ícono de arma (ScreenSpaceOverlay).

## 9. Paquetes, configuración, referencias y Git

- Standalone, Mono, .NET Standard 2.0, Direct3D11, niveles de calidad `Mobile` y `PC` (activo), vSync 0, ventana 1024x768 no redimensionable.
- Paquetes sin assets en el grafo del build: `unity-mcp`, `cinemachine`, `collab-proxy`, `feature.2d`, `ide.rider`, `ide.visualstudio`, `multiplayer.center`, `test-framework`, `timeline`, `visualscripting`. Los paquetes de IDE y herramientas no necesitan aparecer ahí: esto no prueba por sí solo que sobren.
- Assets sin referencia desde el build: 538 archivos, 75 MB (36 MB en `Assets/Scenes`, sobre todo NavMesh antiguas; 35.5 MB en `JMO Assets`).
- Git: repositorio en la carpeta padre, rama `master`, commit del clon `84cb293`; `.gitignore` de Unity presente; no hay `.gitattributes`, `README` ni `LICENSE`. **No se ejecutó `git status`**: los cambios sin confirmar no están verificados.

## 10. Hallazgos críticos y altos

### 🔴 BB-001 — La partida no vuelve a terminar (E1)
`GameManager.cs:7,24-25`: `gameEnded` pasa a `true` y nunca vuelve a `false`; el objeto persiste y el nuevo de `GamePlay` se destruye. Desde la segunda partida, `PlayerDied` sale de inmediato y el jugador muerto se destruye sin pantalla de victoria.
**Recomendación:** reiniciar la bandera al cargar `GamePlay`, o no persistir el objeto.

### 🔴 BB-002 — El suelo de los spawns no cuenta como suelo (E2)
`GroundCheck` usa máscara 64 (`Ground`). Los dos spawns caen sobre `Island1` e `Island1 (3)`, capa `Default`, sin ningún `Ground` en los 3 m inferiores. Ahí `isGrounded` es falso: se usa `airMass` y, tras 2 saltos, `jumpCount` no se reinicia hasta tocar `Ground` o un trampolín.
**Recomendación:** asignar las superficies caminables a `Ground` o ampliar la máscara.

### 🟠 BB-003 — Build Settings desactualizado (E2)
El GUID guardado de `Win P2` (`a22ff92a…`) no coincide con el real (`7a1c710f…`). Hay además una entrada `SampleScene` deshabilitada que ya no existe. El efecto en build no se probó.
**Recomendación:** quitar y volver a añadir `Win P2`; eliminar `SampleScene`.

### 🟠 BB-004 — `lobby.mp3` de una hora cargado descomprimido (E2)
57 MB en disco, unos 614 MB estimados en memoria.
**Recomendación:** recortar el bucle y usar `Streaming`.

### 🟠 BB-005 — La primera arma es un Punch sin función (E2)
En ambos prefabs el orden es `Punch` (sin `WeaponData`, sin ícono) y luego `BananaGun`. El jugador empieza con un arma que solo escribe un log. Coco y Papaya están comentadas y sus datos no tienen proyectil.
**Recomendación:** empezar con `BananaGun` hasta implementar `Punch`.

### 🟠 BB-006 — ID de jugador leído antes de asignarse (E1/E2)
`PlayerControler.Awake` copia `playerID` durante `Instantiate`; `PlayerInitialScript` lo asigna después (1 y 2). Quedan los valores del prefab: 0 y 1. `GameManager` trata `1` como «gana P1» y cualquier otro como «gana P2», así que el resultado sale bien solo por compensación.
**Recomendación:** corregir **a la vez** la lectura del ID y la condición del ganador; cambiar solo una invierte el resultado.

### 🟠 BB-007 — Zonas de muerte defectuosas (E2)
`IslaGE`: `MeshCollider` no trigger, por lo que `OnTriggerEnter` no se dispara con el jugador. `fondo`: `MeshCollider` sólido más `BoxCollider` trigger de grosor 0; daño 5 cada 2 s, unos 20 s para quitar 50 de vida. El disparo del trigger requiere Play Mode (E3).
**Recomendación:** un volumen trigger con grosor y muerte inmediata al caer.

### 🟠 BB-008 — Dependencia con ruta local (E1)
`manifest.json`: `com.coplaydev.unity-mcp` apunta a `file:C:/Users/USER/Downloads/...`. En otro equipo no resolverá.
**Recomendación:** usar la URL Git del paquete o dejarlo fuera del repositorio.

### 🟠 BB-014 — El segundo jugador puede quedarse sin controles (E2 + consola)
Ambos prefabs usan `Gamepad` por defecto. La consola muestra `Cannot find matching control scheme for Player 3(Clone)` al instanciarlo (`PlayerJoinScript.cs:17`). Los dispositivos conectados al auditar eran solo teclado y ratón.
**Recomendación:** asignar esquema y dispositivo por jugador, o exigir 2 mandos en el lobby.

## 11. Hallazgos medios y bajos

| ID | Sev. | Hallazgo y evidencia | Recomendación |
|---|---|---|---|
| BB-009 | 🟡 | `Weapon.OnEnable` rellena la munición: cambiar de arma recarga gratis (E1) | Inicializar una sola vez |
| BB-010 | 🟡 | `GorillaAI.QueueHas` vacía y reconstruye la cola por frame y escribe logs; el perseguido se vuelve a encolar (E1) | `HashSet` o búsqueda sin desencolar |
| BB-011 | 🟡 | `PlaySFX` no lo llama nadie: no hay efectos de sonido propios (E1) | Conectar disparo, daño y salto |
| BB-012 | 🟡 | `GestorEscena.OnDisable` desuscribe `CargarJuego` de `OnLobby` en vez de `CargarLobby`; las suscripciones se acumulan (E1) | Corregir el método desuscrito |
| BB-013 | 🟡 | `BananaProjectile` sin tiempo de vida y sin gravedad: los tiros fallados no se destruyen (E1/E2) | Destruir tras unos segundos |
| BB-015 | 🟡 | NavMesh y persecución no validadas en ejecución; el agente está a unos 1.2 m de la malla (E3) | Probar en Play Mode |
| BB-016 | 🟡 | 75 MB sin referencia; `Player 1` y `Player1 1` tienen un script perdido (E2) | Revisar y archivar antes de borrar |
| BB-017 | 🟡 | Feedback sin conectar: `UIHitEffect.ShowDamage` y `WeaponEffects.PlaySwitchTween` sin llamadas, `hitEffect` nulo, `Player 3` sin efecto de muerte (E2) | Conectar referencias y eventos |
| BB-018 | 🟡 | Dos `UICanvas` Overlay pueden superponerse en pantalla dividida y habrá dos `AudioListener` (E3) | Canvas por cámara y un solo listener |
| BB-019 | 🟡 | Iniciar Play en `GamePlay` lanza `NullReferenceException` en `SceneMusic.cs:9` por falta de `AudioManager` (consola) | Escena de arranque o comprobación de nulo |
| BB-020 | 🟡 | 138 `MeshCollider` no convexos, incluida vegetación; riesgo no medido (E2) | Perfilar y simplificar |
| BB-021 | 🟡 | Nada carga `Creditos`; no hay regreso de `Looby` a `Menu` (E2) | Añadir botones |
| BB-023 | 🟡 | Eventos de animación sin función en `mono2 WIN`, `win player 1` y errores `Player1` en consola (E2) | Eliminar eventos vacíos |
| BB-022 | 🔵 | La fuerza extra de caída multiplica por `deltaTime` con `Acceleration`: unos 0.5 m/s², casi nula (E1) | Quitar `deltaTime` y reajustar |
| BB-024 | 🔵 | En `Player 2`, el primer collider hallado es la esfera deshabilitada `AimTarget`, así que `IgnoreCollision` no protege el cuerpo (E2) | Referenciar el collider correcto |
| BB-025 | 🔵 | 5 scripts no están en UTF-8 (acentos corruptos) (E2) | Guardar en UTF-8 |
| BB-026 | 🔵 | Nombres: `Scrips`, `Looby`, `SpawnPoin1`, clase distinta del archivo `PlayerJoinScript.cs` (E1) | Renombrar desde Unity, con cuidado |
| BB-027 | 🔵 | 28 líneas `Debug.Log*` activas (E2) | Retirar o condicionar |
| BB-028 | 🔵 | Posibles paquetes sin uso, ver sección 9 (E2) | Revisar uno por uno |
| BB-029 | 🔵 | El delta del ratón se multiplica por `deltaTime`: la sensibilidad depende de los FPS (E1) | Separar ratón y stick |
| BB-030 | 🔵 | Sin tests propios ni `README` (E2) | Documentar arranque y controles |
| BB-031 | 🔵 | El UML incluye clases que no existen en el código (`BalasContador`, `ChangeManager`, `InputHandler`, `JumpPad`, `PlayerStats`) (E2) | Actualizar el diagrama |

## 12. Plan de corrección sugerido

1. **Bucle de juego:** BB-001, BB-002, BB-006.
2. **Dos jugadores:** BB-014, BB-018, BB-005.
3. **Build y portabilidad:** BB-003, BB-008, BB-004.
4. **Caídas y combate:** BB-007, BB-013, BB-009, BB-024.
5. **Estabilidad:** BB-012, BB-019, BB-023, BB-010.
6. **Contenido y feedback:** BB-011, BB-017, BB-021.
7. **Limpieza:** el resto, después de una copia o commit.

## 13. Pendiente de verificar en Play Mode o build

- [ ] Segunda partida consecutiva (BB-001).
- [ ] Salto en las islas y trampolines (BB-002).
- [ ] Dos mandos, pantalla dividida y HUD (BB-014, BB-018).
- [ ] Caída a `fondo` y contacto con `IslaGE` (BB-007).
- [ ] Persecución y empuje del gorila (BB-015).
- [ ] Build de Windows con ambas pantallas de victoria (BB-003).
- [ ] Profiler de memoria y física (BB-004, BB-020).
- [ ] `git status`.
