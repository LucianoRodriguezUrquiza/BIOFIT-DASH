# BIOFIT DASH V6.8.1 FINAL — main (04/12/2026)

**Estado vigente:** el usuario confirmó que la última APK con FW300 AXREV2 funciona bien y autorizó explícitamente integrar toda la rama de desarrollo a main. Rama canónica: `main`; código aprobado `5c5acff4eac3041aa96bd8a0d766f053d2046a35` (CI 5/5 [47424665010](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/47424665010)). [Cierre y relevo V6.8.1](CONSOLIDACION_V681.md), [auditoría FW300](FW300_DASH_V681.md), [protocolo obligatorio PowerShell](../AGENTS.md).

- Campaña: Stereo Madness (ID 1), Polargeist (ID 3), Base After Base (ID 5) y Resistencia (ID 6). Delta publicado e66a4ee conservado. No reinstalar ni reaplicar mapas privados.
- Dos tobillos FW300 AXREV1 o AXREV2 homogéneos, BMD15, EVENT UP bilateral, CAL vertical + IMU sin exigir XYZ. AXES/AXREF/RAW apagados; AXPAIR apagado en AXREV2; no se requiere MTU ampliado. FW230/231 homogéneos conservados en software.
- Cooldown 400–900 ms, física, editor, joystick, CSV y GFA convencional automático conservados. SAF solo exporta; GFA avanzado desactivado. Unity: BIOFIT → Abrir Main Menu / Level Editor / Compilar APK.
- No modificar RUNNER ni firmware en este repositorio. Próxima tarea según usuario. Aprobación funcional comunicada por el usuario, no ensayo cuantitativo exhaustivo; CSV comparativo, latencia gesto-píxel, hashes de Active locales y recepción a 100 Hz en RUNNER no certificados aquí.

**Todo lo que sigue es historial de versiones, no instrucciones vigentes.** Cuando una nota antigua diga que main está intacta, que una rama experimental es la activa o que falta la prueba inicial AXREV2, se refiere a su fecha de publicación. Las ramas previas se conservan como respaldo, no son la rama ordinaria de desarrollo.

---

# BIOFIT DASH V6.8.1 — FW300 AXREV2/1

Rama `feat/v681-fw300-axrev2`, base V6.8.0a `92823da` probada por el usuario. [Auditoría e integración](FW300_DASH_V681.md). Conserva BMD15, CAL vertical sin XYZ, CSV y detector bilateral. AXPAIR apagado en AXREV2; AXREV1 sigue compatible. Validación física AXREV2 pendiente. Leer AGENTS.md.

---

# BIOFIT DASH V6.8.0 candidata — compatibilidad FW300 AXREV1

Rama `feat/v680-fw300-axrev1`, basada en V6.7.5 y el delta Base After Base e66a4ee. Ver [integración FW300]( FW300_DASH_V680.md ) y AGENTS.md. BMD15 bilateral, AXES/AXREF/RAW OFF, versiones iguales y verificación de revisión, perfil, reloj y estado. Validación física pendiente. No modifica los mapas ni el firmware.

**Hotfix V6.8.0a (04/12/2026):** DASH no exige calibración anatómica XYZ para UP; conserva CAL vertical e IMU, y permite CSV diagnóstico con perfil FW300 confirmado aunque el control esté bloqueado. Ver documento FW300. Validación física pendiente.

---

# BIOFIT DASH V6.7.5 — Campaña reducida (02/12/2026)

> **Instrucción obligatoria para nuevas conversaciones de IA (02/12/2026):** leer [AGENTS.md — protocolo PowerShell](../AGENTS.md) antes de proponer o entregar cambios. Después de publicar, proporcionar un único bloque PowerShell completo, seguro y listo para copiar y pegar, con directorio, rama real, comprobación de cambios locales, `git pull --ff-only`, comprobación de errores y commit esperado. No dar comandos aislados ni pedir reinstalaciones innecesarias.

