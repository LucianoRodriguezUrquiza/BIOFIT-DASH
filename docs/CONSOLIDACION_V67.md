> **Actualización V6.7.1:** los tres accesos vigentes son BIOFIT → Abrir Main Menu, BIOFIT → Level Editor y BIOFIT → Compilar APK. El compilador y la base funcional descrita aquí permanecen intactos. Ver [CONSOLIDACION_V671.md](CONSOLIDACION_V671.md).

# BIOFIT DASH V6.7 FINAL — cierre de etapa (01/12/2026)

## 1. Identificación y decisión
- Repositorio oficial: https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH.
- Código consolidado funcional de referencia: `be8178ae8b7e86239af7c52445d19e4453cc9923` (último cambio de aplicación en `f33115c91acef1c48e29bcff2e87ef526d8c95f0`). Ajustes exclusivamente de pruebas posteriores: `d1b65b2e405ecfdd62633a51bfb6d88191a3cf82` y cierre actual.
- El usuario solicita el 01/12/2026 actualizar toda la información y establecer la versión como final validada de esta etapa. Aceptación de referencia funcional; no equivale a validación física exhaustiva ni a publicación de un binario firmado.
- Rama histórica y de trabajo `feat/v67-campaign-playback-endurance`. Main anterior V6.6 `97afe78ffbabd91a7c7c26bf63d405f6e43e4874`. La consolidación de main es por fast-forward, sin reescribir historia ni eliminar ramas; verificar referencias antes de afirmar efectuada. Conservar este punto para reproducibilidad.
- Unity 6000.3.28f1, Android horizontal, objetivo 60 FPS, área segura. Proyecto local único `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`. V6.7 es la denominación de etapa; los metadatos Android anteriores (bundleVersion 1.0, code 1) no se cambian en este cierre documental.

## 2. Alcance funcional final
| Componente | Configuración vigente |
|---|---|
| Hardware | Dos Waveshare ESP32-S3-LCD-1.47B, QMI8658, ambos tobillos |
| Firmware | FW231 / v2.3.1 de referencia, repositorio separado [firmware](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware/tree/feat/diagnostics-v231), SHA 58372c5927c75792395a68606ff9f40fd061fc5b; no modificado |
| Control | BILATERAL LEGACY, perfil 15 automático, readback bilateral, reintento y bloqueo si no confirmado; FW230 compatible en código, FW231 recomendado |
| Perfil 15 | Umbral 0,12 g (bit 1), rearme supervisado (bit 2), gravedad adaptativa (bit 4), aislamiento LIFT TX (bit 8); no cambiar a 0,2 g |
| Cooldown real | 400/500/600/700/800/900 ms seleccionables, referencia experimental 600 ms, conserva preferencia |
| Campaña | Stereo Madness, Back on Track, Polargeist, Dry Out, Clutterfunk |
| Vehículos | Cube, Ball, Spider, Mini Cube; nave sustituida por vehículos compatibles según mapa |
| Fidelidad 2 | Dry Out 1444 registros fuente, 2 orbes rojos; Clutterfunk 4863 registros fuente, 35 orbes rojos; no publicar recursos completos |
| Resistencia | ID6, patrón alternado simple/doble, 9.75 unidades entre primeros pinchos = 1 s a 1x; contador de obstáculos, no de saltos humanos |
| Velocidad | 0.5, 0.6, 0.7, 0.8, 0.9, 1.0; tiempo de simulación relativo, cooldown en tiempo real |
| UI | Extensión decorativa de fondo; safe area 16:9; skins se amplían hasta 20:9, 30 por página sin deformación |
| Editor | Level Editor, catálogo, snap, copiar/pegar, transformaciones, undo, edición múltiple y publicación selectiva |
| Diagnóstico | Menú BMD eliminado, RAW/GFA/TRACE desactivados para el usuario normal. Código histórico retenido para regresiones internas |
| Exportación | CSV maestro Unity exclusivamente, SHA-256, Descargas/SAF/reexportación; no descargar firmware ni acompañantes previos |

## 3. Motivación del cierre
El usuario reporta que perfil 15 con 600 ms funciona bastante bien y que puede adaptar los niveles a esa cadencia. La descarga GFA seguía siendo demasiado lenta; el usuario decide retirar su uso rutinario, conservar los seis cooldowns y dedicar el trabajo siguiente al diseño. No declarar que 600 ms es óptimo para toda persona ni que se eliminaron todos los falsos positivos. En pruebas previas con 400 ms se observaron pares demasiado próximos y NO_SUPPORT; 600 ms es referencia funcional, no conclusión de un estudio controlado. Separar dificultad del nivel, ventana de aterrizaje, cooldown y error de detección. Una muerte no equivale a error del sensor. No reactivar GFA ni RAW por defecto.

