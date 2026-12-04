# BIOFIT DASH V6.8.1 FINAL — main (04/12/2026)

**Estado vigente:** el usuario confirmó que la última APK con FW300 AXREV2 funciona bien y autorizó explícitamente integrar toda la rama de desarrollo a main. Rama canónica: `main`; código aprobado `5c5acff4eac3041aa96bd8a0d766f053d2046a35` (CI 5/5 [47424665010](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/47424665010)). [Cierre y relevo V6.8.1](docs/CONSOLIDACION_V681.md), [auditoría FW300](docs/FW300_DASH_V681.md), [protocolo obligatorio PowerShell](AGENTS.md).

- Campaña: Stereo Madness (ID 1), Polargeist (ID 3), Base After Base (ID 5) y Resistencia (ID 6). Delta publicado e66a4ee conservado. No reinstalar ni reaplicar mapas privados.
- Dos tobillos FW300 AXREV1 o AXREV2 homogéneos, BMD15, EVENT UP bilateral, CAL vertical + IMU sin exigir XYZ. AXES/AXREF/RAW apagados; AXPAIR apagado en AXREV2; no se requiere MTU ampliado. FW230/231 homogéneos conservados en software.
- Cooldown 400–900 ms, física, editor, joystick, CSV y GFA convencional automático conservados. SAF solo exporta; GFA avanzado desactivado. Unity: BIOFIT → Abrir Main Menu / Level Editor / Compilar APK.
- No modificar RUNNER ni firmware en este repositorio. Próxima tarea según usuario. Aprobación funcional comunicada por el usuario, no ensayo cuantitativo exhaustivo; CSV comparativo, latencia gesto-píxel, hashes de Active locales y recepción a 100 Hz en RUNNER no certificados aquí.

**Todo lo que sigue es historial de versiones, no instrucciones vigentes.** Cuando una nota antigua diga que main está intacta, que una rama experimental es la activa o que falta la prueba inicial AXREV2, se refiere a su fecha de publicación. Las ramas previas se conservan como respaldo, no son la rama ordinaria de desarrollo.

---

# BIOFIT DASH V6.8.1 — FW300 AXREV2/1

Rama `feat/v681-fw300-axrev2`, base V6.8.0a `92823da` probada por el usuario. [Auditoría e integración](docs/FW300_DASH_V681.md). Conserva BMD15, CAL vertical sin XYZ, CSV y detector bilateral. AXPAIR apagado en AXREV2; AXREV1 sigue compatible. Validación física AXREV2 pendiente. Leer AGENTS.md.

---

# BIOFIT DASH V6.8.0 candidata — compatibilidad FW300 AXREV1

Rama `feat/v680-fw300-axrev1`, basada en V6.7.5 y el delta Base After Base e66a4ee. Ver [integración FW300]( docs/FW300_DASH_V680.md ) y AGENTS.md. BMD15 bilateral, AXES/AXREF/RAW OFF, versiones iguales y verificación de revisión, perfil, reloj y estado. Validación física pendiente. No modifica los mapas ni el firmware.

**Hotfix V6.8.0a (04/12/2026):** DASH no exige calibración anatómica XYZ para UP; conserva CAL vertical e IMU, y permite CSV diagnóstico con perfil FW300 confirmado aunque el control esté bloqueado. Ver documento FW300. Validación física pendiente.

---

# BIOFIT DASH V6.7.5 — Campaña reducida (02/12/2026)

> **Instrucción obligatoria para nuevas conversaciones de IA (02/12/2026):** leer [AGENTS.md — protocolo PowerShell](AGENTS.md) antes de proponer o entregar cambios. Después de publicar, proporcionar un único bloque PowerShell completo, seguro y listo para copiar y pegar, con directorio, rama real, comprobación de cambios locales, `git pull --ff-only`, comprobación de errores y commit esperado. No dar comandos aislados ni pedir reinstalaciones innecesarias.

