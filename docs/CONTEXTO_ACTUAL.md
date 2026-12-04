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

**Cierre de etapa aprobado por el usuario el 1 de diciembre de 2026.** V6.7 sustituye V6.6 como versión de referencia para continuar el diseño de niveles. Leer primero [CONSOLIDACION_V67.md](CONSOLIDACION_V67.md) y [RELEVO_PROYECTO.md](RELEVO_PROYECTO.md). El usuario confirmó el menú corregido en Unity, la buena jugabilidad previa con perfil 15/600 ms y las pruebas locales de código y publicación; solicitó expresamente dar esta versión por final. No hay confirmación de compilación e instalación de la APK consolidada ni medición física independiente de la configuración automática en esa APK. Aceptación funcional de etapa, no certificación exhaustiva Android/BLE.

- Perfil 15 fijo: umbral 0,12 g, rearme supervisado, gravedad adaptativa, aislamiento de LIFT TX. Se consulta/aplica y verifica en ambos trackers al conectar o reconectar; control BLE bloqueado hasta confirmación. FW231 de referencia, sin reflasheo.
- Cooldowns configurables 400, 500, 600, 700, 800, 900 ms; 600 ms referencia, no valor obligatorio ni cambio de persistencia.
- Menú BMD/GFA/RAW retirado. Registro convencional y exportación de un único CSV maestro de Unity con SHA-256; sin descarga de firmware. Bancos anteriores se congelan si activos, sin borrarlos. Código diagnóstico histórico reservado a pruebas internas.
- Cinco niveles (Stereo Madness, Back on Track, Polargeist, Dry Out, Clutterfunk) + Resistencia; Cube/Ball/Spider y Mini Cube; seis velocidades 0.5–1.0; interfaz adaptable y Level Editor intactos.
- Proyecto local único: `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`. No reinstalar ZIP ni sobrescribir Active.json, borradores, arte o música privados. No publicar recursos completos; solo deltas e índice mediante el publicador autorizado.
- Prioridad: mejorar niveles, espaciado y jugabilidad corporal. No modificar firmware, físicas, detector ni perfil sin una solicitud concreta. Runner independiente.

Las secciones siguientes son historial y pueden describir opciones o procedimientos que ya no están habilitados.

---

# Entrada vigente — V6.6

[RELEVO_PROYECTO.md](RELEVO_PROYECTO.md) contiene las referencias actuales, reglas, arquitectura y tareas pendientes. V6.6 aprobada en Unity y APK; no reinstalar. Las secciones siguientes son históricas.

---

# Estado vigente — V6.6

Consultar [CONSOLIDACION_V66.md](CONSOLIDACION_V66.md) y [CONTEXTO_VIVO.md](CONTEXTO_VIVO.md). Repositorio oficial https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH; proyecto local único sin reinstalación. Las secciones siguientes son historial.

---

# BIOFIT DASH — V6.5 + BMD experimental

Rama feat/bmd-v230. Se añade BMD V1 con configuración FW230, diagnóstico sombra y exportación de trace; [procedimiento, alcance y límites](BMD_V1.md). Main V6.5 intacta. Pruebas host y APK/ensayo físico pendientes al publicar.

---

# BIOFIT DASH — V6.5 aprobada como versión estable de trabajo

26/11/2026: el usuario informa que compiló y probó satisfactoriamente su última APK, y autoriza cerrar esta versión tras corregir CI. La captura de PowerShell acredita HEAD local y remoto `ffa907d6baa7974b8152b9622026679f2981a52a` en `v6.5-desarrollo`, diff versionado vacío y coincidencia de los cinco SHA-256 de Active.json con deltas/manifiestos remotos. No acredita compilación independiente ni todos los casos BLE. CI 5/5 verificado en `aad9ca3edcbb7106a662870ca78c932605bbe30e` ([ejecución 45906168297](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-UNITY/actions/runs/45906168297)). Consolidación autorizada por fast-forward de `main` a este cierre documental, descendiente directo del código verificado; confirmar HEAD remoto. La rama v6.5-desarrollo se conserva. La corrección no cambió código de juego ni mapas. Leer [CONSOLIDACION_V65.md](CONSOLIDACION_V65.md), [guía V6.5](LEVEL_EDITOR_V65.md) y [validación](../tools/level_editor/VALIDACION_V65.json). Las secciones siguientes son históricas; conservar ICC/DIPL/RFD/BRO/FLM/RCA. No reinstalar, no subir recursos locales no versionados ni modificar firmware, físicas o mapas. Pendiente: diagnosticar degradación de saltos consecutivos, sin atribuir todavía causa ni modificar detector.

---

## V6.5 — función en selección múltiple (26/11/2026)