Rama experimental `feat/v675-three-level-campaign`, derivada de main `24d15ddfdba42dd7f349733dcb9a1616e4142447` (incluye las últimas publicaciones de niveles). Solo tres niveles jugables: NIVEL 1 Stereo Madness (ranura fuente 1), NIVEL 2 Polargeist (ranura fuente 3), NIVEL 3 Base After Base (ranura fuente 5), más Modo Resistencia sin cambios. Las tarjetas numeradas crecen de 283×260 a 350×322; se reutiliza el arte numerado 1–3, sin nombre debajo. Resistencia conserva arte, tamaño y posición. Level Editor, vista de prueba, rutas de borradores, validación y publicación alineados con las ranuras fuente; los IDs y JSON no se renumeran. Back on Track y Dry Out dejan de ser seleccionables y verificaciones de campaña, pero sus recursos/historial quedan locales para volver a main sin reinstalar. Unity puede seguir empaquetando recursos históricos de Resources; no se modifica ni elimina ningún archivo privado. Main permanece intacta. No descargar ZIP ni reaplicar deltas. Ver [CAMPANA_V675.md](CAMPANA_V675.md).

---

# BIOFIT DASH V6.7.4 — Pad violeta (02/12/2026)

Nuevo pad opcional ID local 900006, función violetPad, impulso vertical inicial 13,5 unidades/s de simulación (rosa permanece 12,5; rojo 9,5; amarillo 20). Misma forma, tamaño y contacto automático del rosa, respeta gravedad normal/invertida y los modos Cube/Mini/Ball/Spider existentes. Color violeta RGB de referencia 150/52/210 por recolor local, preservando alpha y contorno neutro; mismo aspecto en runtime, catálogo, canvas y FLM. Level Editor → Impulsos / orbes → Impulso violeta (13,5); guía de trayectoria usa la constante del runtime. No se añade a ningún mapa automáticamente. Sin cambios al firmware ni a la física global.

El delta del usuario publicado en 8be3efd (nivel 5, 147 ediciones, 210 altas, 108 bajas, 2248 registros objetivo) se conserva sin modificaciones. CI anterior V6.7.3 aprobada 5/5; la publicación 8be3efd falló en el contrato de base histórica, no en Git. Se registra la base de Base After Base verificada por SHA-256 directamente contra Active.json del ZIP V6.7.2 (2146 registros), conservando bases históricas. La validación de metadatos no certifica jugabilidad ni el hash reconstruido sin los recursos privados. Actualizar main con Unity cerrado; sin ZIP adicional. Ver [PAD_VIOLETA_V674.md](PAD_VIOLETA_V674.md).

---

# BIOFIT DASH V6.7.3 — Limpieza del catálogo y selector (02/12/2026)

Se corrigen dos detalles de V6.7.2 por solicitud del usuario: catálogo del Level Editor con una entrada por función de portal (Cube, Ball, Spider, mini, tamaño normal, gravedad normal e invertida), priorizando las plantillas estándar y usando un par de texturas completo de mapas si falta la plantilla. No se ofrecen partes de portales como decoración suelta. Los demás objetos conservan variantes por ID, función y texturas. En el selector gráfico, las cinco tarjetas muestran únicamente NIVEL 1–5; se retira la etiqueta pequeña Base After Base agregada en V6.7.2. Se conserva el nombre en el modal de velocidad y Level Editor. Sin cambios de mapas, texturas, firmware, física ni registro. Actualizar con Unity cerrado mediante git pull --ff-only en main; no requiere otro ZIP. Validación host de contratos y revisión visual Unity separadas.

---

# BIOFIT DASH V6.7.2 — Base After Base (candidato de nivel, 02/12/2026)

El nivel 5 se reemplaza por Base After Base, extraído de la copia del usuario de Geometry Dash 2.207 (Resources/levels/5.txt). Se conservan 2146 registros, raw y geometría fuente; una nave pasa a Spider y siete orbes amarillos a su equivalente rojo BIOFIT. Se mantienen tres monedas, seis pads, cuatro portales de gravedad y 20 triggers de color/efectos. El archivo musical original se instala localmente. Campaña 1–4 y resistencia, perfil 15, cooldown, firmware y menú Unity V6.7.1 intactos. Nuevo slot local CampaignV672/5 y borradores Builds/BiofitLevelEditorBaseAfterBase/5. Instalar únicamente el paquete privado incremental BIOFIT_BaseAfterBase_V672.zip; el instalador archiva Clutterfunk fuera de Assets sin destruir su trabajo. No publicar recursos de terceros. Ver [BASE_AFTER_BASE_V672.md](BASE_AFTER_BASE_V672.md). Fidelidad estructural verificada; no afirmar equivalencia pixel a pixel ni jugabilidad Unity hasta ensayo físico/visual.

