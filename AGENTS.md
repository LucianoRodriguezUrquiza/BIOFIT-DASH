# AGENTS.md — Protocolo obligatorio de entrega de cambios a Luciano / BIOFIT DASH

Preferencia explícita del usuario, 02/12/2026. Aplicar a nuevas conversaciones y asistentes de desarrollo que trabajen con este repositorio. Leer también README.md, docs/CONTEXTO_VIVO.md, docs/CONTEXTO_ACTUAL.md y docs/RELEVO_PROYECTO.md; verificar la rama y el estado remoto real antes de actuar.

## Entrega de actualizaciones mediante PowerShell (Windows)

- Después de publicar cambios en GitHub, entregar **un único bloque de código PowerShell completo, listo para copiar y pegar**, no comandos aislados ni pasos manuales innecesarios. Usar un bloque cercado `powershell` y valores reales de esta entrega; no dejar placeholders para que el usuario los sustituya.
- El proyecto local existente es `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`. No confundir con BIOFIT RUNNER ni el repositorio de firmware. No pedir reclonar o descargar ZIP para una actualización normal.
- Verificar la rama esperada de la tarea antes de actualizar. En V6.8.1 es `feat/v681-fw300-axrev2` (respaldo probado AXREV1: `feat/v680-fw300-axrev1`; V6.7.5: `feat/v675-three-level-campaign`); en futuras entregas usar la rama real comprobada en GitHub. No cambiar de rama silenciosamente. Para instalar una nueva rama por primera vez, adaptar el bloque con las comprobaciones y el cambio explícito correspondiente.
- Comprobar directorio, rama, éxito de las consultas Git y ausencia de cambios locales mediante `git status --porcelain`. Si hay cambios locales o errores, detenerse con un mensaje claro; pedir la salida para diagnosticar sin descartar trabajo. Los archivos ignorados no se enumeran con ese comando: proteger también los mapas, borradores y recursos privados no versionados. No sobrescribirlos ni reinstalarlos indiscriminadamente.
- Usar `git pull --ff-only` con el remoto y la rama correctos; comprobar `$LASTEXITCODE` inmediatamente después de cada comando Git relevante. Incluir `git status` y `git log -1 --oneline` al final. Comprobar que el commit publicado esté instalado (si se admiten commits posteriores, comprobar que sea ancestro de HEAD y explicar la diferencia).
- Envolver el bloque en `& { ... }` para que se ejecute como una sola unidad y un `throw` impida continuar con los comandos posteriores del bloque. No utilizar `git reset --hard`, `git clean -fd`, force-push, descartes, stashes automáticos ni fusiones no solicitadas.
- Cerrar únicamente el proyecto BIOFIT DASH en Unity antes de actualizar sus archivos; otro proyecto de Unity y Unity Hub pueden seguir abiertos. Indicar después qué menú o prueba ejecutar en Unity y el resultado esperado. Distinguir pruebas automatizadas de compilación real y validación física. No exigir recompilar APK o reflashear sensores para cambios que no lo necesitan.
- Confirmar en la respuesta la rama, el commit y el alcance de los cambios, enlazar el commit si está publicado y declarar las comprobaciones que siguen pendientes. No afirmar publicación ni validación que no se haya comprobado.

## Plantilla de referencia para actualización de una rama ya existente

La siguiente plantilla es para los asistentes, no para entregar literalmente al usuario: sustituir **ambos** valores entre signos de marcador por los valores reales comprobados antes de responder. Mantener los mensajes claros en español.

```powershell
& {
    Set-Location "C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL" -ErrorAction Stop
    $expectedBranch = "<RAMA_REAL>"
    $expectedCommit = "<SHA_COMPLETO_PUBLICADO>"

    $currentBranch = git branch --show-current
    if ($LASTEXITCODE -ne 0 -or $currentBranch -ne $expectedBranch) {
        throw "Rama incorrecta o no disponible. No continuar."
    }

    $localChanges = git status --porcelain
    if ($LASTEXITCODE -ne 0) {
        throw "Error al consultar el estado del repositorio."
    }
    if ($localChanges) {
        throw "Hay cambios locales. No continuar."
    }

    git pull --ff-only origin $expectedBranch
    if ($LASTEXITCODE -ne 0) {
        throw "Error al actualizar BIOFIT DASH."
    }

    $head = git rev-parse HEAD
    if ($LASTEXITCODE -ne 0 -or $head -ne $expectedCommit) {
        throw "HEAD no coincide con el commit esperado. Revisar antes de continuar."
    }

    git status
    if ($LASTEXITCODE -ne 0) {
        throw "Error al verificar el estado final."
    }
    git log -1 --oneline
    if ($LASTEXITCODE -ne 0) {
        throw "Error al verificar el último commit."
    }
}
```

Este protocolo no autoriza modificar main, cambiar de rama, borrar recursos ni alterar firmware sin que la tarea concreta lo requiera. Mantenerlo al actualizar la documentación y trasladarlo a futuras ramas de trabajo según corresponda.
