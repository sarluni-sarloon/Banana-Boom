# AI_CONTEXT — BANANABOOM

Punto de entrada para cualquier IA o desarrollador. El detalle y la evidencia de cada problema (`BB-xxx`) están en `DIAGNOSTICO_TECNICO.md`.
Última actualización: 2026-12-12.

## 1. El juego
Duelo local de 2 jugadores en pantalla dividida, 3D en tercera persona, sobre islas flotantes, con armas de fruta y un gorila que persigue y empuja.

**Objetivo (inferido del código, falta confirmarlo con el equipo):** dejar sin vida al rival o hacer que caiga. Cuando un jugador muere, se carga la pantalla de victoria del otro.

## 2. Mecánicas principales
| Mecánica | Comportamiento en el código |
|---|---|
| Movimiento | Caminar (5) y correr (8); los prefabs pueden sobrescribir valores |
| Salto | Hasta 2 saltos; los trampolines (tag `Jumpers`) impulsan y reinician el contador |
| Vida | 50 puntos, con barra de vida |
| BananaGun | 10 balas, daño 5, 0.5 s entre disparos, 2 s de recarga |
| Cambio de arma | Lista circular: `Punch` (arma inicial de ambos jugadores) y `BananaGun` |
| Punch | Golpe cuerpo a cuerpo: alcance 2 m, arco de ±80°, 5 de daño, 0,5 s entre golpes y empuje de 15 (daño, cadencia y empuje salen de `DataPunch`, asignado en `Player 2` y `Player 3`) |
| Gorila | Patrulla 5 puntos, detecta a 10 m, empuja al chocar |
| Zonas de daño | `DeathZone` con daño por tiempo |

Esto describe lo implementado, no lo probado. Ver problemas en la sección 8.

## 3. Arquitectura
- **Escenas:** `ButtonScene` → `SceneEvents` (eventos estáticos) → `GestorEscena` → `SceneManager`.
- **Partida:** `GameManager` (singleton persistente) decide el ganador.
- **Jugadores:** `PlayerInitialScript` instancia los prefabs, asigna los IDs (1 y 2) y reparte los dispositivos (`AsignarDispositivos`); `PlayerControler` (movimiento y vida), `CameraController`, `PlayerID`, `Healthbar`.
- **Armas:** `Weapon` (base), `WeaponManager`, `CircularList`, `WeaponData`, `Punch`, `BananaGun`, `BananaProjectile`.
- **IA:** `GorillaAI`, `QueuePersecution`, NavMesh.
- **Audio:** `AudioManager` (persistente; tiene las fuentes `Music`, `Ambient` y `Sfx`; para un efecto se llama a `PlaySFX(AudioClip)`), `SceneMusic`, `SliderAudioController`, `AudioData`, `AudioMixer`. Clips de efectos (`Assets/Clips/SFX/`, 5 WAV): `WeaponData.FireClip` / `ImpactClip` (armas; asignados en `DataBanana` y `DataPunch`, que solo usan `Player 2` y `Player 3`) y `jumpClip` en `PlayerControler` (salto; asignado en esos dos prefabs). `DataCoco` y `DataPapaya` no tienen clips.

## 4. Estructura
```
Banana-Boom/                  repositorio Git
├── Folder_DiagramaClases/    UML (no coincide del todo con el código)
└── Folder_ProyectoUnity/     raíz de Unity y de estos documentos
    ├── Assets/
    │   ├── Scrips/           código propio (el nombre es así)
    │   ├── Scenes/  Prefabs/  ScriptableObjects/  Inputs/
    │   ├── Clips/  AudioMixer/  Image/  Material/  Shaders/  SkBox/
    │   └── JMO Assets/  Plugins/Demigiant/  TextMesh Pro/   (terceros)
    ├── Packages/
    └── ProjectSettings/
```

## 5. Escenas y prefabs importantes
Flujo: `Menu` → `Looby` → `GamePlay` → `Win P1` / `Win P2` → `Looby`. `Looby` tiene botones a `Creditos` y a `Menu`, y `Creditos` vuelve a `Menu` (BB-021, hecho; validado manualmente por el usuario).

| Elemento | Uso |
|---|---|
| `Assets/Scenes/GamePlay.unity` | Partida |
| `Assets/Prefabs/Player/Player 2.prefab` | **Jugador 1** |
| `Assets/Prefabs/Player/Player 3.prefab` | **Jugador 2** |
| `Assets/Prefabs/Weapon/Banana.prefab` | Proyectil |
| `Assets/Inputs/PlayerInput.inputactions` | Controles de los jugadores activos |
| `Player`, `Player 1`, `Player1 1` | Antiguos, fuera del build. No editar por error |

## 6. Tecnologías y dependencias
Unity 6000.0.56f1, URP 17.0.4, C#, Input System 1.14.2 (modo `Both`), AI Navigation 2.0.8, uGUI 2.0.0, DOTween (en `Plugins`), Cartoon FX Remaster. Windows 64-bit, Mono.
`com.coplaydev.unity-mcp` apunta a una ruta local del equipo original (BB-008). Cinemachine 3.1.5 está instalado, pero los jugadores activos no lo usan.