---

# BIOFIT DASH V6.7.1 — Limpieza de herramientas de desarrollo (01/12/2026)

**Versión vigente de trabajo en `main`, aprobada por el usuario como actualización de mantenimiento.** Se conserva la V6.7 FINAL como base funcional sin cambios de gameplay, firmware, BLE, perfil 15, cooldowns, niveles ni exportación CSV. El menú superior de Unity **BIOFIT** tiene exactamente tres accesos directos:

- **Abrir Main Menu**: abre la escena principal existente; pulsar Play para ejecutarla.
- **Level Editor**: abre el editor de niveles existente.
- **Compilar APK**: usa el compilador vigente de tres modos (BLE LEGACY), con sus verificaciones y salida a Builds.

Se retiran los otros 16 accesos históricos, no sus métodos internos. No ejecutar instaladores antiguos ni buscar los submenús anteriores. Actualizar con Unity cerrado mediante `git pull --ff-only` en main; no reinstalar recursos ni alterar archivos locales. Véase [CONSOLIDACION_V671.md](CONSOLIDACION_V671.md) para alcance y validación. Las instrucciones siguientes son históricas cuando mencionan nombres de menú anteriores.

---

# BIOFIT DASH — V6.7 FINAL · referencia funcional (01/12/2026)

**Validación automatizada de cierre:** 5/5 trabajos aprobados en [`ed6fc53`](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/commit/ed6fc53f44f5addb1c2a34f50610d19d8ea6a4c5), [GitHub Actions 46683927719](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46683927719): regresión integral, sintaxis C#, compatibilidad Windows, replay firmware y exportación Android (contratos fuente). El cierre documental posterior no cambia código ni tests. Esta validación no certifica una APK física.

**Cierre de etapa aprobado por el usuario el 1 de diciembre de 2026.** V6.7 sustituye V6.6 como versión de referencia para continuar el diseño de niveles. Leer primero [CONSOLIDACION_V67.md](CONSOLIDACION_V67.md) y [RELEVO_PROYECTO.md](RELEVO_PROYECTO.md). El usuario confirmó el menú corregido en Unity, la buena jugabilidad previa con perfil 15/600 ms y las pruebas locales de código y publicación; solicitó expresamente dar esta versión por final. No hay confirmación de compilación e instalación de la APK consolidada ni medición física independiente de la configuración automática en esa APK. Aceptación funcional de etapa, no certificación exhaustiva Android/BLE.

- Perfil 15 fijo: umbral 0,12 g, rearme supervisado, gravedad adaptativa, aislamiento de LIFT TX. Se consulta/aplica y verifica en ambos trackers al conectar o reconectar; control BLE bloqueado hasta confirmación. FW231 de referencia, sin reflasheo.
- Cooldowns configurables 400, 500, 600, 700, 800, 900 ms; 600 ms referencia, no valor obligatorio ni cambio de persistencia.
- Menú BMD/GFA/RAW retirado. Registro convencional y exportación de un único CSV maestro de Unity con SHA-256; sin descarga de firmware. Bancos anteriores se congelan si activos, sin borrarlos. Código diagnóstico histórico reservado a pruebas internas.
- Cinco niveles (Stereo Madness, Back on Track, Polargeist, Dry Out, Clutterfunk) + Resistencia; Cube/Ball/Spider y Mini Cube; seis velocidades 0.5–1.0; interfaz adaptable y Level Editor intactos.
- Proyecto local único: `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`. No reinstalar ZIP ni sobrescribir Active.json, borradores, arte o música privados. No publicar recursos completos; solo deltas e índice mediante el publicador autorizado.
- Prioridad: mejorar niveles, espaciado y jugabilidad corporal. No modificar firmware, físicas, detector ni perfil sin una solicitud concreta. Runner independiente.

Las secciones siguientes son historial y pueden describir opciones o procedimientos que ya no están habilitados.

---

# BIOFIT GAME — Relevo operativo para una nueva conversación
**Estado al 28 de noviembre de 2026.** Este documento es el punto de entrada vigente; las notas anteriores se conservan como historial, no como instrucciones de instalación. Leer el README, este relevo y los archivos específicos de la tarea antes de actuar. No pedir al usuario repetir contexto ya documentado. Verificar las referencias Git reales en cada nueva tarea.