Rama experimental `feat/v675-three-level-campaign`, derivada de main `24d15ddfdba42dd7f349733dcb9a1616e4142447` (incluye las últimas publicaciones de niveles). Solo tres niveles jugables: NIVEL 1 Stereo Madness (ranura fuente 1), NIVEL 2 Polargeist (ranura fuente 3), NIVEL 3 Base After Base (ranura fuente 5), más Modo Resistencia sin cambios. Las tarjetas numeradas crecen de 283×260 a 350×322; se reutiliza el arte numerado 1–3, sin nombre debajo. Resistencia conserva arte, tamaño y posición. Level Editor, vista de prueba, rutas de borradores, validación y publicación alineados con las ranuras fuente; los IDs y JSON no se renumeran. Back on Track y Dry Out dejan de ser seleccionables y verificaciones de campaña, pero sus recursos/historial quedan locales para volver a main sin reinstalar. Unity puede seguir empaquetando recursos históricos de Resources; no se modifica ni elimina ningún archivo privado. Main permanece intacta. No descargar ZIP ni reaplicar deltas. Ver [CAMPANA_V675.md](docs/CAMPANA_V675.md).

---

# BIOFIT DASH V6.7.4 — Pad violeta (02/12/2026)

Nuevo pad opcional ID local 900006, función violetPad, impulso vertical inicial 13,5 unidades/s de simulación (rosa permanece 12,5; rojo 9,5; amarillo 20). Misma forma, tamaño y contacto automático del rosa, respeta gravedad normal/invertida y los modos Cube/Mini/Ball/Spider existentes. Color violeta RGB de referencia 150/52/210 por recolor local, preservando alpha y contorno neutro; mismo aspecto en runtime, catálogo, canvas y FLM. Level Editor → Impulsos / orbes → Impulso violeta (13,5); guía de trayectoria usa la constante del runtime. No se añade a ningún mapa automáticamente. Sin cambios al firmware ni a la física global.

El delta del usuario publicado en 8be3efd (nivel 5, 147 ediciones, 210 altas, 108 bajas, 2248 registros objetivo) se conserva sin modificaciones. CI anterior V6.7.3 aprobada 5/5; la publicación 8be3efd falló en el contrato de base histórica, no en Git. Se registra la base de Base After Base verificada por SHA-256 directamente contra Active.json del ZIP V6.7.2 (2146 registros), conservando bases históricas. La validación de metadatos no certifica jugabilidad ni el hash reconstruido sin los recursos privados. Actualizar main con Unity cerrado; sin ZIP adicional. Ver [PAD_VIOLETA_V674.md](docs/PAD_VIOLETA_V674.md).

---

# BIOFIT DASH V6.7.3 — Limpieza del catálogo y selector (02/12/2026)

Se corrigen dos detalles de V6.7.2 por solicitud del usuario: catálogo del Level Editor con una entrada por función de portal (Cube, Ball, Spider, mini, tamaño normal, gravedad normal e invertida), priorizando las plantillas estándar y usando un par de texturas completo de mapas si falta la plantilla. No se ofrecen partes de portales como decoración suelta. Los demás objetos conservan variantes por ID, función y texturas. En el selector gráfico, las cinco tarjetas muestran únicamente NIVEL 1–5; se retira la etiqueta pequeña Base After Base agregada en V6.7.2. Se conserva el nombre en el modal de velocidad y Level Editor. Sin cambios de mapas, texturas, firmware, física ni registro. Actualizar con Unity cerrado mediante git pull --ff-only en main; no requiere otro ZIP. Validación host de contratos y revisión visual Unity separadas.

---

# BIOFIT DASH V6.7.2 — Base After Base (candidato de nivel, 02/12/2026)

El nivel 5 se reemplaza por Base After Base, extraído de la copia del usuario de Geometry Dash 2.207 (Resources/levels/5.txt). Se conservan 2146 registros, raw y geometría fuente; una nave pasa a Spider y siete orbes amarillos a su equivalente rojo BIOFIT. Se mantienen tres monedas, seis pads, cuatro portales de gravedad y 20 triggers de color/efectos. El archivo musical original se instala localmente. Campaña 1–4 y resistencia, perfil 15, cooldown, firmware y menú Unity V6.7.1 intactos. Nuevo slot local CampaignV672/5 y borradores Builds/BiofitLevelEditorBaseAfterBase/5. Instalar únicamente el paquete privado incremental BIOFIT_BaseAfterBase_V672.zip; el instalador archiva Clutterfunk fuera de Assets sin destruir su trabajo. No publicar recursos de terceros. Ver [BASE_AFTER_BASE_V672.md](docs/BASE_AFTER_BASE_V672.md). Fidelidad estructural verificada; no afirmar equivalencia pixel a pixel ni jugabilidad Unity hasta ensayo físico/visual.