## 7. Estado actual
El proyecto compila y tiene el flujo completo montado. **No está estable ni probado de forma sistemática.** `Punch` está implementado (en revisión, F4-02a); Coco, Papaya y Enredaderas están comentadas. No hay tests propios ni builds verificadas. El avance se sigue en `ROADMAP.md`.

## 8. Problemas conocidos
31 hallazgos: 2 críticos, 7 altos, 13 medios, 9 bajos.

- 🔴 BB-001: desde la segunda partida no se detecta la victoria. *(Corregido en `GameManager`; en revisión. 3 partidas seguidas terminaron bien en una prueba automatizada; falta una partida real.)*
- 🔴 BB-002: el suelo de los spawns no cuenta como `Ground`. *(Corregido en código en `PlayerControler.GroundCheck`; en revisión, falta probar el salto con input real.)*
- 🟠 BB-003: Build Settings desactualizado.
- 🟠 BB-004: audio de una hora cargado en memoria.
- 🟠 BB-005: la primera arma no hace nada. *(Resuelto implementando `Punch` (F4-02a), que es el arma inicial de ambos jugadores; el cambio previo de `WeaponManager.Start` que equipaba `BananaGun` ya no está en el código. En revisión: probado en Play Mode llamando a `Fire()`, falta el botón de disparo con input real.)*
- 🟠 BB-006: ID de jugador mal leído. *(Corregido junto con la condición de ganador; en revisión. Probado en Play Mode con 3 partidas automatizadas; falta una partida real.)*
- 🟠 BB-007: zonas de muerte defectuosas. *(Corregido: `DeathZone` aplica daño continuo y gradual (2,5 por segundo) y no mata al instante, `fondo` es un trigger con grosor fuera de la capa `Ground` e `IslaGE` ya no lleva `DeathZone`; en revisión, falta probar la caída en Play Mode.)*
- 🟠 BB-008: paquete con ruta local.
- 🟡 BB-011: no hay efectos de sonido. *(Parcial, en curso: disparo, impactos y salto están conectados en código y `DataPunch` asignado; los 5 clips ya están asignados y **falta la prueba a oído**.)*
- 🟠 BB-014: un jugador puede quedar sin controles. *(Corregido en `PlayerInitialScript.AsignarDispositivos`; en revisión. Verificada la asignación con 2 mandos; falta probar el movimiento con input real y las ramas de 1 mando y de teclado y ratón.)*

## 9. Para incorporarte
1. Lee `AGENTS.md`, este archivo y `DIAGNOSTICO_TECNICO.md`.
2. Elige o confirma una tarea en `ROADMAP.md`.
3. Comprueba que el código sigue igual que en el diagnóstico: es una foto del 2026-12-12.

**Trampas conocidas**
- Convención de IDs (BB-006): `PlayerInitialScript` asigna `PlayerID` 1 y 2 después de `Instantiate`; `PlayerControler` lo lee al usarlo y `GameManager.PlayerDied` recibe el ID del jugador que murió (gana el otro). Si cambias una de estas partes, revisa las otras o el ganador se invierte.
- Para probar audio y flujo, empieza en `Menu`. Iniciar en `GamePlay` ya no lanza excepción (BB-019, en revisión), pero esa escena no tendrá música porque falta `AudioManager`.
- Audio (BB-011): la fuente `Sfx` no tiene clip ni `PlayOnAwake`. Para un efecto usa `AudioManager.Instance.PlaySFX(clip)`, que ignora fuente o clip nulos; `PlaySFX()` sin parámetros reproduce `sfxSource.clip` (nulo) y no debe usarse. Al volver a `Looby` nace un segundo `AudioManager` que se destruye en su `Awake`; sus fuentes `Music` y `Ambient` tienen `PlayOnAwake` y podrían sonar un instante (sin confirmar a oído).
- Las clases no siempre coinciden con el nombre del archivo (`PlayerJoinScript.cs` contiene `PlayerInitialScript`).
- Cinco scripts no están en UTF-8: cuida la codificación al editarlos.
- Para probar en Play Mode con el Editor sin foco: con `runInBackground=False` el juego no avanza frames. Pausa y avanza con `EditorApplication.Step()` (un frame por llamada). La entrada simulada de mandos no llegó a las acciones en esas condiciones; el movimiento con input real se prueba a mano.
- Los dispositivos conectados cambian el resultado de BB-014: con 2 mandos cada jugador usa uno; con 1 mando J1 usa teclado y ratón; sin mandos solo juega J1.
- Arma inicial: `WeaponManager.Start` equipa el primer `Weapon` que encuentra bajo `ShootPoint`, sin más lógica. En `Player 2` y `Player 3` ese primer arma es `Punch`; si cambias el orden de esos hijos o añades armas antes, cambias el arma con la que empieza cada jugador. `Punch` toma daño, cadencia y empuje de `DataPunch`: editar ese asset cambia el golpe (los valores `default*` del componente solo se usan si se quita la referencia).
- Con solo teclado y ratón J2 no tiene dispositivo (BB-014): para probar a J2 con el botón hace falta un mando, o llamar a `Weapon.Fire()` desde una prueba.