## Actualización del 28/11/2026 — prioridades y FW231
El usuario quiere seguir puliendo BIOFIT DASH V6.6 y, posteriormente, optimizar la configuración y calibración de ambos trackers utilizando BMD V1.1/GFA y mediciones controladas. Runner sigue siendo proyecto independiente, no obliga a abandonar DASH ni a iniciar locomoción inmediatamente. Esperar petición concreta y preservar la base aprobada.
- DASH main a80678b6a17ea446d49308fb569ce1cdc0a39438, documentación de aprobación APK; CI [46078311348](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46078311348) completada correctamente. Código aprobado permanece 1543116. El HEAD local documentado por última vez era 1543116; confirmar antes de cambiar.
- BIOFIT-RUNNER ya existe: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER, público, permiso de lectura/escritura confirmado. Al consultar, main 1efdab6bf23b90af66ae5791af836da9b02e7f18 contiene README.md y .gitignore; existen docs/modelo-trabajo-dash (a912357) y feat/trash-dash-bootstrap (599d71a). No asumir contenido o validación de esas ramas sin leerlas. No modificar Runner en este cierre.
- El usuario informa que subió FW231 al tobillo izquierdo. El archivo adjunto BIOFIT_TOBILLO_IZQUIERDO_BASE(2).ino (76514 bytes, Git blob SHA1 35770998cf5a78c0c9e9e81aefa6eeb06a61ff30) coincide exactamente con el .ino de FW231 en 58372c5927c75792395a68606ff9f40fd061fc5b; TRACKER_ID=1. En ambos sketches oficiales el LCD dice literalmente v2.3.0 EXP por etiqueta obsoleta, el Serial anuncia v2.3.1 y BiofitDiagnostic.h declara Version=231. Verificar el firmware efectivamente ejecutado por consulta BMD/STATUS de ambos trackers (FW231 y perfiles confirmados), no sólo por LCD ni hash de .ino; verificar headers completos. No hay confirmación explícita de carga derecha ni STATUS 231 de ambos. Corregir etiqueta LCD en próxima modificación autorizada, preferiblemente derivada de versión única; no reflashear sólo por estética.
- Corrección técnica: el sketch FW231 para esta placa usa IMU_SDA=48, IMU_SCL=47, IMU_INT2=12 y ODR_HZ=224.2. GPIO5/6 pertenece a otro montaje/proyecto, no a la IMU integrada de este firmware. El código es la fuente de verdad. Calibración y configuración persistente: NVS, Erase All Flash Disabled; no garantiza compatibilidad ni calibración correcta tras cambio de montaje.
- Ver [PLAN_VALIDACION_SENSORES.md](PLAN_VALIDACION_SENSORES.md) para protocolo propuesto de verificación y calibración. No se ejecutaron pruebas físicas ni se cambió código/firmware en esta actualización documental.

## 1. Objetivo y arquitectura
BIOFIT GAME es una plataforma de exergaming donde el smartphone Android funciona como consola, Unity como motor y hasta cuatro trackers corporales Waveshare ESP32-S3-LCD-1.47B (IMU QMI8658, I2C interno SDA48/SCL47 según FW231, BLE) como entrada. Primera fase: dos tobillos. Futuro: muñecas, proyección TV, visor VR smartphone y joystick Bluetooth. Se busca una solución económica, incremental y sustentada en señales inerciales reales.
- BIOFIT DASH: juego 2D de desplazamiento lateral inspirado en Geometry Dash, salto corporal, Cube/Ball/Spider, Mini Cube, cinco niveles clásicos adaptados. Repositorio oficial https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH (antes BIOFIT-GAME-UNITY; renombrado, no clonado).
- BIOFIT RUNNER: futuro Endless Runner independiente, tres carriles, locomoción en el lugar y obstáculos. El usuario decidió crear un repositorio propio BIOFIT-RUNNER, NO una rama permanente de DASH. Repositorio ya creado y accesible; consultar actualización vigente al inicio de este documento. No cambiar ni duplicar el proyecto DASH al iniciar Runner. Proponer proyecto Unity independiente y reutilizar sólo módulos compatibles; no copiar todo el juego ni recursos de terceros sin verificar derechos.
- Firmware común: https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware. Futuro motor compartido de movimiento STEP/WALK/RUN/JUMP, todavía no validado. Eventualmente paquete Unity/repo separado si conviene; no imponer esta arquitectura antes de validar.

