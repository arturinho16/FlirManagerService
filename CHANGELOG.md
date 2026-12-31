## 0.6.13 · L2.4 · Compatibilidad RDP

Consentimiento por sesión para destinos con NLA opcional, validación de identidad y solicitud de credenciales por Windows. El modo normal conserva los perfiles. Sin cambios de configuración en destinos.

## 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento

El resumen separa nombre y dirección. Los filtros de servicio y ejecución conservan la lista de equipos y su selección.

## 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones

Las pestañas distinguen la sesión seleccionada. El diagnóstico explica la desconexión. Las confirmaciones muestran el destino y ofrecen cancelación.

## 0.6.10 · UI-V1.7 · Panel y servicios totales

El panel distingue incidencias y lecturas anteriores. El resumen indica el origen de cada lectura. Resultados comunica el estado de la acción.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

## 0.6.6 · UI-V1.3 · Barra superior de herramientas

La barra agrupa los comandos de Estructura, Conexión, Servicios, Seguridad y Vista. Los grupos se redistribuyen completos según el ancho y se muestran según modalidad, vista y selección. Se mantienen los menús y el árbol de conexiones.

## 0.6.5 · UI-V1.2 · Vista Servicios

La barra superior conserva los comandos existentes. El encabezado identifica el equipo y reúne los contadores. El filtro de grupo, la búsqueda, Solo en ejecución, el selector de acción y Aplicar a servicio comparten una barra antes de la tabla. Propiedades comienza debajo de los filtros. Los resultados largos admiten desplazamiento.

## UI-V1.0 y UI-V1.1 · FLIR Service Manager 0.6.4

- 0.6.2 · UI-V1.0. Recursos WPF compartidos, tipografía local con alternativas, colores semánticos y geometrías Lucide. Referencias HTML y PNG en docs/ui-v1.
- 0.6.3 · UI-V1.1. Selector con tres modalidades, formulario contextual, filtros por grupo y municipio, tabla de inventario y acciones inferiores.
- 0.6.4 · Navegación solicitada. Panel plegable, árbol de equipos y accesos, barra superior con iconos para sesiones RDP conectadas. Conserva el inventario, las lecturas, las acciones de servicio y las confirmaciones. WinRM se consulta a petición. SSH y SFTP siguen fuera del cliente actual.

## v0.6.0 · Consola UI-6

- Base 0.6.0 previa a UI-0. Entorno de módulos de PowerShell limitado al proceso hijo, gestión de credenciales por alias y confirmación de la asociación al equipo.
- UI-0 a UI-6. Menús, explorador, pestañas, herramientas, propiedades, tabla, diagnóstico, resultados y estado. Temas y geometrías Lucide locales. Las pruebas visuales utilizaron inventarios temporales.
- Publicación de evaluación separada en artifacts/windows-v0.6.0-ui6. La última evidencia de operación remota corresponde a la versión anterior.

## v0.5.9

- **Desconectar** cierra la pestaña RDP y vuelve al panel de servidores. Las demás sesiones permanecen disponibles.
- El botón **RDP activo** y la pestaña de sesión se muestran en verde mientras la conexión está activa, incluso al minimizar. Los fallos de conexión conservan su diagnóstico.

## v0.5.8

- Muestra la etapa y los códigos de desconexión RDP junto con el diagnóstico del cliente de Windows. Tras un aviso de autenticación, indica cómo revisar el certificado del listener.
- Documenta la preparación y validación independiente del certificado RDP en TCP/3389.

## v0.5.7

- Agrega un botón **RDP** a cada pestaña de servidor remoto. Las conexiones minimizadas siguen disponibles en **Sesiones RDP**.
- Ajusta el escritorio al tamaño y DPI del monitor local mediante el cliente nativo de Windows. Usa el perfil de credenciales asignado y pide autorización explícita para reutilizar la contraseña.

## v0.5.6

- Alinea **Servidor físico**, **Servidores remotos** y **Servidores agregados** y deja la administración de credenciales en el panel principal.
- **Guardar y continuar** valida y guarda la captura y abre la vista de servicios. **Servidores agregados** abre directamente el inventario remoto guardado.
- Añade perfiles de conexión persistentes con dos o más servidores, selección rápida y alcance propio en las pestañas y el consolidado remoto.

## Documentación posterior a v0.5.5

- Consolida las funciones de navegación, inventario CSV, credenciales, consultas y acciones de servicio en las reglas. Registra como propuesta una pestaña RDP con ajuste al monitor y validación independiente.

## v0.5.5

- El asistente abre maximizado y permite abrir el inventario remoto guardado con **Servidores agregados**.
- Añade plantilla, importación por lote y exportación CSV de servidores remotos.

## v0.5.4

- Ajusta las ventanas al monitor y al DPI, permite desplazamiento si el área visible es pequeña e incorpora un icono ICO al ejecutable y a las ventanas principales.
- Registra la instalación de actualizaciones como requisito de Fase 4 sujeto a la verificación del control de reinicios.

## v0.5.3

- Servidor físico consulta el equipo local. Servidores remotos reúne los destinos por IPv4 y conserva el equipo del modo físico remoto anterior.
- Simplifica el menú, abre el panel maximizado y muestra el estado del servicio seleccionado.

## v0.5.2

- Renueva mediante Windows la información de revocación cuando la caché local es el único impedimento para validar TLS.