---

# BIOFIT DASH V6.7.1 — Limpieza de herramientas de desarrollo (01/12/2026)

**Versión vigente de trabajo en `main`, aprobada por el usuario como actualización de mantenimiento.** Se conserva la V6.7 FINAL como base funcional sin cambios de gameplay, firmware, BLE, perfil 15, cooldowns, niveles ni exportación CSV. El menú superior de Unity **BIOFIT** tiene exactamente tres accesos directos:

- **Abrir Main Menu**: abre la escena principal existente; pulsar Play para ejecutarla.
- **Level Editor**: abre el editor de niveles existente.
- **Compilar APK**: usa el compilador vigente de tres modos (BLE LEGACY), con sus verificaciones y salida a Builds.

Se retiran los otros 16 accesos históricos, no sus métodos internos. No ejecutar instaladores antiguos ni buscar los submenús anteriores. Actualizar con Unity cerrado mediante `git pull --ff-only` en main; no reinstalar recursos ni alterar archivos locales. Véase [CONSOLIDACION_V671.md](docs/CONSOLIDACION_V671.md) para alcance y validación. Las instrucciones siguientes son históricas cuando mencionan nombres de menú anteriores.

---

# BIOFIT DASH — V6.7 FINAL · referencia funcional (01/12/2026)

**Validación automatizada de cierre:** 5/5 trabajos aprobados en [`ed6fc53`](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/commit/ed6fc53f44f5addb1c2a34f50610d19d8ea6a4c5), [GitHub Actions 46683927719](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/46683927719): regresión integral, sintaxis C#, compatibilidad Windows, replay firmware y exportación Android (contratos fuente). El cierre documental posterior no cambia código ni tests. Esta validación no certifica una APK física.

**Cierre de etapa aprobado por el usuario el 1 de diciembre de 2026.** V6.7 sustituye V6.6 como versión de referencia para continuar el diseño de niveles. Leer primero [CONSOLIDACION_V67.md](docs/CONSOLIDACION_V67.md) y [RELEVO_PROYECTO.md](docs/RELEVO_PROYECTO.md). El usuario confirmó el menú corregido en Unity, la buena jugabilidad previa con perfil 15/600 ms y las pruebas locales de código y publicación; solicitó expresamente dar esta versión por final. No hay confirmación de compilación e instalación de la APK consolidada ni medición física independiente de la configuración automática en esa APK. Aceptación funcional de etapa, no certificación exhaustiva Android/BLE.

- Perfil 15 fijo: umbral 0,12 g, rearme supervisado, gravedad adaptativa, aislamiento de LIFT TX. Se consulta/aplica y verifica en ambos trackers al conectar o reconectar; control BLE bloqueado hasta confirmación. FW231 de referencia, sin reflasheo.
- Cooldowns configurables 400, 500, 600, 700, 800, 900 ms; 600 ms referencia, no valor obligatorio ni cambio de persistencia.
- Menú BMD/GFA/RAW retirado. Registro convencional y exportación de un único CSV maestro de Unity con SHA-256; sin descarga de firmware. Bancos anteriores se congelan si activos, sin borrarlos. Código diagnóstico histórico reservado a pruebas internas.
- Cinco niveles (Stereo Madness, Back on Track, Polargeist, Dry Out, Clutterfunk) + Resistencia; Cube/Ball/Spider y Mini Cube; seis velocidades 0.5–1.0; interfaz adaptable y Level Editor intactos.
- Proyecto local único: `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`. No reinstalar ZIP ni sobrescribir Active.json, borradores, arte o música privados. No publicar recursos completos; solo deltas e índice mediante el publicador autorizado.
- Prioridad: mejorar niveles, espaciado y jugabilidad corporal. No modificar firmware, físicas, detector ni perfil sin una solicitud concreta. Runner independiente.

Las secciones siguientes son historial y pueden describir opciones o procedimientos que ya no están habilitados.

---

# BIOFIT DASH — V6.7 experimental
Rama de trabajo: campaña, velocidad y resistencia. Leer [RCA V6.7](docs/RCA_V67_CAMPAIGN_PLAYBACK_ENDURANCE.md). Requiere preparación local de nuevos mapas y arte; main V6.6 permanece intacta. No se ha validado Unity/Android.