## 2. Referencias Git y aceptación
| Repositorio / rama | Referencia de código al cierre | Estado |
|---|---|---|
| DASH main | 154311691c4aae0af39aae25ecf7f7e24f329d49 | V6.6 consolidada, Unity y APK aprobadas por usuario |
| DASH feat/bmd-v231 | 154311691c4aae0af39aae25ecf7f7e24f329d49 | Respaldo de código V6.6; main puede recibir commits documentales posteriores |
| DASH feat/bmd-v230 | 995cb8cd35f63da68c679a58ac286da89f3f4bba | Histórica |
| DASH v6.5-desarrollo | 3ed95b2dc2ddfab081c587c68283221c206bf00b | Histórica V6.5 |
| Firmware main | 7afb20df8ace2b4c61153474649d31a36040dee1 | FW229 estable de referencia |
| Firmware feat/diagnostics-v231 | 58372c5927c75792395a68606ff9f40fd061fc5b | FW231 experimental, CI 3/3 |
| Firmware feat/diagnostics-v230 | 0b651c175f43d20b2eb78d9618c7da8c3f150d0c | Histórica; verificar HEAD, no usar SHA viejo como actual |
Otras ramas firmware conservadas: feat/lift-cycle-v229, feat/phase-evidence-v228, fix/imu-state-rest-v227, fix/ble-latency-consolidated. No retirar ramas ni reescribir historia sin autorización específica. GitHub conectado tiene acceso de lectura/escritura al nuevo DASH; permite commits/ramas/fast-forward; creación o renombrado de repositorios requiere intervención del usuario con las herramientas disponibles al cierre. Volver a verificar permisos al iniciar Runner.
CI main [46077282902](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46077282902), 5/5; código UX aprobado edc8738; último código consolidado 1543116. La salida PowerShell del usuario acredita igualdad local/remoto de main y conservación de archivos untracked. APK funciona correctamente según usuario y la da por validada. No hay hash de APK ni medición exhaustiva de cada función; no confundir con validación física. Ver [CONSOLIDACION_V66.md](CONSOLIDACION_V66.md).

## 3. Método de trabajo obligatorio (seis principios)
**ICC — Integridad del control corporal:** conservar firmware, adquisición IMU, detector, BLE BILATERAL LEGACY, parámetros y físicas previamente validadas. No cambiar umbral, ventana, cooldown, gravedad, velocidad o lógica de saltos sin autorización expresa. Referencia histórica: UP_IMPULSE, ventana 180 ms, umbral 0,12 g, refractario individual 320 ms; comprobar código/configuración efectiva antes de citar valores. Cooldown elegible 400–900 ms (pasos 100 ms). Una pareja válida produce una acción; Cube requiere contacto. Teclado, táctil y joystick son secundarios. Adaptar nivel al cuerpo, no al revés.
**DIPL — Desarrollo incremental en proyecto local único:** para DASH mantener C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL, Unity 6000.3.28f1. No clonar/reinstalar para actualizar, no multiplicar ZIPs, no sobrescribir borradores ni archivos excluidos. Unity cerrado antes de Git; fetch/pull --ff-only, sin git add ., reset/clean/checkout destructivos ni force push. Verificar HEAD, rama, archivos concretos y diffs; commit atómico, tests, confirmación real del remoto, luego comandos exactos al usuario. Ante conflicto, detenerse y preservar cambios. Respaldos focalizados sólo si necesarios. Runner será proyecto independiente por diseño, no duplicado de DASH.
**RFD — Recursos y fuentes documentadas:** investigar repositorios/documentación/catálogos reales cuando haga falta, fijar revisión/URL, contrastar licencias. GeomeTry original Christ0u/GeomeTry fijado d922caddb4d21ecb791a266143e279bdb969d42c, submódulo ThirdParty/GeomeTryOriginal, no modificar fuente. Ver ASSET_SOURCES.md y referencias históricas; Kenney es candidato para arte nuevo según licencia.
**BRO — Biblioteca de recursos originales:** RAR Geometry.Dash.v2.207 - copia.rar disponible en fuentes del proyecto si montado; copia local C:\Users\Capo\Desktop\Geometry.Dash.v2.207\Resources y levels. Inspeccionar recursos antes de pedirlos otra vez. No publicar mapas completos, música, atlas, fuentes ni arte propietario sin derechos; ausencia de ejecutable no concede licencia. Preservar .gitignore y archivos locales. No asumir disponibilidad de un adjunto de otro chat. Para Runner priorizar recursos originales propios o con licencia compatible.
**FLM — Full Level Map / Layout:** render exacto programático a partir de coordenadas, sprites, capas y rotaciones reales del mapa; no imagen generativa como sustituto del mapa técnico. Referencias PNG editadas son intención visual, no colliders exactos. Usar antes/objetivo, coordenadas GD y porcentaje HUD, indicar aproximaciones.
**RCA — Registro continuo de avances:** actualizar README/contexto vivo y documentación técnica pertinente en cada cambio; anotar petición, alcance, razón, archivos, commits, pruebas, resultados, limitaciones, decisiones y próximos pasos. Distinguir lo probado por usuario, CI, simulación, datos físicos y lo pendiente. No afirmar compilación, publicación o prueba que no se ejecutó. Mantener trazabilidad de errores y reversión. Verificar y guardar la referencia final; no prometer trabajo fuera de la sesión.