El usuario solicita cambiar la función de varios objetos a la vez. Se añade al inspector de selección múltiple el mismo listado Kinds que usa la selección individual. Si los tipos difieren, se muestra «Funciones distintas» sin modificar nada; elegir una función la aplica a todos los seleccionados que tengan un tipo diferente. Una operación equivale a un paso Undo/Redo. Los objetos que cambian recuperan collisionMode=0 (colisión original del tipo elegido), evitando que un override previo contradiga solid/hazard/decoration; los que ya tienen el tipo elegido no cambian. Se conservan sprites, ID, posiciones, rotaciones, dimensiones, capas, índices y demás campos. Se rechaza toda la operación antes de mutar si excede tres monedas o convierte en visible un objeto sin sprites. No se alteran mapas o borradores durante la instalación ni se modifica el inspector individual, el runtime, las físicas, BLE, firmware, APK o main. Misma rama v6.5-desarrollo. Sin ZIP, sincronizar con Unity cerrado. Pruebas estructurales añadidas, prueba de interfaz Unity pendiente.

---

## V6.5 — transformar selección individual o múltiple (26/11/2026)

Se agregan controles al inspector para girar -90/+90/180 grados, ángulo manual, Espejo X (izquierda/derecha) y Espejo Y (arriba/abajo), tanto en selección individual como múltiple. Opción Como grupo activada por defecto: pivote en el centro de la caja delimitadora de los centros GD seleccionados; rotación rígida de posiciones y orientaciones según convención GD horaria, reflejo global con conjugación de ángulo y cambio de flip local. Desactivada: transforma cada objeto en su centro sin mover coordenadas. Q/E giran -/+90, Shift+Q/E -/+15, fuera de edición de texto y sin Ctrl/Alt. No se aplica snap a la transformación rígida para conservar la geometría relativa; se elimina ruido numérico cercano a enteros. Se comprueban coordenadas antes de escribir; si salen del intervalo horizontal del nivel se rechaza toda la operación. Shift conserva desplazamiento local de trigger extendido de portal respecto a su centro; no se cambia tipo de portal, dirección semántica de gravedad, propiedades físicas, índices ni capas. Una operación equivale a un paso Undo. Solo código Editor y pruebas/documentación; no cambia mapas existentes, runtime, BLE, firmware, APK ni main. Validación visual Unity pendiente. Sincronizar v6.5-desarrollo con Unity cerrado, sin ZIP.

---

## V6.5 — guía de trayectorias en el editor (26/11/2026)

El usuario solicitó visualizar el recorrido al seleccionar un pad u orbe, sin entrar a Play Mode. Se añade exclusivamente a BiofitLevelEditor.cs: una selección individual de pad/orbe dibuja curva discontinua con flecha, punto de altura máxima para impulsos ordinarios, etiquetas y alcance; desaparece al deseleccionar, seleccionar varios u ocultarla. Cube/Ball/Spider comparten exactamente la curva ideal de velocidad 6,5 u/s y gravedad 4×Physics2D.gravity.y (39,24 u/s² con configuración actual), por eso se etiquetan juntos en amarillo, no se inventan diferencias. Mini Cube usa 7,8 u/s, curva celeste opcional y centro inicial escalado .60. Las constantes de orbes rosa/rojo/verde se leen del código de interacción; amarillo 20 y celeste 0 reflejan implementación actual. Modelo en GD (30 GD por unidad): x=x0+30 vx t; y=y0+30(vy t+0.5 ay t²). Sin alterar físicas, motor ni BLE. Orbes parten de su centro ideal; pads del centro estimado del personaje a ±15 GD respecto del objeto (Mini ±9 GD), no se calcula contacto exacto. Gravedad inicial seleccionable normal/invertida en propiedades, independiente del spawn; no se infiere automáticamente de portales. Impulsos regulares terminan a la misma altura inicial; celeste/verde y pad gravitatorio invierten aceleración y muestran horizonte configurable 0,25–2 s de simulación (1 s inicial), no un aterrizaje calculado. Verde 13,5 u/s hacia nueva superficie. Guía ignora colisiones, integración discreta, portales, acciones posteriores, latencia y cooldown; las posiciones reales de activación varían. Usa el lienzo existente, no persiste datos ni se incluye en APK; no modifica mapas ni recursos. No sustituye Jugar desde aquí. Se mantiene rama v6.5-desarrollo y main V6.4 intacta. Pruebas de contratos y comprobaciones numéricas ideales añadidas; compilación y validación visual en Unity pendientes. Sin ZIP, sincronizar con git pull --ff-only origin v6.5-desarrollo con Unity cerrado.

---

## V6.5 — pads y orbes para Ball y Spider (26/11/2026)

