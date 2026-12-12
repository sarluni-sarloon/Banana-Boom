# AGENTS — Reglas para las IA de BANANABOOM

Valen para Claude, ChatGPT, Gemini, Codex y cualquier otro asistente.

## Antes de empezar
1. Lee `AI_CONTEXT.md` y `DIAGNOSTICO_TECNICO.md`.
2. Consulta `ROADMAP.md` antes de implementar. Si la tarea no está, propón añadirla.
3. Lee las entradas recientes de `CHANGELOG.md` y revisa `git status`.
4. Anota la tarea como `En curso` con tu nombre. Si ya tiene responsable, pregunta al usuario.

## Alcance
- No modifiques archivos fuera del alcance solicitado. Si hace falta, explícalo y pide permiso.
- No sobrescribas el trabajo de otros asistentes ni del equipo. Ante cambios inesperados, detente y avisa.
- No modifiques prefabs, escenas compartidas, `ProjectSettings` ni `Packages` sin autorización.
- No borres ni muevas assets sin autorización. Conserva cada `.meta` con su archivo.
- No uses operaciones de Git que descarten o reescriban trabajo. No hagas commit ni push sin que te lo pidan.

## Forma de trabajo
- Trabaja con tareas pequeñas y acotadas: un ID por cambio, salvo las que el ROADMAP indica juntas.
- Solo una IA a la vez debe tener abierta para edición una misma escena o prefab.
- Verifica el problema en el código actual antes de corregirlo.
- Distingue entre `compila`, `revisado` y `probado en Play Mode`. No afirmes lo que no probaste.
- Respeta el estilo y los nombres existentes; no renombres ni reformatees de paso.

## Al terminar
1. Actualiza el estado en `ROADMAP.md`.
2. Añade una entrada en `CHANGELOG.md`.
3. Si cambió la arquitectura o el estado del proyecto, actualiza `AI_CONTEXT.md`.
4. No reescribas el diagnóstico: es la foto del 2026-12-12.
5. Informa qué cambiaste, qué probaste y qué queda pendiente.

## Si usas un chat sin acceso al proyecto
Pide `AI_CONTEXT.md`, la sección del diagnóstico y los archivos de la tarea. No inventes su contenido.
