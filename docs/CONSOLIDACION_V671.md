> **Actualización V6.7.2:** se mantiene la limpieza de herramientas; solo cambia nivel 5. Consultar [BASE_AFTER_BASE_V672.md](BASE_AFTER_BASE_V672.md).

# BIOFIT DASH V6.7.1 — Limpieza de herramientas de desarrollo

Fecha: 01/12/2026. Usuario aprueba implementar directamente en main y consolidar esta actualización de mantenimiento sin esperar una nueva prueba física. Base: V6.7 FINAL `397c1f25f2869759976cbf15b1f3bd435759e49f`, validación automatizada de código funcional 5/5 en [46683927719](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46683927719).

## Alcance
Se retiran 16 atributos MenuItem históricos y se renombran los tres accesos vigentes. Se conservan íntegros los cuerpos de los métodos (incluidas verificaciones, preflight y compiladores históricos); no se cambia ningún script de runtime, recursos, escenas, niveles, firmware, configuración de Android, identificador de aplicación, físicas, perfil 15, cooldowns, CSV o submódulo. Código de menú: `a232542a5698c271728141f50250a0d1c7d691f3`.

| Menú BIOFIT | Método existente | Operación |
|---|---|---|
| Abrir Main Menu | BiofitGeomeTryOriginalBuild.Open | Verifica fuente y recursos, permite guardar escenas modificadas y abre Main Menu. No activa Play automáticamente. |
| Level Editor | BiofitLevelEditor.Open | Abre la ventana existente. |
| Compilar APK | BiofitThreeModesBuild.BuildAndroid | Mismo proceso de la antigua opción 9, verifica y compila Android tres modos BLE LEGACY, conserva BuildPlayerOptions y com.biofitgame.threemodeslab, salida Builds/BIOFIT_TRES_MODOS_BILATERAL_*.apk. |

Los antiguos accesos a preparación de laboratorio, ciclo experimental, diagnósticos, preflight, render, verificaciones y menú V6 desaparecen visualmente. Sus implementaciones permanecen por compatibilidad; no se crean submenús alternativos. Orden 100, 101, 112; Unity puede mostrar separador antes de Compilar APK.

## Validación
Contrato nuevo `python -X utf8 tests/check_development_menu.py` comprueba exactamente tres registros BIOFIT en Assets/BIOFIT y que apunten a los métodos vigentes. Se adapta la prueba UX al nombre nuevo y se extiende el chequeo de sintaxis a todos los archivos de editor modificados. Se mantienen las regresiones anteriores. La validación host no sustituye abrir Unity, visualizar el menú y compilar una APK real. La aceptación de mantenimiento del usuario no acredita ejecución física.

## Operación y preservación
Unity cerrado; en el proyecto existente `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`, ejecutar `git pull --ff-only` en main. Abrir Unity, revisar Console y desplegar BIOFIT. Para jugar en editor usar Abrir Main Menu y Play; para editar Level Editor; para generar Android Compilar APK, fuera de Play. No reinstalar ZIP, no borrar archivos untracked, no publicar recursos privados. No es necesario recompilar APK solo por la limpieza del menú de editor. Mantener la rama de desarrollo V6.7 como respaldo, sin moverla. El nombre V6.7.1 es la versión de mantenimiento del proyecto, no cambia bundleVersion ni versionCode de Android.

El contexto funcional sigue en [CONSOLIDACION_V67.md](CONSOLIDACION_V67.md). Próxima fase: diseño de niveles.