## 4. Operación cotidiana Git/Unity
Carpeta Windows ya existente: C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL. Origin HTTPS https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH.git; usuario ya se encuentra en main. Actualización ordinaria (Unity cerrado):
```powershell
cd "C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL"
git pull --ff-only
git status
git log -1 --oneline
```
GitHub: inspeccionar HEAD y código real; si se publica, actualizar ref con expected SHA, sin force; verificar ramas y Actions. Crear rama experimental cuando corresponda y sólo consolidar tras aprobación. El editor Unity puede requerir ejecutar tools/apply_geometry_compat.ps1 en migraciones específicas (ya ejecutado y APK validada); no repetir instaladores por rutina. No correr prepare_geometry_original para actualización. Documentación sola no requiere nueva APK.
Untracked confirmados: Assets/BIOFIT/Resources/BiofitUi.meta, BiofitUi/, Songs.meta, Songs/, tools/level_editor/changes/BIOFIT_level_1_20261127_155139.json y BIOFIT_level_2_20261127_155341.json. NO borrar ni subir indiscriminadamente. No confundir esos deltas antiguos con los publicados.

## 5. DASH V6.6 — implementación actual
- Assets/BIOFIT/GeomeTry/BiofitGeometryUX.cs: interfaz runtime, selector de cinco niveles, navegación, pausa, Configuración modular C y Personajes. Ambos menús con placas opacas redondeadas 9-slice, borde oscuro/cian, botones lima/cian con relieve, fuente arcade BMFont; BiofitV2BitmapText.cs ajusta tinta visible de etiquetas opt-in, TMP de respaldo con autosize/ellipsis. No hay círculos de paginación ni esquinas decorativas en esos dos menús. BMD interno intacto.
- Configuración: izquierda conexión individual, FW, BUSCAR Y CONECTAR; centro cronómetro real, CSV/RAW/GFA/perfil/ubicación/SYNC y acción INICIAR / FINALIZAR Y DESCARGAR; derecha RAW, SYNC, COOLDOWN, JOYSTICK, SAF, REEXPORTAR CSV. Barra estado conexión/relojes. El botón combinado espera CaptureCompletion y verifica ruta exacta de sesión, nunca exporta una anterior por fallo del guardado. ExportBusy evita duplicados; TRACE/GFA descarga independiente en BMD.
- Personajes: 10x3 por página, Cube/Ball/Spider, todos desbloqueados, persistencia, preview, flechas distintas de volver, 70 Cube / 119 Ball / 69 Spider nominales según arte local. Sin tienda/economía.
- PNG locales conservados: Assets/BIOFIT/Resources/BiofitUi/VehicleMenu/vehicle_menu_bg.png (1672x941, SHA256 a6f77e5bc89d7eb6b2cd47121f315d5ecc7b2b385c47069f8d53e2a7099e6d62), SettingsMenu/settings_menu_bg.png (1678x937, SHA256 121a733142e291ae6c874bc504f4539697535d076290a21dbb6c7181c79aa35a). No reinstalar si presentes. Skins.png excepción versionada según .gitignore; otros assets locales. Recursos no versionados son parte de instalación, no se recuperan sólo con git pull.
- Física de referencia GeomeTry: Cube salto 13.5, vx6.5, gravedad base 9.81*4, Time.timeScale1.5; Mini salto10.5 vx7.8, escala .60. Pads rojo9.5, rosa12.5, amarillo20; celeste invierte gravedad sin impulso fijo. Rojo 13.5 fue revocado y se restauró exactamente. Orbes rojo9.5 rosa12.5 amarillo20 verde13.5 con cambio de gravedad; celeste invierte gravedad. No tocar sin autorización. Archivos BiofitV5Interaction.cs, BiofitThreeModes.cs, BiofitGeomeTryLegacyBridge.cs. Validar exacto contra código si se solicita cálculo.
- Level Editor Unity: Assets/BIOFIT/GeomeTry/Editor/BiofitLevelEditor.cs; catálogo, colocación, copia, giro, espejo, cambios de funciones y colisión, guías de trayectoria, prueba desde X/Y, Undo/Redo. Guardar borrador -> validar -> aplicar al juego (Active local) -> exportar delta -> publicar. Cargar/borrador recupera Working; Cargar activo puede descartar borrador. Exportar nuevamente antes de publicar si se cambia nivel (lastDelta podría quedar del anterior). No aplicar delta dos veces; publicación no equivale a aplicación local.
- Publicador tools/level_editor/level_delta.py: permite origin nuevo BIOFIT-DASH y ramas autorizadas existentes, exige staging vacío, HEAD alineado, SHA de base/objetivo y sólo stages delta + INDEX. Cambio de nombre y prueba de rechazo de origin ajeno ya incluidos. Consultar tests/check_level_delta_publish.py.