---

# BIOFIT DASH — V6.6 validada; continuación y calibración

Leer [RELEVO_PROYECTO.md](docs/RELEVO_PROYECTO.md) y [PLAN_VALIDACION_SENSORES.md](docs/PLAN_VALIDACION_SENSORES.md). Prioridad actual: pulir DASH y preparar validación física BMD/GFA. Runner existe independientemente. FW231 izquierdo reportado; versión BLE y ambos montajes pendientes de confirmar. Las notas siguientes son históricas.

---

# BIOFIT DASH — V6.6 estable de trabajo (Unity y APK aprobadas)

**27/11/2026:** el usuario confirma que la APK V6.6 funciona correctamente y la da por validada. Main consolidada y sincronizada en su PC a `154311691c4aae0af39aae25ecf7f7e24f329d49`; CI 5/5. Repositorio oficial [BIOFIT-DASH](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH). **Para una nueva conversación: leer primero [RELEVO_PROYECTO.md](docs/RELEVO_PROYECTO.md)** y [CONSOLIDACION_V66.md](docs/CONSOLIDACION_V66.md). Se preservan código, niveles, recursos y firmware; validación biomecánica específica pendiente. Runner será repositorio independiente. Las notas siguientes son históricas.

---

# BIOFIT DASH — V6.6 (cierre de trabajo Unity)

Repositorio oficial: [BIOFIT-DASH](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH). Versión aprobada por el usuario; consolidación solicitada en main. [Registro V6.6](docs/CONSOLIDACION_V66.md). El cierre conserva los recursos locales, los deltas y la infraestructura BMD V1.1/GFA; la APK definitiva y la validación física siguen pendientes. La rama de trabajo histórica feat/bmd-v231 se conserva. Las secciones siguientes son historial, no instrucciones vigentes. No clonar ni reinstalar el proyecto existente.

---

# BIOFIT DASH — V6.5 + BMD V1.1 / GFA y UX arcade (aceptación Unity)

**27/11/2026:** versión de trabajo aprobada por el usuario en Unity, código `edc873860dfa88e38213aee27e8c95f57976938c`, CI 5/5. Rama activa `feat/bmd-v231`; `main` permanece en V6.5 anterior. [Registro de aceptación y organización de ramas](docs/ACEPTACION_BMD231_UX.md). La APK aprobada previamente corresponde a una revisión anterior; recompilación y validación Android de los menús actuales pendientes. Las secciones siguientes son historial. No fusionar ni eliminar ramas sin autorización expresa.

---

# BIOFIT DASH — V6.5 + BMD experimental

Rama feat/bmd-v230. Se añade BMD V1 con configuración FW230, diagnóstico sombra y exportación de trace; [procedimiento, alcance y límites](docs/BMD_V1.md). Main V6.5 intacta. Pruebas host y APK/ensayo físico pendientes al publicar.

---

# BIOFIT DASH — V6.5 aprobada como versión estable de trabajo

26/11/2026: el usuario informa que compiló y probó satisfactoriamente su última APK, y autoriza cerrar esta versión tras corregir CI. La captura de PowerShell acredita HEAD local y remoto `ffa907d6baa7974b8152b9622026679f2981a52a` en `v6.5-desarrollo`, diff versionado vacío y coincidencia de los cinco SHA-256 de Active.json con deltas/manifiestos remotos. No acredita compilación independiente ni todos los casos BLE. CI 5/5 verificado en `aad9ca3edcbb7106a662870ca78c932605bbe30e` ([ejecución 45906168297](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/actions/runs/45906168297)). Consolidación autorizada por fast-forward de `main` a este cierre documental, descendiente directo del código verificado; confirmar HEAD remoto. La rama v6.5-desarrollo se conserva. La corrección no cambió código de juego ni mapas. Leer [CONSOLIDACION_V65.md](docs/CONSOLIDACION_V65.md), [guía V6.5](docs/LEVEL_EDITOR_V65.md) y [validación](tools/level_editor/VALIDACION_V65.json). Las secciones siguientes son históricas; conservar ICC/DIPL/RFD/BRO/FLM/RCA. No reinstalar, no subir recursos locales no versionados ni modificar firmware, físicas o mapas. Pendiente: diagnosticar degradación de saltos consecutivos, sin atribuir todavía causa ni modificar detector.