El usuario autorizó extender los cuatro pads y cinco orbes a Ball y Spider. Se limita la ampliación a IsPad/IsOrb: no cambia los portales de tamaño/gravedad, Ship, ni Cube normal/mini/invertido. Pads amarillo 20, rosa 12,5, rojo 9,5 u/s contra gravedad actual; celeste invierte gravedad y pone Vy=0. Orbes amarillo/rosa/rojo aplican esas mismas magnitudes; celeste invierte y pone Vy=0; verde invierte y aplica 13,5 u/s hacia la nueva superficie. Ball/Spider mantienen vehículo, tamaño, velocidad horizontal, hitbox y magnitud de gravedad; Spider actualiza flipY. Los impulsos gravitatorios no teletransportan al Spider: lo hacen caer/acelerar físicamente hacia la nueva superficie. Un pad se activa por contacto sin evento corporal; orbes de Ball/Spider usan la acción discreta existente TryPulse (BLE aceptado, teclado, joystick, mouse), con prioridad antes de SurfaceContact: exige intersección real del trigger y collider mediante Collider2D.Distance, consume un solo orbe disponible y retorna antes de la inversión/teletransporte ordinario. Se conserva la guardia .12s del motor, el cooldown BLE configurable y el comportamiento de un uso por instancia de personaje. Sin contacto con orbe disponible se conserva la acción habitual. No hay salto en cola ni se aumenta la zona del orbe. No se modifican firmware, bridge BLE, detector, constantes previas, recursos, niveles, borradores, main ni exclusiones. Pruebas estructurales actualizadas; validación semántica Unity, Android y sensores pendiente. Sincronizar v6.5-desarrollo con Unity cerrado; no requiere ZIP ni importación de arte. Probar cada vehículo con gravedad normal e invertida; confirmar que un pulso no activa orbe y teletransporte a la vez.

---

## V6.5 — cuatro orbes adicionales (26/11/2026)

Usuario autorizó orbes rosa, rojo, celeste y verde para diseño didáctico de niveles. Se agregan kinds pinkOrb/redOrb/blueOrb/greenOrb e IDs locales reservados 900002–900005 (no IDs originales), plantillas 30×30 GD con ring_01, categoría Impulsos / orbes. Todos usan la zona existente de 1,05×1,05 Unity, activación voluntaria, una vez por instancia de Cube, no por mero contacto. Cube normal usa el pulso BLE existente; mini/invertido usan TryPulse existente. Teclado, mouse y joystick mantienen comportamiento del amarillo. Ball/Spider no activan estos orbes. Rosa 12,5 u/s y rojo 9,5 u/s opuestas a gravedad; celeste cambia gravedad y pone velocidad Y en cero; verde cambia gravedad y aplica 13,5 u/s hacia la nueva superficie de apoyo (valor experimental BIOFIT, no física original de GD). Se conserva tamaño mini mediante SetCubeGravity. Amarillo 20, pads, físicas normales, cooldown y bridge BLE no se modifican. Texturas recoloreadas del ring_01 ya instalado, preservando blancos y alfa; catálogo, lienzo, runtime y FLM usan el mismo color. Sin ZIP, sin nuevo arte propietario, sin tocar exclusiones, mapas o borradores; solo git pull de v6.5-desarrollo. Main V6.4 intacta. Validar en Unity con teclado y ambos trackers, respetando cooldown, tanto gravedad normal como invertida. CI de host verifica contratos estructurales, no gameplay ni hardware. No se agregaron orbes automáticamente a los niveles.

---

## V6.5 — paso de desplazamiento personalizable (26/11/2026)

El usuario solicita precisión arbitraria al mover objetos con mouse. Se reemplaza el selector rígido 15/30/60 por presets 1/5/10/15/30/60 GD y campo numérico editable (confirmar Enter). Admite valores positivos entre 0,1 y 1000 GD, incluso decimales; rechaza cero, negativos, NaN e infinito sin alterar el paso anterior. Se recuerda localmente con EditorPrefs, valor inicial 30 GD. Snap activo aplica el paso al arrastre (relativo a posición original), colocación, pegado flotante y marcador de prueba; flechas usan paso elegido y Shift+flecha conserva 1 GD. Snap desactivado permite arrastre libre. La grilla visual sigue adaptándose al zoom y puede ocultarse sin desactivar Snap. Se mantienen offsets relativos de selecciones múltiples. No modifica mapas, borradores, arte, APK, físicas, BLE ni main. Actualizar por git pull --ff-only origin v6.5-desarrollo con Unity cerrado; comprobación real en editor pendiente. Misma versión y rama.

---

## V6.5 — controles compactos de prueba y orbe BLE (26/11/2026)