## 6. Campaña y archivos de niveles
Base local Assets/BIOFIT/Resources/BiofitStereoLocal/CampaignV5/{slot}/Active.json. Los últimos deltas remotos son referencia, no prueba de hash local. Índice tools/level_editor/changes/INDEX.md. Mantener bases/Working/PreviousActive en su ubicación.
| Nivel | Delta reciente o estado | Registros objetivo del delta | SHA256 objetivo |
|---|---|---:|---|
| 1 Stereo Madness | BIOFIT_level_1_20261127_161858.json | 2985 | eca30db6300626cf8e471a2c4270ef2baecdf99b99fb5574ed2b35b498b5d9b7 |
| 2 Back on Track | BIOFIT_level_2_20261127_162058.json | 1917 | 8aef48ef4f1858816f176c47086a54d92a44e29ed4ef0a46a546951562c6f100 |
| 3 Polargeist | BIOFIT_level_3_20261127_155739.json | 2067 | e124ad3a5fdf05e13c59ca8d2910a50e8df6253cf610341c9179a87bb4517b3e |
| 4 Can't Let Go | sin nuevos deltas V6.6, ref V6.5 | 1871 | cc53076263427535a026c7e0d84c6eeb52e717a2627ef9017390afa548bf0d80 |
| 5 Jumper | sin nuevos deltas V6.6, ref V6.5 | 3351 | 87f253f933656a0da853ccd1ddeb139c653e3ec4c5f75e034998e4f9f4b3c756 |
Publicados 1/2/3; reconstrucción y juego completo no auditados independientemente en este cierre. Git pull no reconstruye Active.json automáticamente. Ver guía LEVEL_EDITOR_V65.md. No afirmar coincidencia sin SHA local.