---

# BIOFIT DASH — V6.5 desarrollo (rama v6.5-desarrollo)

26/11/2026: rama creada por autorización expresa desde main V6.4 estable. [Guía V6.5](docs/LEVEL_EDITOR_V65.md): vista real del motor, prueba de borrador desde X/Y, catálogo local ampliado y alineado, Red Pad 9.5, Mini Cube experimental (escala .60, velocidad 7.8, salto 10.5), skins Ball/Spider y carrera reconstruida a partir de recursos locales. Código publicado; CI de host 5/5 en a6f08fe, instalación/pruebas Unity y APK pendientes. Los mapas y borradores se conservan; main no se modifica. Consultar la guía antes de continuar. No reinstalar ni subir arte original. Los textos siguientes son historial V6.4. Esperar instrucciones del usuario.

---

# BIOFIT DASH — V6.4 aprobada como versión estable de trabajo

**26/11/2026:** el usuario probó V6.4, aprobó su funcionamiento y autorizó incorporar todos los avances a main y retirar niveles-mejorados después de corregir CI. Main será la única rama de trabajo tras completar la integración. Leer [CONSOLIDACION_V64.md](docs/CONSOLIDACION_V64.md), [guía del editor](docs/LEVEL_EDITOR_V64.md), [índice de deltas](tools/level_editor/changes/INDEX.md) y [validación](tools/level_editor/VALIDACION_V64.json). Las secciones siguientes son historial (V6.3 y V6.4 experimental), no instrucciones vigentes para la rama. Verificar HEAD remoto para confirmar integración y retirada. Estado objetivo: Stereo Madness 2991, Back on Track 1920, Polargeist 2111, Can't Let Go 1871, Jumper 3351; total 12244 registros reconstruibles a partir de bases locales y deltas. No recrear ramas retiradas ni reinstalar desde cero. Mantener ICC/DIPL/RFD/BRO/FLM/RCA. Próximas modificaciones: esperar indicaciones del usuario. La aprobación es de trabajo, no certificación exhaustiva Unity/Android/BLE; no afirmar que Active local coincide sin comprobar sus hashes.

---

# BIOFIT DASH — V6.4 experimental / Level Editor 1.0

Rama niveles-mejorados: herramienta de edición de niveles exclusiva de Unity y corrección visual inicial de Cube. **La versión estable sigue siendo V6.3 en main.** V6.4 está publicada en esta rama; el usuario ya abrió el editor, editó Stereo Madness y publicó su primer delta (2998 registros). Las pruebas completas de jugabilidad, APK, BLE y aplicación a Active local permanecen pendientes. Leer [guía del editor](docs/LEVEL_EDITOR_V64.md), [contexto actual](docs/CONTEXTO_ACTUAL.md) y [deltas experimentales](tools/level_editor/changes/INDEX.md). No fusionar sin validación y autorización.

---

# BIOFIT DASH — V6.3 Campaña Clásica / niveles mejorados

Versión estable de trabajo aprobada por el usuario el 24/11/2026. Leer [contexto actual](docs/CONTEXTO_ACTUAL.md), [relevo](docs/CONTEXTO_VIVO.md) y [referencias visuales](docs/referencias/V63/README.md). Los mapas originales y otros recursos de terceros se conservan localmente; consultar la reconstrucción documentada.

---

# BIOFIT DASH — Campana Clasica V5

Version principal aprobada provisionalmente por el usuario el 24/11/2026. Leer primero [Contexto actual](docs/CONTEXTO_ACTUAL.md) y [relevo](docs/CONTEXTO_VIVO.md). Los recursos locales se conservan intactos. Esta consolidacion publica codigo y configuracion; las decisiones sobre publicacion de recursos de terceros quedan pendientes. El texto siguiente es el README historico.

---

# BIOFIT DASH — juego principal (Cube · Ball · Spider)

Proyecto de exergaming en Unity para Android. Dos sensores Waveshare ESP32-S3/QMI8658 en los tobillos controlan **Cube, Ball y Spider** mediante el **mismo detector BLE BILATERAL LEGACY**.

**Rama canónica: `main`.** Esta rama ya incorpora la base GeomeTry original, el código BLE de LEGACY y los cinco niveles de ~60 segundos adaptados a saltos corporales. No se necesitan ramas experimentales para construir el juego.