El usuario confirmó que Jugar desde aquí inicia en el punto elegido. Se reduce exclusivamente su OnGUI: dos botones de 24 px de alto en esquina inferior derecha (Volver al editor / Reiniciar desde aquí), sin panel ni textos explicativos. Vista real conserva controles de navegación. Código UNITY_EDITOR, no APK. Revisión del orbe amarillo: BiofitV5Interaction.OnTriggerStay2D acepta TryConsumeOrbPulse para Cube normal; BiofitGeomeTryLegacyBridge genera un pulso de un uso por par BLE aceptado con vencimiento 1.5 pasos físicos, respetando cooldown/detector y sin cola; Mini/InvertedCube reciben TryPulse y prueban orbe en cercanía. Impulso 20 u/s; no automático, debe coincidir con zona de activación. No se modificó la lógica BLE ni las físicas. Tutorial de prueba: usar orbe existente, probar primero teclado, luego ambos tobillos conectados/alineados y salto bilateral al pasar por el orbe; ajustar geometría y separación temporal para que el cooldown permita el segundo salto. Con 400 ms y velocidad real normal 9.75 u/s, separación entre eventos aceptados equivalente a 3.9 bloques de avance (estimación, no margen garantizado). No se añadió un nivel tutorial ni se comprobó hardware. Sin cambios en main ni mapas; sincronizar rama v6.5-desarrollo con Unity cerrado. Validación visual y BLE real pendientes.

---

## V6.5 — portapapeles y contorno del Red Pad (26/11/2026)

Ctrl+X / Cortar copia la selección y la elimina del borrador (Undo restaura); Ctrl+C conserva original. Ctrl+V / Pegar activa previsualización flotante, sigue el mouse, conserva desplazamientos relativos y snap de grupo; clic izquierdo y soltar dentro del lienzo confirma una sola inserción, Esc cancela solo la previsualización y conserva el portapapeles. El corte dentro del mismo nivel reutiliza índices si siguen libres para conservar metadatos originales del baseline; tras pegar, el portapapeles permite copias nuevas. Duplicar +1 / Ctrl+D mantiene desplazamiento fijo. Pegar no modifica Active ni publica; guarda borrador después de confirmar. Red Pad: textura recoloreada con contorno blanco fino, compartida entre catálogo, lienzo y runtime, sin cambiar tamaño de sprite, collider ni impulso 9.5 u/s. Sin recursos nuevos ni modificaciones a mapas, física o BLE. Se mantienen main V6.4 y rama v6.5-desarrollo; sincronizar por fast-forward con Unity cerrado. Prueba real de interacción y aspecto pendiente.

---

## V6.5 — mejora del catálogo (26/11/2026)

El usuario confirmó que Unity abre tras V6.5.1 y el editor muestra 1978 entradas de catálogo; las demás funciones le parecen correctas a priori, sin prueba exhaustiva. Reportó texto cortado y fondo de botón demasiado bajo. Se sustituyen miniButton/Toggle por filas de 54 px con fondo explícito de 50 px, miniatura y dos líneas independientes con alto reservado y tooltip. Filtros visibles: Todos, Bloques, Plataformas, Pinchos/peligros, Decoración, Portales, Impulsos/orbes, Monedas y Eventos/colores. Clasificación por kind existente; sólidos bajos (<=18 GD) o plank van a plataformas, demás a bloques. Arte importado decorativo sigue siendo decoración: no se le asignan colisiones automáticamente. Búsqueda y paginación dentro de categoría, objetos con ID funcional primero. Cambiar filtro cancela colocación para evitar insertar un objeto oculto. Solo cambia UI del editor y pruebas; no modifica catálogo en disco, mapas, borradores, gameplay, BLE ni main. Mantener rama v6.5-desarrollo y misma versión; sincronizar con git pull --ff-only desde proyecto local, con Unity cerrado. Verificación visual pendiente.

---

## V6.5.1 — corrección de compilación (26/11/2026)

El usuario instaló V6.5 correctamente (23 mapas/borradores preservados; 1931 sprites, 119 Ball, 69 Spider, cero variantes omitidas). Unity entró en Safe Mode: CS0400 en BiofitV65EditorSession.cs por referencia a global::Camera y seis CS0103 por BiofitV65Skins no resuelta. La clase existía en GitHub; la causa exacta de su ausencia en la compilación local no está confirmada. Se integra la clase estática sin cambios funcionales en BiofitThreeModes.cs (unidad de compilación ya reconocida), se elimina su archivo separado y se actualiza la cobertura CI. La vista previa pausa el FixedUpdate de la cámara original mediante Time.timeScale=0 sin referenciar su tipo. No se modifican mapas, arte, físicas, BLE ni firmware. Las dos advertencias TMP CS0618 no bloquean. Cerrar Unity, desde la carpeta del proyecto comprobar rama v6.5-desarrollo, git pull --ff-only origin v6.5-desarrollo y reabrir. No repetir importación de arte. Compilación Unity y prueba funcional pendientes hasta confirmación del usuario; CI sintáctico no equivale a compilación semántica.

---

# BIOFIT DASH — V6.5 desarrollo (rama v6.5-desarrollo)