## v0.5.1

- Traslada la estructura de Stitch a WPF con dashboard operativo, navegación, tarjetas de modalidad y una misma paleta oscura en los controles y diálogos de credenciales.
- El dashboard muestra actividad de la sesión y errores observados en las consultas de equipos.

## v0.5.0

- Adapta el asistente y el panel al diseño oscuro de Stitch con pestañas por destino y una vista de servicios totales.
- Agrega grupo, municipio y perfiles reutilizables protegidos con el Administrador de credenciales de Windows.
- Cambia la etiqueta de la acción a **Aplicar a servicio**. La operación sigue dirigida a `wuauserv`.

## EmiCerRemote — requisitos aprobados para diseño

- Documenta el portal interno en Ubuntu, los asistentes guiados para VM y laptops, la expedición de 365 días y la renovación anticipada. El portal y el despliegue están por implementar.

## v0.4.3

- Reúne **Detener y deshabilitar** y las demás acciones de Windows Update en el desplegable del listado.
- Ajusta el tamaño inicial de las ventanas al área de trabajo, conserva la barra de título nativa y compacta los contadores y la tabla de servicios.

## v0.4.2

- Agrega el botón **Detener y deshabilitar** para `wuauserv`, un indicador de Windows Update y la acción **Actualizar servicios**.
- El semáforo muestra ejecución en verde, detención o transición en amarillo y error en rojo.

## v0.4.1

- Reutiliza la contraseña en memoria para consultas y acciones de Windows Update en el mismo destino y usuario.
- Conserva la lista de la última lectura cuando falla una consulta u operación y muestra su hora.

## v0.4.0 — Fase 2 inicial

- Fase 2 inicial con habilitación, deshabilitación, inicio y detención de `wuauserv` por equipo, con confirmación, verificación posterior y bitácora local.
- Se documenta la medición futura de recuperación de Archiver y cámaras tras iniciar SafRun. La prueba remota de lectura pasó en un destino.

## v0.3.0

- WinRM remoto exclusivamente por HTTPS/5986, con verificación previa de cadena, vigencia y SAN. Los inventarios existentes se pueden seguir usando.
- Diagnóstico TLS separado de WinRM, con detalles del certificado, tiempos de espera ajustables y errores de consulta sin salida cruda de PowerShell.
- El panel muestra nombre interno y visible, prioriza los servicios principales FLIR y Windows Update y distingue un servicio detenido de un error informado por Windows.
- Guía de CA privada y pruebas locales de SAN, vigencia, confianza e inventarios.

## Cambios previos

- Se documentan la ejecución local por equipo y la consulta remota desde una laptop a las diez VM Windows Server 2019 del despliegue VMware de referencia, Archiver 01 a Archiver 10.
- El filtro FLIR reconoce el prefijo `DVTel` en el nombre visible, además del nombre interno del servicio.

- Se corrige la referencia a `System.IO.Path` que bloqueaba la compilación.
- WinRM HTTP exige Kerberos con la identidad integrada. Los destinos por IPv4 usan HTTPS.
- Se cargan los inventarios por separado, se normalizan las direcciones y se añaden pruebas automatizadas de validación y persistencia.
- Las respuestas de una consulta anterior ya no actualizan el panel de otro destino. Cancelar el asistente de cambio conserva la consulta en curso.

## v0.2.1 — Paquete preparado para Codex (18-11-2026)

- Se agrega `AGENTS.md` con reglas operativas que Codex descubre al abrir el repositorio.
- Se agrega `docs/INICIO_CON_CODEX_WINDOWS11.md` con ruta, apertura en Codex y primera prueba local.
- Sin cambios en la lógica C#/WPF; no se declara compilación o ejecución en Windows.

# Registro de cambios

## v0.2 — 2026-11-17

- Se añadió el documento rector `REGLAS_DEL_PROYECTO.md`.
- Selección de modalidad **en cada inicio**: servidor físico único o múltiples VM Windows por IPv4.
- Asistente de configuración con precarga de dos inventarios independientes.
- Registro de múltiples VM con validación de IPv4 y bloqueo de duplicados.
- Cambio de modalidad desde el panel, sin perder inventarios.
- Se mantiene solo lectura para servicios FLIR y Windows Update; no hay control de servicios habilitado.
- Organización en `src`, `docs`, `tests` y `scripts`.

## v0.1 — prototipo anterior

- Panel WPF con lectura local/remota de servicios, filtros FLIR y Windows Update.



## Ampliación de UI-6 · servicio individual

Comprobar que **Aplicar a servicio** queda inactivo sin fila. Abrir con clic derecho una fila distinta y verificar que las seis opciones coincidan con el selector. Revisar equipo, nombre y acción en la confirmación y cancelar. Verificar filtros, cambio de equipo y consulta consolidada de solo lectura. Reservar las escrituras para un laboratorio autorizado.


## v0.6.1 · Apertura de la consola

Mantener el selector visible durante la construcción inicial. Ajustar la ventana al monitor antes de maximizar una sola vez. Junto a **Aplicar a servicio** se omite la etiqueta redundante. Conservar el destino en la fila, confirmación, resultados y bitácora. Cada mejora publicada incrementa la versión del proyecto y usa su propia carpeta windows-v0.6.1, windows-v0.6.2 y así sucesivamente. Conservar las entregas anteriores.
