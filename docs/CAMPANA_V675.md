# V6.7.5 — Campaña de tres niveles

Fecha 02/12/2026. Rama `feat/v675-three-level-campaign`; base main `24d15ddfdba42dd7f349733dcb9a1616e4142447`. Petición del usuario: retirar Back on Track y Dry Out por el coste de adaptar obstáculos a la biomecánica corporal. Conservar Stereo Madness, Polargeist, Base After Base y Resistencia. No es una reevaluación biomecánica ni una modificación de los mapas.

| Número visible | Nombre | Identidad y ruta fuente |
|---|---|---|
| 1 | Stereo Madness | 1 / CampaignV5/1 |
| 2 | Polargeist | 3 / CampaignV5/3 |
| 3 | Base After Base | 5 / CampaignV672/5 |
| Resistencia | Modo resistencia | ID 6, intacto |

La lista central CampaignSlots={1,3,5} gobierna el lanzamiento, validación, editor, vista previa, compilación y catálogo. No se renombran manifiestos, Active, Original, bases de borrador, progreso ni deltas publicados. El editor muestra la numeración nueva pero conserva las rutas históricas y exporta BIOFIT_level_1/3/5. El publicador autoriza esta rama y rechaza las ranuras retiradas; la reconstrucción histórica sigue disponible para auditorías. Las comprobaciones de GeomeTry original y deltas históricos se mantienen como integridad del repositorio, no como campaña jugable. La compilación exige exclusivamente los tres mapas locales activos. No hay fallback a mapas experimentales incorrectos.

Selector: diseño seguro 1600×900; centros horizontales 25%, 50%, 75%; tarjetas 350×322 vs 283×260 (+24% en ancho, +53% área aproximada), separación 50 u, Y=.585. Reutiliza level1/2/3 y fondo previo; sin etiquetas adicionales. Resistencia conserva imagen, anclaje (.5,.275), tamaño 700×200 y el mismo diálogo de velocidad. Fallback sin arte usa la misma fila, no una versión obsoleta de cinco tarjetas. Ningún cambio a BiofitPlayback, físicas, BLE, FW231, perfil 15, pads ni exportación CSV.

Los recursos privados retirados permanecen locales sin acceso desde la campaña ni editor, para revertir inmediatamente por git switch main. Unity Resources puede empaquetar datos no utilizados; esta entrega elimina niveles de la experiencia jugable, no borra ni depura físicamente todos sus recursos. No reinstalar paquetes, no reset/clean/add indiscriminado. El directorio de trabajo de los tres mapas es el mismo en ambas ramas; cambiar de rama no revierte ediciones locales no versionadas.

Sincronización con Unity cerrado: git fetch origin; git switch main; git pull --ff-only; git switch -c feat/v675-three-level-campaign --track origin/feat/v675-three-level-campaign (primera vez). Si ya existe rama local: git switch feat/v675-three-level-campaign; git pull --ff-only. Si Git rechaza por cambios locales, no forzar. Ejecutar python -X utf8 tests/check_v675_campaign.py y tests/check_geometry_ux.py, tests/check_v67_playback.py. Prueba Unity: abrir menú, comprobar 3 botones y resistencia, abrir las tres partidas (nombres en diálogo), comprobar editor, vista real/jugar desde aquí y conservar borradores. Compilar APK con BIOFIT → Compilar APK; mismo identificador Android, sustituye instalación previa. Para volver a V6.7.4, cerrar Unity y git switch main. Main no se modifica.

Validación host de contratos no equivale a ejecución Unity/Android. Revisar visualmente dimensiones y arte real en 16:9/20:9. La biomecánica de los tres niveles y modo resistencia no cambia.

## Protección de publicaciones y prueba de integración
Al cargar un nivel se limpia la última ruta de delta seleccionada y se comprueba la ranura fuente del delta antes de publicar desde el editor. Esto evita confundir el nivel visible 2 con el antiguo ID 2, o el nivel visible 3 con el ID 3. Prueba real del publicador en repositorios bare temporales: main y ramas históricas con ranura 1, rama V6.7.5 con ranuras 3 y 5; verifica el archivo correcto, commit selectivo, remoto correcto, reconstrucción, rechazo de rama eliminada y preservación de Active. Además se comprueba rechazo temprano de las ranuras 2 y 4 sin Git ni escrituras.