26/11/2026: rama creada por autorización expresa desde main V6.4 estable. [Guía V6.5](LEVEL_EDITOR_V65.md): vista real del motor, prueba de borrador desde X/Y, catálogo local ampliado y alineado, Red Pad 9.5, Mini Cube experimental (escala .60, velocidad 7.8, salto 10.5), skins Ball/Spider y carrera reconstruida a partir de recursos locales. Código publicado; CI de host 5/5 en a6f08fe, instalación/pruebas Unity y APK pendientes. Los mapas y borradores se conservan; main no se modifica. Consultar la guía antes de continuar. No reinstalar ni subir arte original. Los textos siguientes son historial V6.4. Esperar instrucciones del usuario.

---

# BIOFIT DASH — V6.4 aprobada como versión estable de trabajo

**26/11/2026:** el usuario probó V6.4, aprobó su funcionamiento y autorizó incorporar todos los avances a main y retirar niveles-mejorados después de corregir CI. Main será la única rama de trabajo tras completar la integración. Leer [CONSOLIDACION_V64.md](CONSOLIDACION_V64.md), [guía del editor](LEVEL_EDITOR_V64.md), [índice de deltas](../tools/level_editor/changes/INDEX.md) y [validación](../tools/level_editor/VALIDACION_V64.json). Las secciones siguientes son historial (V6.3 y V6.4 experimental), no instrucciones vigentes para la rama. Verificar HEAD remoto para confirmar integración y retirada. Estado objetivo: Stereo Madness 2991, Back on Track 1920, Polargeist 2111, Can't Let Go 1871, Jumper 3351; total 12244 registros reconstruibles a partir de bases locales y deltas. No recrear ramas retiradas ni reinstalar desde cero. Mantener ICC/DIPL/RFD/BRO/FLM/RCA. Próximas modificaciones: esperar indicaciones del usuario. La aprobación es de trabajo, no certificación exhaustiva Unity/Android/BLE; no afirmar que Active local coincide sin comprobar sus hashes.

---

## Avance 26/11/2026 — segundo delta de Stereo Madness y primer delta de Back on Track

Verificados remotamente en `082ea260382f144a38d3f8c17285e5b8f0671615`. Stereo Madness: aplicar primero `BIOFIT_level_1_20261126_001459.json` y después `BIOFIT_level_1_20261126_004628.json` (base 8c7adbe0f89959dcf86b89e70c10ed62f084ebbb2407420a56a4ffb159798f0f, objetivo bd2d104cfc88b79751e9cde421f097d6f8413da80847a7ee38c7583379cbfc43; 2991 registros, 16 altas, 23 bajas). El usuario informó que solucionó el fallo de teletransporte del Spider en 86–88% aumentando ligeramente el espacio vertical libre. El motor exige distancia entre centros de al menos 1 unidad Unity (30 GD), además de apoyo/destino y espacio libre de colliders; no confundir con separación mínima entre caras, que depende del tamaño del personaje. Back on Track: `BIOFIT_level_2_20261126_114359.json` (base V6.3, objetivo 39e8beeb17c3a549a6eb452587da86b0655b9e81b0e650ffddc0e9c4cd151651; 1920 registros, 135 ediciones, 268 altas, 82 bajas). Integridad de índices y altas/bajas verificada; no se recalcularon aquí los hashes de los mapas objetivo ni se probó la APK. Usuario declara finalizada la edición de Back on Track; no equivale a certificación integral. Main V6.3 sin cambios.

Físicas de referencia verificadas en GeomeTry Character/Cube y BiofitV5Interaction: velocidad horizontal 6.5 u/s de simulación; salto normal 13.5 u/s vertical inicial; pad amarillo 20, rosa 12.5, gravedad celeste invierte gravedad (no asigna un impulso vertical fijo en el adaptador). Time.timeScale 1.5: velocidades respecto al tiempo real 9.75 horizontal, 20.25/30/18.75 vertical inicial. No modificar estas físicas ni ICC.

---

# Estado experimental — V6.4 / BIOFIT Level Editor 1.0