| Nivel | Modo | Duración nominal |
|---|---|---|
| 1 | Cube | ~60 s |
| 2 | Ball | ~60 s |
| 3 | Spider | ~60 s |
| 4 | Cube → Ball → Spider → Cube | ~60 s |
| 5 | Cube → Ball → Spider → Cube → Ball | ~60 s |

- **Cube:** salto y física originales.
- **Ball:** invierte gravedad y viaja entre piso y techo.
- **Spider:** teletransporte a la superficie opuesta con efecto de transición.
- **Portales:** cambios automáticos de personaje.
- **Control:** umbral UP en Unity 0,12 g, emparejamiento 180 ms, cooldown 900 ms; sin cambios en firmware ni física del cubo.
- **Validación:** el usuario probó la versión en Unity Editor; Android con ambos ESP32 sigue pendiente.

## Descargar y preparar en Windows

Con Unity cerrado y desde PowerShell, en una carpeta nueva:

```powershell
cd "C:\Users\Capo\Documents"
git clone --recurse-submodules https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH.git BIOFIT-DASH-PRINCIPAL
cd ".\BIOFIT-DASH-PRINCIPAL"
powershell -NoProfile -ExecutionPolicy Bypass -File ".\tools\prepare_geometry_original.ps1"
```

La preparación importa los recursos GeomeTry y busca automáticamente las **cuatro imágenes locales de la interfaz** en copias anteriores del proyecto. Los PNG `LevelSelect.png`, `Skins.png`, `Back.png`, `Pause.png` **no están en GitHub** por su procedencia no aclarada; una PC nueva necesita aportarlos una vez. Los gráficos experimentales de Ball/Spider y portales se generan mediante código y sí están disponibles al clonar.

Unity 6.3 LTS 6000.3.28f1:
1. `BIOFIT > GeomeTry UX > 1. Configurar modulo tactil Android`
2. `BIOFIT > GeomeTry UX > 2. Verificar UX y recursos`
3. `BIOFIT > GeomeTry ORIGINAL > 8. Verificar niveles 3 MODOS (60 s)`
4. `BIOFIT > GeomeTry ORIGINAL > 4. Activar URP original para probar en Play`; abrir Main Menu (opción 2)
5. Android: cambiar plataforma y usar **`BIOFIT > GeomeTry ORIGINAL > 9. Compilar BIOFIT 3 MODOS (BLE LEGACY)`**

La APK independiente es `com.biofitgame.threemodeslab` y se guarda en `Builds/`.

## Documentación y código principal

- **[CONTEXTO VIVO — iniciar nueva conversación](docs/CONTEXTO_VIVO.md)**: último estado verificado, novedades, pendientes, próximas tareas y protocolo de actualización por paso.
- **[CONTEXTO ACTUAL](docs/CONTEXTO_ACTUAL.md)**: arquitectura completa, estructura de assets, BLE, mapas, instalación, validaciones y restricciones.
- [Contexto maestro histórico completo](docs/CONTEXTO_MAESTRO_HISTORICO.md): documentación detallada previa, preservada en `main` como archivo de referencia.
- [Diseño de los cinco niveles y tres modos](docs/TRES_MODOS_60S_BILATERAL.md).
- [Niveles progresivos (candidata de 1,5 s)](docs/NIVELES_PROGRESIVOS_1500MS.md): diseño, arte local y validación pendiente.
- `Assets/BIOFIT/GeomeTry/BiofitThreeModes.cs`: Ball, Spider, portales y gráficos temporales.
- `Assets/BIOFIT/GeomeTry/BiofitGeomeTryLegacyBridge.cs`: entrada bilateral hacia personaje activo.
- `Assets/BIOFIT/Resources/BiofitThreeModes/`: cinco mapas JSON.
- `ThirdParty/GeomeTryOriginal`: fuente original como submódulo; se copia mediante preparador, sin modificar fuente.
- `tools/restore_local_biofit_ui.ps1`: recuperación segura de los PNG de interfaz desde un proyecto local anterior.

El firmware ESP32 se mantiene en el repositorio separado [BIOFIT-GAME-Firmware](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware). No se deben confundir los 900 ms de cooldown con la latencia del BLE.