## 7. Firmware, señales y diagnóstico
Firmware ESP32-S3 QMI8658: FW229 base estable, FW230 perfiles 0–15, FW231 experimental. Usuario informa instalación izquierda de FW231; .ino verificado idéntico a referencia oficial. Confirmar por BMD/STATUS versión real y perfil de cada tracker; instalación derecha no confirmada. Arduino IDE ESP32 core 3.3.5 validado (4.0.0 falló BLEDevice.h), GFX 1.6.9, ESP32S3 Dev Module, USB CDC on boot enabled, CPU240MHz, QIO80MHz/16MB, OPI PSRAM, partición 16M 3MB APP/9.9MB FATFS, Erase All Flash Disabled, USB Hardware CDC/JTAG, upload921600. Firmware/Tobillo_Izquierdo y Tobillo_Derecho, sketches separados. No recalibrar ni flashear sin solicitud.
- FW230 perfiles experimentales: bit1 piso emisión max(upOnG,.12), bit2 rearme supervisado, bit4 gravedad adaptativa, bit8 aislamiento LIFT TX. Perfil0 referencia FW229. Perfil15 prometedor en banco/manos, no validado en tobillos.
- BMD V1.1 usa bloques D,B hasta16 muestras/3 páginas de20B, CRC32, reparación selectiva y nonce; 1024 por pie ~4.6s a ~224Hz, duraciones5/15/30/60s con PSRAM. 2048 muestras pasarían de hasta6144 solicitudes a128 bloques nominales; no confundir con velocidad medida. FW230 había tardado >15min. Transferencia no durante juego; caché RAM, no garantizar reanudación tras reinicio.
- GFA AUTO opcional OFF inicial: 16 ventanas por pie, aprox3s pre/1s post, marcadores por reloj estimado, fallos registrados en CSV maestro. GAMEPLAY_FAILURE no implica intención física ni causa; se registran rechazos y datos parciales, no se atribuyen saltos humanos por conteo de candidatos. Descarga BMD posterior. No sobrescribir banco pendiente. RAW opcional20Hz y sólo registro activo, independiente de TRACE.
- CSV maestro SHA256 y exportación Android MediaStore/SAF, archivos privados preservados. RAW y TRACE asociados sólo por prefijo exacto y verificación. Reconexión manual por MAC, no escaneo general, se preserva enlace sano; bloqueos durante captura/BMD/RAW/exportación.
- Scripts: Assets/BIOFIT/Scripts/BiofitBLEMonitor.cs y .Bmd.cs, BiofitBmdProtocol.cs, BiofitClockAligner.cs, BiofitEventGate.cs, BiofitBilateralJumpDetector.cs. MotionObserved interfaz observacional neutral, no clasificador STEP/WALK/RUN confirmado. Ver BMD_V1_1.md y RCA_20261127_BMD_GFA_LOCOMOCION.md.
- Observaciones previas: saltos omitidos tras pausas y dobles candidatos en pruebas con placas sostenidas en manos; CSV anterior 417 filas,39 EV,seis pares pese a tres saltos reportados, TRACE congelado tarde. No atribuir causa hasta ensayos con trackers bien sujetos en tobillos. Ensayos de banco no sustituyen validación biomecánica. Registrar perfil, cooldown, montaje, vídeo/SYNC, sesiones controladas y fallos, revisar datos antes de tocar detector. Agrupar cambios para evitar recompilar APK y reflashear innecesariamente.

## 8. Próximos pasos y prioridades
DASH V6.6 aprobado funcionalmente; prioridad actual seguir puliendo DASH por indicación del usuario y preparar validación/calibración de sensores. BIOFIT RUNNER ya tiene repositorio independiente; cuando el usuario lo indique, definir juego de tres carriles estilo endless runner, buscar código/arte compatible si solicitado, validar locomoción física (primero marcha/carrera en el lugar con dos tobillos, separación de salto), integrar progresivamente. Reutilizar receptor BLE, alineación, integridad y diagnóstico que se puedan separar del juego, no modificar DASH ni firmware estable por defecto. No declarar detección STEP/WALK/RUN implementada hasta medirla. No crear repos ni retirar ramas automáticamente. Esperar la siguiente tarea concreta del usuario.

## 9. Lecturas y comprobaciones
- README.md y este archivo son entrada actual; CONTEXTO_VIVO.md conserva RCA cronológico y CONTEXTO_ACTUAL.md arquitectura histórica.
- CONSOLIDACION_V66.md, ACEPTACION_BMD231_UX.md: evidencias de aceptación y límites.
- LEVEL_EDITOR_V65.md, tools/level_editor/changes/INDEX.md: mapas y editor.
- GEOMETRY_UI_SKINS_ANDROID_V1.md: historia de interfaz, ignorar instrucciones antiguas de clonar.
- BMD_V1_1.md, RCA_20261127_BMD_GFA_LOCOMOCION.md: diagnóstico y próximos ensayos.
- tests/ y .github/workflows/latency-regression.yml: cinco trabajos CI. Pruebas host y sintaxis no son build Unity independiente.