25/11/2026: el usuario solicitó editor de niveles exclusivo de Unity, colocación y modificación de objetos, colisiones por vehículo, edición de monedas, y corrección visual de orientación inicial del Cube. Se desarrolló en niveles-mejorados. main permanece V6.3 estable 597631a69eed15a064c96baa14759a06704d22ce. Leer [guía y arquitectura V6.4](LEVEL_EDITOR_V64.md), [validación](../tools/level_editor/VALIDACION_V64.json), [deltas](../tools/level_editor/changes/INDEX.md). Actualización 26/11/2026: el usuario abrió el Level Editor V6.4 en Unity, editó Stereo Madness y exportó/publicó correctamente el primer delta (`9f1dba739338759ef27f6dfc5b2ab5e169e3586e`). El objetivo contiene 2998 registros, 69 ediciones, 86 altas y 103 bajas; consultar el [índice de deltas](../tools/level_editor/changes/INDEX.md). La apertura de la interfaz, edición y publicación están demostradas por capturas del usuario y el commit remoto. No se ha comprobado independientemente la compilación completa, la aplicación del delta a Active.json local, la jugabilidad, la orientación inicial del Cube, las demás funciones del editor, la APK ni los sensores físicos. main sigue V6.3 estable; no promover sin autorización. Los recursos originales siguen locales. Conserva ICC, DIPL, RFD, BRO, FLM y RCA. No dar por validada ni promover a main. La documentación siguiente describe la base estable V6.3.

---

# BIOFIT DASH — V6.3 Campaña Clásica / niveles mejorados
Fecha de aprobación del usuario: 24/11/2026. El usuario probó la V6.3, la consideró bastante buena y pidió dejarla estable para continuar. Esta es una aceptación de la versión de trabajo, no una certificación de todos los niveles, APK Android, latencia ni los seis cooldowns. La publicación se verifica por el SHA remoto de main y el manifiesto local de esta consolidación.

## 1. Punto de partida para la próxima conversación
Leer este documento, [CONTEXTO_VIVO.md](CONTEXTO_VIVO.md), [ASSET_SOURCES.md](ASSET_SOURCES.md), [ACEPTACION_V63.md](ACEPTACION_V63.md), [referencias visuales](referencias/V63/README.md) y [VALIDACION_V63.json](../tools/campaign_v63/VALIDACION_V63.json). Inspeccionar el código real antes de cambiarlo. Proyecto local único: `C:\Users\Capo\Documents\BIOFIT-DASH-STEREO-ORIGINAL`, Unity 6000.3.28f1. Repositorio: https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-UNITY ; main es la referencia estable después de publicar, niveles-mejorados se conserva como rama de trabajo. Base V5: ab1d29b848fd32d393b5aad26a1072c2e5e6183f. Base original GeomeTry: https://github.com/Christ0u/GeomeTry ; submódulo ThirdParty/GeomeTryOriginal, d922caddb4d21ecb791a266143e279bdb969d42c. Firmware: https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware. Siguiente versión propuesta: V6.4 o V7 según alcance; no fijar nuevas funciones sin solicitud.

## 2. Principios obligatorios
- ICC: conservar íntegramente firmware ESP32-S3/QMI8658, adquisición, procesamiento, BLE BILATERAL LEGACY, eventos UP_IMPULSE, ventana bilateral 180 ms, umbral 0,12 g y refractario individual 320 ms de referencia; comprobar código real. Cooldown desde ajustes: 400, 500, 600, 700, 800 y 900 ms. No modificar sin autorización. Una pareja válida produce una acción; el Cube necesita contacto con superficie. Teclado, táctil y joystick VR BOX son secundarios. Adaptar geometría al cuerpo, no al revés. Preservar físicas y mecánicas ya validadas.
- DIPL: parches incrementales sobre la única carpeta Unity. Verificar firmas y hashes, escribir sólo archivos necesarios, probar y consolidar después de aprobación. No duplicar proyectos ni acumular instaladores. Se pueden borrar los ZIP descargados tras instalar y validar. No crear respaldos adicionales innecesarios; las restauraciones existentes del instalador son locales y opcionales. No hacer git add . ni reset/checkout destructivos.
- RFD: consultar repositorios, documentos y catálogos de recursos. GD Assets https://github.com/kenzieshane/Assets ; GD Textures https://github.com/Weebifying/gd-textures ; Kenney https://kenney.nl/assets y https://github.com/shorepine/kenney ; catálogo de objetos https://github.com/TalhaMudo/GDBuilderAI/blob/main/mcp/src/data/objects.json ; referencias complementarias https://github.com/AngusA13/geometry-dash-full y https://github.com/Aadem-Isai/Final-Geometry-Dash-main (verificar licencias y compatibilidad).
- BRO: biblioteca prioritaria `Geometry.Dash.v2.207 - copia.rar` en fuentes del proyecto ChatGPT, sin ejecutable, contiene niveles, imágenes, atlas PNG/PLIST, fuentes, música y datos. Inspeccionar el RAR si está accesible, no volver a pedir lo que ya contiene. Copia instalada local: `C:\Users\Capo\Desktop\Geometry.Dash.v2.207\Resources` y niveles en `levels`. La ausencia de ejecutable no concede derechos de redistribución. Repositorio público por ahora; no modificar reglas de exclusión, eliminar recursos locales ni publicar paquetes originales completos. La consolidación incluye el arte nuevo del menú, gráficos nuevos de controles, referencias/capturas de diseño y código; los recursos originales siguen locales como en V5. No asumir que un archivo de ChatGPT está montado en cada conversación.
- FLM: Full Level Map / Full Level Layout. Render programático desde coordenadas, sprites, rotaciones y capas del mapa activo; no ilustración generativa. Para nuevas revisiones, pedir PNG de resolución original, utilizar pares antes/objetivo, localizar coordenadas GD y porcentaje HUD, mostrar el render resultante y declarar decisiones de aproximación. Los PNG editados por el usuario son referencias de diseño, no datos exactos de collider.