## 4. Evidencia de aceptación y límites
**Validación automatizada de cierre:** 5/5 trabajos aprobados en [`ed6fc53`](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/commit/ed6fc53f44f5addb1c2a34f50610d19d8ea6a4c5), [GitHub Actions 46683927719](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46683927719): regresión integral, sintaxis C#, compatibilidad Windows, replay firmware y exportación Android (contratos fuente). El cierre documental posterior no cambia código ni tests. Esta validación no certifica una APK física.

- El usuario comprobó visualmente la interfaz en Unity (menú de skins corregido) y reportó buena jugabilidad con 600 ms y perfil 15 en la iteración anterior.
- PowerShell del 01/12/2026 confirma fast-forward local y remoto hasta d1b65b2, en feat/v67-campaign-playback-endurance. El primer test de publicación temporal falló en Windows; tras normalizar rutas/codificación y mostrar stderr, el usuario aportó la salida completa con 14 líneas PASS, incluyendo publicación simulada, selección de skins, editor, orbes, pads, trayectoria y transformaciones. No se acredita estado git limpio ni hashes actuales de Active locales.
- En el mismo PC `python tests/check_v67_playback.py` y `python tests/check_bmd_v2.py` dieron PASS en be8178a; d1b65b2 modificó únicamente pruebas. La simulación de integración de perfil fijo pasó en CI [46680417418](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46680417418); esa ejecución global falló en una prueba histórica RAW que esperaba acceso a diagnóstico en producción. Se corrige el montaje de esa prueba para utilizar el modo de investigación interno, sin alterar código de aplicación. La ronda de cierre aprobó todos los trabajos, según evidencia anterior.
- Las pruebas host no sustituyen una compilación Unity ni una prueba BLE/Android física. El usuario acepta esta versión como final, pero no hay informe explícito de instalación y prueba de la APK consolidada posterior a be8178a, ni SHA de la APK. Pendiente comprobar perfil 15 en ambos FW231 tras reinicio/reconexión, relojes, gameplay, exportación de exactamente un CSV y tiempo real de exportación. Tampoco se acredita validación biomecánica poblacional. No se inventan mediciones ni se da por certificada una APK no observada.

## 5. Operación habitual
Unity cerrado al sincronizar: `git pull --ff-only` en la rama actual. Tras consolidación de main, `git fetch origin`, `git switch main`, `git pull --ff-only`; detenerse si Git avisa de conflictos locales. No reset, clean, git add . ni reinstalar recursos. Compilar desde BIOFIT → Compilar APK (mismo compilador anterior de tres modos BLE LEGACY). Conectar ambos trackers, confirmar perfil 15 y relojes, elegir cooldown, iniciar registro, jugar, finalizar y descargar. Si hay fallo, enviar CSV y mensaje. No hace falta recuperar los bancos antiguos; se congelan si estaban activos y se preservan sin descargar ni borrar.

## 6. Próxima fase: niveles
Mantener detector/firmware/physics sin cambios. Diseñar saltos obligatorios a intervalos mayores que el cooldown, con margen para aterrizaje y variabilidad. A 1x, 700–800 ms es punto de partida exigente, 800–1000 ms más conservador; validar jugando, no asumir garantía. El editor conserva recursos privados en CampaignV5 (1–3) y CampaignV67 (4–5); conservar Active.json, Base.json, Original.json, Builds, música, sprites, .meta y borradores. Nunca reinstalar paquetes V67/CF1/Fidelidad2 sobre los niveles editados. Publicar únicamente deltas autorizados e índice, no mapas completos. Runner sigue en repositorio separado.

## 7. Entradas de contexto
[README](../README.md) · [Relevo](RELEVO_PROYECTO.md) · [Contexto actual](CONTEXTO_ACTUAL.md) · [Contexto vivo](CONTEXTO_VIVO.md) · [RCA V6.7](RCA_V67_CAMPAIGN_PLAYBACK_ENDURANCE.md) · [BMD histórico](BMD_V2_OPERACION.md) · [Level Editor V6.5](LEVEL_EDITOR_V65.md).