## 3. Campaña
| Slot | Nivel | Archivo original | Registros originales | Activos | Vehículos |
|---|---|---|---:|---:|---|
|1|Stereo Madness|levels/1.txt|2291|3015|Cube/Ball/Cube/Spider|
|2|Back on Track|levels/2.txt|1545|1734|Cube/Ball/Cube|
|3|Polargeist|levels/3.txt|1531|2111|Cube/Spider/Cube|
|4|Can't Let Go|levels/6.txt|1704|1871|Cube/Ball/Cube|
|5|Jumper|levels/7.txt|2813|3351|Cube/Ball/Cube/Spider/Cube|
Total 9884 registros originales, 12082 activos, 15 monedas. Ship permanece en el motor para futuros niveles; la campaña utiliza Cube, Ball y Spider. Los mapas 2–5 siguen V5; la interfaz nueva de finalización se aplica a los cinco niveles importados. Se mantienen música, portales, monedas, pads, orbes, gravedad invertida y modo práctica. Nombre histórico de verificador "60 s" no indica duración de la campaña actual.

## 4. Historial y decisiones de la V6
V1–V5: ver [contexto V5](history/CONTEXTO_ACTUAL_V5.md), instaladores en tools/campaign_v5/patches. V5 aprobada provisionalmente, main histórico ab1d29b.
- V6 (2851 registros): cambio desde FLM editado, plataformas del 15%, modificación intermedia, más dificultad de Ball/Spider. La primera imagen de 2048x44 no permitía inferir geometría exacta. Rama niveles-mejorados. Se conservó motor y BLE.
- V6.1: identidad visual propia neón azul/verde. Cinco PNG `Assets/BIOFIT/Resources/BiofitUiV6`: Fondo_Menu, Logo_Biofit_Dash, Boton_Skin, Boton_Play, Boton_Configuracion. Código en BiofitGeometryUX.cs genera interfaz en ejecución, adapta a área segura y mantiene proporciones. Botones navegan explícitamente a Customisation, Level Selection y Settings; feedback de escala. La escena original GeomeTry se ve en Edit Mode y cambia al diseño nuevo en Play Mode, comportamiento intencional. El instalador inicial de editor falló por namespace Biofit.Game que chocaba con Game; se corrigió a BiofitMenuV6 y después se adoptó la generación runtime. No ejecutar BIOFIT > Menu V6 > Aplicar visual del menú principal; es obsoleto. La corrección runtime sí fue probada por el usuario.
- V6.2 (2941 registros): pares de imágenes 15%, 25%, 49%. En 15% eliminar pieza aislada y bajar/ampliar banco a cuatro; 25% ampliar banco a tres y mover siguiente; 49% ensanchar columna baja y añadir bloques. Ball y Spider reconstruidos con bloques cuadrados, no plataformas delgadas. Spider techo y suelo final elevados, moneda 3 a nueva altura. Ver docs/NIVELES_MEJORADOS_V6.md y docs/NIVELES_MEJORADOS_V62.md.
- V6.3 (3015 registros): elimina rectángulo gris al pulsar botones de imagen (desactiva overlay de opacidad, conserva animación); checkpoints iguales de 112x88, anclas .46/.54, diamante con proporción y símbolo de quitar; contornos de bordes expuestos en 47/49/52%, sólo render, no collider; corrige columnas al 52% con dos bloques de ancho, puente de descanso, segunda mitad un bloque más baja y salida adaptada para evitar más de tres saltos continuos; Ball 88 pinchos grandes, sin pequeños, plataformas interiores 8+8; Spider 77 grandes y 3 pequeños, plataformas 8+14+4, cuatro pinchos hacia abajo en plataforma corta y elevación final; meta nueva NIVEL COMPLETO / PRACTICA COMPLETADA, animación de 450 ms en tiempo no escalado, botones REINICIAR y MENU PRINCIPAL, sin retorno automático a los cinco segundos. Usuario aprobó V6.3 como estable de trabajo. Se conservaron menú V6.1 y mapas 2–5.

## 5. Física, geometría y pruebas
Ver [Físicas de Biofit Dash](referencias/V63/fisicas_biofit_dash.pdf). DefaultSpeed 6.5, timeScale 1.5, velocidad efectiva 9.75 u/s; salto asigna vy=13.5 (no AddForce), gravedad base -9.81, gravityScale 4. Altura teórica 2.32 u, vuelo 459 ms a igual altura, alcance 4.47 u. Collider Cube 1 x 0.9576303, trigger spike .25 x .4. 30 GD = 1 bloque. Las distancias de 12–15 u sugeridas en informe corresponden a obstáculos individuales sobre suelo plano, NO saltos sobre vacío: sobre vacío la distancia de vuelo limita la separación. A 900 ms recorre 8.775 u entre acciones, por lo que no todo recorrido puede superarse con ese ajuste. A 400 ms recorre 3.9 u. El detector no encola saltos para aterrizaje. Simulación AABB V6.3 halló rutas locales de escalera, Ball y Spider a CD400; escalera a 500, Ball a 500/600, Spider no a 500; no garantiza jugabilidad física. Mantener los seis cooldowns y comenzar las pruebas difíciles a 400. La limitación humana de tres saltos concatenados debe respetarse diseñando descansos y no ampliando fuerza/velocidad. Revisión visual y pruebas en Unity, APK Android y sensores pendientes según la nueva tarea; no declarar certificación integral.

## 6. Archivos activos y rutas
Código en Assets/BIOFIT/GeomeTry: BiofitGeometryUX.cs (HUD, menú, ajustes, navegación, pausa, meta), BiofitStereoLocalRuntime.cs (lee Level.json y Active.json, genera sprites/colisiones, contornos y meta), BiofitSettingsButtonFeedback.cs (animación sin overlay), BiofitStereoPracticeButton.cs, BiofitStereoPractice.cs, BiofitStereoSolidContact.cs, BiofitV63Outline.cs (sólo contornos), BiofitV63Finish.cs (sustituye EndZone de meta), BiofitV5Interaction.cs, BiofitV2Hud.cs, BiofitV2BitmapText.cs, BiofitThreeModes.cs, BiofitGeomeTryLegacyBridge.cs. Detector y firmware no modificados. Los antiguos BiofitMenuPressFeedback.cs y Editor/BiofitMenuV6Installer.cs son históricos y no se usan para construir el menú actual. La copia GeomeTry de Character.cs conserva protección de puntero de práctica V3. No cambiar submódulo.
Arte nuevo: Assets/BIOFIT/Resources/BiofitUiV6 y BiofitV63/checkpoint_frame.png, checkpoint_remove.png; metadatos Unity .meta versionados cuando existen. Referencias de diseño: docs/referencias/V63. Instaladores históricos V6, V6.1, V6.2, V6.3 en tools/campaign_v63/patches. No reaplicar sobre V6.3. Mapas locales: `Assets/BIOFIT/Resources/BiofitStereoLocal/CampaignV5/{1..5}/{Original,Active,Level}.json`; carpeta Sprites; BiofitStereoV2 (arte/fuentes); Songs/Musics/BiofitLocalV5; BiofitUi y BiofitThreeModes/Artwork locales. El nombre CampaignV5 se conserva para compatibilidad; no significa que Stereo Madness siga siendo V5. SHA256 de Active.json compacto V6.3: e64c3a5a6ef2e7e3234468189bfe38c944b36984b5c6c3818d029f411fff839b. La huella de los datos del equipo se registra en MANIFIESTO_LOCAL_V63.json tras consolidar.

## 7. Reconstrucción y validación
No clonar para actualizar la PC actual. Si se necesita un entorno nuevo, clonar con submódulos, seguir tools/prepare_geometry_original.ps1 y la reconstrucción V5 documentada en contexto histórico; rehidratar los recursos locales desde una instalación legítima, con los importadores históricos, preferentemente en una carpeta temporal de la base histórica si requieren firmas de código V5. No ejecutar instaladores viejos de C# directamente sobre main V6.3. Copiar los recursos locales resultantes (y Character.cs con ajuste de práctica) al clon V6.3; usar `tools/campaign_v63/actualizar_datos_v63.py --proyecto <ruta> --verificar` y luego sin --verificar para transformar únicamente Active.json desde V5, V6 o V6.2 a V6.3. Los scripts C# y arte nuevo ya están versionados después de publicar. Los recursos originales no se incluyen en este commit; una clonación sola no reconstruye el juego. Los ZIP V1/V2 de recursos originales pueden regenerarse localmente a partir del RAR siguiendo las instrucciones históricas, sin publicarlos.
Unity: BIOFIT > GeomeTry ORIGINAL > 2. Abrir Main Menu original > Play. Console: BIOFIT V6.3: Stereo Madness, 3015 registros activos. Verificar menús, niveles, ajustes cooldown, prácticas, meta y pruebas BLE. El código del verificador de mapas puede conservar requisitos antiguos de V5: consultar antes de usarlo como criterio definitivo. No afirmar pruebas sin salida real.
