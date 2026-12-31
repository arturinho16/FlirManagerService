# Reglas del proyecto — FLIR Service Manager

> **Versión del documento:** 1.19  
> **Producto:** FLIR Service Manager, aplicación Windows híbrida (local + remota)  
> **Estado del desarrollo:** v0.6.0 con consola UI-6 en validación local. La evidencia remota previa corresponde a v0.5.9 · Fase 2 inicial. Consulta local y remota, inventarios CSV, perfiles de conexión, credenciales protegidas, control explícito de `wuauserv` y cliente RDP integrado. El operador confirmó una conexión RDP a Windows Server. La prueba con dos servidores se mantiene en AC-26. EmiCerRemote sigue en propuesta.  
> **Prioridad de estas reglas:** este documento rige el alcance, diseño, comportamiento, seguridad y aceptación. Toda modificación debe actualizarlo.

## 1. Propósito

Desarrollar un ejecutable Windows para consultar y, en fases controladas, administrar servicios de **FLIR Latitude 9.2**, Windows Update y otros servicios Windows de servidores físicos y máquinas virtuales (VM). El operador podrá usar **un mismo ejecutable** en el equipo local o desde una estación de administración para conectarse a hosts remotos.

**No** es una herramienta de gestión del hipervisor, una consola oficial de FLIR ni un sustituto de verificación de grabación. La elección «servidores virtualizados» significa **VM Windows con IP propia**, no acceso implícito a VMware, Hyper-V o Proxmox.

## 2. Reglas obligatorias de inicio

- **R-001 — Asistente obligatorio:** en **cada ejecución** se muestra una ventana de selección de modalidad antes de abrir el panel principal.
- **R-002 — Dos modalidades excluyentes:** «**Servidor físico**» y «**Servidores remotos**». Solo una modalidad está activa en cada sesión.
- **R-003 — Servidor físico:** el inventario de la modalidad activa contiene exactamente el equipo Windows local. El asistente solicita nombre descriptivo, grupo, municipio y un perfil opcional. La consulta local usa la sesión Windows actual. La ficha física no solicita IP ni DNS.
- **R-004 — Servidores remotos:** el operador registra al menos un servidor Windows con su IPv4 única, nombre descriptivo, grupo, municipio y perfil opcional. Puede ser físico o virtual. Las operaciones de escritura siguen siendo por equipo seleccionado.
- **R-005 — VMs independientes:** cada IP de VM es un destino de administración Windows distinto, con autenticación y estado propios. **No se supone que la IP del host físico permita administrar las VM internas**.
- **R-006 — IP únicas:** se rechazan IPv4 inválidas o duplicadas dentro de la lista de VM; no se aceptan protocolos, puertos ni rutas en el campo de IP. En Fase 1 las VM se registran con **IPv4**; IPv6 queda pendiente.
- **R-007 — Conservación del inventario:** las selecciones se guardan en archivos separados para físico y virtualizado. Elegir una modalidad **no borra** el inventario de la otra.
- **R-008 — Sin reingreso obligatorio:** el asistente siempre aparece, pero precarga el inventario guardado. Las IP solo deben agregarse la primera vez o cuando cambien.
- **R-009 — Cambio de modalidad:** el panel permite reabrir el asistente. Al confirmar, actualiza el panel sin mezclar inventarios. Al cancelar, conserva el estado previo.
- **R-010 — Sin exploración invasiva:** no se escanean redes, no se descubre automáticamente el hipervisor y no se instalan agentes sin autorización explícita.

### Escenarios de operación

- **Escenario 1 — Ejecución local en cada Windows.** Se coloca una copia del ejecutable en el servidor físico o en cada VM que se quiera consultar. Se ejecuta dentro de cada Windows, uno a uno, incluso si la sesión de escritorio se abre por RDP. En la interfaz actual, **Servidor físico** selecciona el Windows donde corre la aplicación, incluido el Windows de una VM. En Fase 1 se consultan los servicios FLIR y Windows Update localmente mediante CIM, sin WinRM. La prueba realizada corresponde a un servidor físico con toda la instalación FLIR directamente en su Windows. El reinicio individual de servicios se reserva para Fase 2 o posterior, sujeto a R-017 y R-024 a R-028. La gestión de actualizaciones se rige por R-029 a R-032.
- **Escenario 2 — Consulta remota desde la laptop.** Se ejecuta una sola copia de la aplicación en la laptop Windows y se selecciona **Servidores remotos**. En el despliegue de referencia, el host VMware aloja diez VM Windows Server 2019, **Archiver 01** a **Archiver 10**. Cada Archiver se registra con su propia IPv4 y se consulta de forma individual por WinRM HTTPS. Cada VM requiere una ruta de red desde la laptop, un punto de escucha HTTPS accesible, un certificado válido para su IPv4 que la laptop pueda verificar y una cuenta autorizada para la consulta. La aplicación se ejecuta únicamente en la laptop para este escenario. Los destinos de consulta son los Windows de las VM.
- **Consulta remota de un único servidor físico.** Desde la laptop, se elige **Servidores remotos** y se registra su IPv4.
- **Servicios FLIR de referencia en las VM Archiver.** `DVTel.Archiver.Discovery`, `DVTel.Archiver.Manager`, `DVTel.Archiver.RealTime`, `DVTel.SafRun`, `DVTel.Transcoder` y `DVTel.UpdateService`. La aplicación consulta y muestra los servicios reales de la VM seleccionada en el momento de la consulta. Los diez destinos y los seis servicios documentan este despliegue de referencia y no fijan cantidades para otros equipos.

## 3. Funciones Fase 1 (lectura)

- **R-011:** consultar los servicios de Windows del destino seleccionado, con `Name`, `DisplayName`, `State`, `StartMode`, cuenta de servicio y `ProcessId` (cuando esté disponible).
- **R-012:** filtrar por «FLIR», «Windows Update», «FLIR + Windows Update» y «Todos»; permitir búsqueda por nombre interno o visible. El filtro FLIR reconoce el prefijo `DVTel` en ambos campos. Priorizar los servicios SafRun y Archiver, los demás servicios FLIR, `wuauserv`, `BITS` y los otros servicios de Windows Update detectados.
- **R-013:** distinguir estados reales de Windows (`Running`, `Stopped`, `Start Pending`, `Stop Pending`, desconocido) de un diagnóstico de salud. Un servicio `Stopped` **no implica por sí solo error**. Si Windows informa un código de salida de fallo, muéstralo como diagnóstico separado.
- **R-014:** mostrar hora de última consulta y mensaje de error entendible. Nunca mostrar datos simulados como si provinieran de un servidor.
- **R-015:** consulta local por API/CIM/PowerShell de Windows; remota mediante PowerShell Remoting/WinRM. **No se modifica** la configuración de WinRM, firewall, GPO o certificados desde la app.
- **R-016:** para consultas y acciones de servicios, el único transporte remoto es **WinRM HTTPS/TCP 5986**. El despliegue previsto usa una CA privada de confianza en Windows y destinos en una red cerrada. La aplicación comprueba TCP, la negociación TLS, la cadena, la vigencia y el SAN antes de enviar credenciales a PowerShell. Para IPv4 exige la dirección exacta como SAN de tipo `iPAddress`. El registro de servidores remotos usa IPv4. El cliente WinRM conserva su propia validación de certificado. La inspección TLS es independiente de la autenticación Windows y muestra sujeto, emisor, huella y vencimiento. Se prohíben HTTP, las opciones para omitir validaciones y el uso de `TrustedHosts=*`.
- **R-017:** en Fase 1 no se implementan funciones `Start-Service`, `Stop-Service`, `Restart-Service`, instalación de parches, apagado o reinicio de Windows.

## 4. Seguridad y secretos

La inspección TLS intenta primero validar con los datos de revocación locales. Si la única incidencia son datos de revocación no disponibles o fuera de línea, permite un reintento con la consulta de revocación de Windows dentro del tiempo máximo. Si Windows sigue sin verificar la cadena, se bloquea WinRM.

- **R-018:** el inventario y los logs **nunca** almacenan contraseñas, tokens, claves privadas ni cookies. El campo de contraseña conserva el valor solo en memoria para consultar y operar en el destino seleccionado. Se limpia al cambiar de destino o usuario, al cambiar de modalidad o al cerrar el panel. La contraseña viaja a PowerShell por **STDIN**.
- **R-019:** se autoriza guardar, seleccionar, actualizar y eliminar perfiles de credenciales en el Administrador de credenciales del usuario de Windows. Los perfiles permanecen en esa estación y cuenta. El inventario solo conserva la referencia del perfil, y cada destino la utiliza de forma explícita. En WinRM, las contraseñas se envían por STDIN tras validar TLS. Para RDP aplica R-058.
- **R-020:** autenticación y permisos efectivos provienen de Windows/WinRM. La aplicación no debe elevar privilegios en silencio ni intentar eludir políticas del sistema.
- **R-021:** validar y limitar los valores introducidos; los datos de hosts se transmiten como objetos serializados, nunca como segmentos de script ensamblados por concatenación de entradas del usuario.
- **R-022:** no registrar contraseñas ni mensajes que contengan material sensible; logs con fecha, host, servicio, operación, resultado y código de error, sin secretos.
- **R-023:** consultas con timeout y cancelación. El operador puede ajustar el límite remoto entre 5 y 300 segundos por sesión. El valor inicial es 30 segundos y se aplica tanto a la inspección individual como a la consulta completa con su comprobación previa. La consulta local conserva un límite de 30 segundos. Un cambio de destino cancela el trabajo anterior.

## 5. Protección de FLIR / alta disponibilidad

- **R-024:** contemplar los servicios `DVTel.SafRun`, `DVTel.Archiver.Manager`, `DVTel.Archiver.RealTime`, `DVTel.Archiver.Discovery` y cualquier otro servicio FLIR que exista; **no presuponer una secuencia obligatoria no verificada**.
- **R-025:** SafRun puede supervisar y reactivar procesos DVTel. Cualquier acción futura de detención debe considerar el watchdog y el impacto sobre la grabación.
- **R-026:** no asumir que `Running` equivale a grabación saludable; la verificación real necesitará, cuando exista integración soportada, señales de Latitude/Directory, almacenamiento y/o failover.
- **R-027:** operaciones de escritura Fase 2+ exigen confirmación, permiso, registro, verificación posterior y posibilidad de cancelación cuando sea segura.
- **R-028:** comandos de parar un grupo FLIR o intervenir sobre Directory/SafRun deben marcarse de **alto riesgo**, exigir advertencia y ventana de mantenimiento; nunca ejecutarlos en masa por defecto.

## 6. Windows Update

- **R-029:** Fase 1 solo consulta servicios relacionados (`wuauserv`, `BITS`, `UsoSvc`, `WaaSMedicSvc`, `DoSvc`) y su disponibilidad.
- **R-030:** en fases posteriores separar «servicios Windows Update» de «buscar/descargar/instalar actualizaciones»; son operaciones distintas.
- **R-031:** la aplicación **no invocará reinicio ni apagado automático**. Una política del SO u otro agente podría reiniciar fuera de la app; se debe advertir que no puede garantizarse cero reinicios si no se configura también Windows.
- **R-032:** no cambiar directivas de Windows Update, GPO ni registro de Windows sin una decisión de alcance aprobada.

## 7. Arquitectura y mantenimiento

- **R-033:** Windows x64 como destino inicial; `.exe` autocontenido con **C#/.NET 10 + WPF**; arquitectura ARM64 requerirá compilación distinta.
- **R-034:** modo híbrido es **local/remoto**, independientemente de si el activo administrado es físico o VM. Un físico puede ser remoto; una VM puede ejecutarse en el mismo hipervisor del operador, pero se administra por su propia IP.
- **R-035:** separar modelos, validaciones, inventario y consulta remota de la interfaz. En Fase 1 se permite `code-behind` limitado; migrar a MVVM al crecer las operaciones.
- **R-036:** los inventarios se guardan por usuario en `%LOCALAPPDATA%\FLIRServiceManager`, fuera del directorio del EXE.
- **R-037:** agregar pruebas para validaciones, regla «un solo físico», duplicados de VMs y permanencia de inventarios; no se aceptan cambios que invaliden estas reglas.
- **R-038:** publicar una bitácora de versiones y mantener la documentación alineada con el código; diferenciar funcionalidades implementadas de futuras.

## 8. Modelo de datos v1

```text
LaunchMode = PhysicalServer | VirtualizedServers
ManagedHost = { id, name, address, group, municipality, credentialProfile, isLocal, useHttps }
PhysicalServer -> exactamente un ManagedHost local (address = localhost)
VirtualizedServers -> 1..N ManagedHost (remotos; cada uno con IPv4 única)
ConnectionProfile = { id, name, hostIds } (dos o más servidores remotos)
```

Archivos persistentes:

```text
%LOCALAPPDATA%\FLIRServiceManager\inventory-physical.json
%LOCALAPPDATA%\FLIRServiceManager\inventory-virtual.json
%LOCALAPPDATA%\FLIRServiceManager\connection-profiles.json
```

No contienen credenciales. El archivo de hosts del prototipo anterior (`hosts.json`) no se migra automáticamente; la migración debe ser explícita y revisada.

El campo histórico `useHttps` se conserva para leer inventarios anteriores. Desde v0.3 el transporte se fija en HTTPS, incluso si una entrada anterior tenía `useHttps: false`. La actualización no reescribe los inventarios.

## 9. Flujo de usuario obligatorio

1. Abrir el `.exe`.
2. Mostrar siempre **Servidor físico**, **Servidores remotos** y, a su derecha, **Servidores agregados**.
3. Físico → capturar o confirmar los datos del equipo local, incluido el nombre requerido → **Guardar y continuar**.
4. Servidores remotos → registrar o importar servidores, o editar la lista → **Guardar y continuar**.
5. Tras guardar, abrir la vista de servicios del inventario elegido. Usar **Servidores agregados** para abrir directamente el inventario remoto guardado.
6. Elegir **Todos los servidores** o un **Perfil de conexión** en la vista remota. Seleccionar equipo, usar su perfil de credenciales autorizado cuando corresponda y pulsar **Actualizar servicios**.
7. Si se requiere otro tipo de servidor, usar **Cambiar modalidad** y volver a 2.

## 10. Criterios de aceptación de la primera fase

- **AC-01:** abrir la aplicación muestra siempre el asistente; cerrarlo sin confirmar sale del programa.
- **AC-02:** el modo físico muestra solo el equipo actual y no pide IP ni DNS.
- **AC-03:** un destino guardado anteriormente en el modo físico remoto se conserva en un respaldo de inventario. Si tiene IPv4, está disponible en el inventario remoto al guardar el asistente. Si tenía DNS, se requiere su IPv4 para registrarlo.
- **AC-04:** modo virtual exige al menos una VM; admite 2, 3, 10 o más IPs distintas sin mezclarlas con físico.
- **AC-05:** una VM sin IPv4 válida y una IP duplicada se rechazan.
- **AC-06:** cerrar/abrir el `.exe` vuelve a pedir la modalidad y precarga los inventarios anteriores.
- **AC-07:** elegir servidores remotos no borra el servidor físico previamente registrado, ni viceversa.
- **AC-08:** en una consulta remota con permisos y WinRM HTTPS configurado, se obtiene la lista real de servicios. El panel distingue TLS de autenticación WinRM y bloquea la consulta si falla el certificado. Los fallos se informan sin modificar el host.
- **AC-09:** se visualizan los filtros FLIR/Windows Update y los indicadores de estado.
- **AC-10:** no existen controles activos para parar/reiniciar servicios ni reiniciar Windows en Fase 1.

## 11. Próximas fases sujetas a aprobación

- **Fase 2 inicial:** control individual de `wuauserv` conforme a R-039 a R-041 y perfiles locales conforme a R-019. La ampliación individual se rige por R-056. Los roles propios siguen pendientes.
- **Fase 3:** diagnóstico FLIR avanzado, eventos 1053, tiempos de inicio y dependencias verificadas. La medición de recuperación de Archiver se rige por R-042 y R-043.
- **Fase 4:** búsqueda e instalación de actualizaciones bajo autorización de mantenimiento, con resultado por parche y aviso de reinicio pendiente. El reinicio requiere aprobación explícita. Antes de permitir la instalación, verificar en laboratorio la política efectiva de Windows, los plazos y cualquier agente de administración que pueda reiniciar el destino. Si no se puede confirmar el control del reinicio, conservar la operación de servicio establecida en R-041.
- **Fase 5:** monitoreo periódico, exportación, alertas y operaciones masivas con control de concurrencia.

### Fase 2 inicial — Windows Update

- **R-039:** autorizar operaciones interactivas sobre un único servicio elegido en la tabla en el equipo seleccionado, local o remoto. **Habilitar** cambia `Disabled` a `Manual` y conserva un modo ya habilitado. **Habilitar e iniciar** aplica esa regla e inicia el servicio si está detenido. **Iniciar** requiere habilitación. **Detener** conserva el modo de inicio y se ejecuta sin forzar la detención de dependencias. **Deshabilitar** requiere que el servicio ya esté detenido. Usar el nombre interno exacto, sin patrones. La selección debe pertenecer al equipo y lectura vigentes.
- **R-040:** mostrar acción, servicio y equipo antes de confirmar, con la negativa como opción predeterminada. Mantener permisos efectivos de Windows, TLS previo para remoto y credenciales transitorias. Bloquear cambios de destino y cierre desde la aplicación mientras se ejecuta la operación confirmada. Al agotar el plazo o ante fallo con estado incierto, pedir una consulta antes de reintentar. Mostrar estado y modo de inicio observados después de la operación. Registrar fecha, destino, servicio, acción y resultado sin secretos en `%LOCALAPPDATA%\FLIRServiceManager\service-audit`. Si falla el registro de la solicitud, abortar antes del cambio. Si solo falla el registro final, avisar conservando el estado observado.
- **R-041:** estas acciones operan sobre el servicio de Windows. La aplicación no ordena buscar, descargar o instalar parches, reiniciar el sistema ni cambiar GPO o directivas de Windows Update. Con el servicio iniciado, Windows puede seguir las políticas que ya tenga configuradas.

### Fase 3 propuesta — SafRun y recuperación de Archiver

- **R-042:** validar el efecto de SafRun únicamente con el procedimiento de FLIR aplicable a la versión y topología instaladas, un Archiver autorizado, una ventana de mantenimiento y un plan de recuperación. Antes de intervenir, registrar versión/build, Directory, rol primario o de respaldo, cantidad de cámaras esperadas, estado de grabación y almacenamiento. La pérdida de visibilidad al detener SafRun y la recuperación tras iniciarlo son hipótesis a comprobar. El failover puede mantener visibles algunas cámaras. Conservar asignaciones y grabaciones existentes. La sincronización entre Directory y la asignación de cámaras se verifican por separado.
- **R-043:** medir desde la orden confirmada de **Iniciar** (`t0`) con un reloj monotónico y registrar por separado el tiempo hasta `Running`, Archiver conectado en **Admin Center**, primera cámara con video en vivo, todas las cámaras esperadas con video en vivo y primera grabación nueva reproducible en **Control Center** en una cámara que deba grabar. Registrar cámaras recuperadas/esperadas, intervalo de observación, límite de espera y cualquier hito pendiente. Repetir cuando sea viable y conservar cada medición con fecha y condiciones. No usar el tiempo de failover publicado por FLIR como tiempo de arranque de SafRun.

### Aceptación adicional

- **AC-11:** con permisos y confirmación explícita, la opción **Habilitar e iniciar** establece `Manual` si `wuauserv` estaba deshabilitado y verifica el estado devuelto por Windows. Se comprueban por separado **Habilitar**, **Deshabilitar**, **Iniciar** y **Detener**, así como la cancelación, el acceso denegado, un fallo de TLS y la bitácora sin secretos.
- **AC-12:** una futura prueba autorizada de SafRun registra los hitos de R-043. Declara recuperación de las cámaras solo con la evidencia observada y anota las cámaras pendientes o recuperadas mediante failover.
- **AC-13:** ingresar la contraseña una sola vez permite consultar varias veces y aplicar una acción sobre `wuauserv` en el mismo destino. Un fallo conserva la última lectura y muestra su hora. Cambiar de destino o usuario limpia la contraseña. La aplicación permite corregir credenciales incompletas antes de confirmar un cambio.
- **AC-14:** **Detener y deshabilitar** requiere una confirmación y deshabilita `wuauserv` después de verificar que esté detenido. Si falla la detención o no se observa `Stopped`, no se cambia el modo de inicio. **Actualizar servicios** vuelve a consultar el equipo. El estado de Windows Update muestra modo de inicio y estado de ejecución. Verde indica ejecución, amarillo detención o transición y rojo un fallo registrado. Gris indica que aún no hay un estado conocido.
- **AC-15:** **Detener y deshabilitar** aparece en el desplegable junto al listado y se ejecuta con **Aplicar a Windows Update**. El asistente y el panel abren con un tamaño inicial ajustado al área de trabajo y conservan los controles nativos de la ventana. Los contadores de servicios se muestran en una franja compacta.
- **AC-20:** los equipos remotos conservan su última lectura al seleccionarlos desde el árbol y un filtro de servicios en ejecución. La vista **Servicios totales** permite consultar los equipos seleccionados o filtrados, filtrar por nombre de servicio, nombre/IP del equipo, municipio y grupo, y asignar el mismo grupo a varios destinos. El resultado distingue los equipos con lectura y los que todavía no tienen datos. La consulta consolidada es de solo lectura. **Aplicar a servicio** controla la fila elegida con las mismas seis acciones del menú contextual en el destino seleccionado.
- **AC-21:** el registro admite grupo y municipio y un perfil opcional. Los inventarios anteriores siguen cargando. Un perfil guardado puede asignarse a varios servidores y reutilizarse tras reiniciar la aplicación en la misma cuenta Windows.
- **AC-22:** el menú abre **Dashboard** con métricas de inventario y lecturas, actividad FLIR de la sesión e incidencias observadas. El asistente presenta las modalidades como tarjetas. El módulo de credenciales, los desplegables y la vista consolidada comparten la paleta oscura de `docs/design.md`. Las métricas y gráficas se calculan con datos observados y muestran el estado vacío antes de la primera consulta.
- **AC-23:** el panel abre maximizado, conserva la barra nativa, y muestra **Servidores Remotos**, **Dashboard** y **Credenciales** en ese orden. **Buscar servicio** filtra la tabla. Su pie muestra el nombre, estado, modo de inicio y color de la fila seleccionada.
- **AC-24:** la aplicación usa el área de trabajo y el DPI del monitor donde abre la ventana. Un diálogo sigue al monitor de su ventana propietaria. Si el panel alcanza su tamaño legible mínimo, sus controles permanecen accesibles mediante desplazamiento. El ejecutable y las ventanas principales muestran el icono de la aplicación.
- **AC-25:** el asistente abre maximizado y permite abrir el inventario remoto ya guardado. La opción remota descarga una plantilla e importa CSV con nombre, IPv4, grupo, municipio y alias del perfil. Rechaza el lote completo si una fila es inválida o su IPv4 se repite. Los registros importados se guardan al confirmar el asistente. La vista remota exporta todos los servidores con esos campos, sin contraseñas.

## 12. EmiCerRemote — Portal interno de certificados (por implementar)

- **R-044 — Despliegue:** alojar EmiCerRemote en Ubuntu `flirmanager`. El portal puede ejecutarse mediante Docker Compose si la prueba de despliegue confirma que convive con Smallstep y con la publicación de CRL. Smallstep sigue siendo la CA firmante. El contenedor del portal se ejecuta sin privilegios, con una identidad de expedición restringida y sin acceso a las claves privadas de la CA ni al socket del motor de contenedores. Los datos del portal deben persistir fuera de la imagen. [Plan de despliegue](docs/EMICERREMOTE.md).
- **R-045 — Operación guiada:** un operador autorizado puede registrar equipos, importar CSV, seleccionar un lote, aprobar la emisión, transferir los certificados y comprobar su instalación desde la web. El portal explica en qué equipo debe realizarse cada paso y muestra el progreso por VM con estados de registro, emisión, instalación y WinRM verificado. La operación cotidiana no exige abrir SSH, la terminal de Ubuntu ni PowerShell, escribir comandos o mover archivos manualmente. SSH queda disponible para el despliegue y mantenimiento técnico.
- **R-046 — Preparar servidor:** cada VM genera y conserva su clave privada. El asistente Windows se registra de forma autorizada con un código temporal de un solo uso, envía la CSR pública y obtiene el certificado que le corresponde. Si ya hay un canal de administración autorizado, ese canal puede distribuir el asistente. En equipos sin canal de gestión, el operador abre el asistente una vez dentro de la VM con los permisos necesarios. La instalación guarda el certificado en `Cert:\LocalMachine\My`, vincula su huella a WinRM HTTPS/5986 y confirma desde fuera qué certificado presenta el listener. Los cambios de WinRM se realizan fuera de FLIR Service Manager.
- **R-047 — Preparar laptop:** un ejecutable de procedencia verificable comprueba e instala los certificados públicos aprobados de raíz e intermedia en los almacenes Windows correspondientes, prepara y comprueba los datos de revocación y deja disponible FLIR Service Manager. Funciona en una laptop nueva con acceso de red y los permisos de Windows requeridos. Reemplazar o agregar laptops no obliga a reemitir certificados de VM. Las cuentas de operador son independientes de la identidad TLS de las VM.
- **R-048 — Identidad y vigencia:** emitir un certificado WinRM individual por VM, con la IPv4 autorizada como SAN `iPAddress`, nombre validado contra inventario, uso `serverAuth`, puntos de distribución de CRL válidos y vigencia objetivo de 365 días. Rechazar una solicitud cuya identidad no coincida con el inventario aprobado. Verificar que la política y vigencia restante de la CA emisora permiten la vigencia solicitada.
- **R-049 — Renovación anual:** preparar la renovación anticipada y comprobar la nueva cadena y el nuevo listener HTTPS antes de retirar el certificado anterior. Gestionar renovaciones por equipo y por lote, con registro de huellas y vencimientos, avisos y resultado por destino. Si falla la comprobación, restaurar la vinculación anterior cuando siga siendo válida y dejar visible el fallo. Probar el mecanismo de ejecución después del registro inicial según el canal de administración autorizado.
- **R-050 — Actualización de laptops y CRL:** el asistente comprueba y actualiza la confianza pública y los datos de revocación cuando proceda. Si en un futuro se introduce un certificado individual de laptop, su vigencia y renovación se gestionarán explícitamente. La vigencia de la raíz, de la intermedia y de las CRL sigue su propio calendario. Una renovación anual de VM no sustituye la actualización de CRL antes de `nextUpdate`. Verificar la disponibilidad de revocación desde la estación con la política TLS vigente del proyecto.
- **R-051 — Seguridad y auditoría:** controlar quién registra, aprueba o administra lotes. Validar cada CSR, registrar solicitud, aprobación, resultado, número de serie, huella y vencimiento por equipo. Mantener credenciales de emisión restringidas fuera del repositorio, de las imágenes, de las respuestas web y de la bitácora. La clave raíz queda bajo custodia separada de la operación cotidiana.
- **R-052 — Piloto y traslado:** probar en un entorno aislado con una CA de pruebas. Antes de escalar, validar el flujo guiado con varias VM representativas, al menos una laptop limpia, una renovación anticipada y una restauración de los datos del portal. Mantener nombre HTTPS interno, respaldos, procedimientos de renovación y una ruta de migración verificable a Ubuntu Server.

### Aceptación de EmiCerRemote

- **AC-16:** un operador nuevo registra una VM, solicita la emisión y ve **WinRM verificado** siguiendo las pantallas y los asistentes, sin comandos ni copias manuales. El certificado tiene la identidad y vigencia autorizadas.
- **AC-17:** una laptop preparada desde cero consulta una VM ya emitida sin reemitir su certificado. La prueba incluye disponer de las CRL vigentes y actualizar el paquete de confianza desde el asistente.
- **AC-18:** la renovación iniciada antes de caducar cambia la huella observada en WinRM, preserva el acceso y registra el resultado. Una prueba con un fallo controlado muestra el motivo y verifica la recuperación cuando el certificado anterior sigue siendo válido.
- **AC-19:** el portal desplegado en Ubuntu se recupera después de recrear sus contenedores, conserva inventario y auditoría y coexiste con las funciones de CA y CRL que ya utiliza el piloto.

## 13. Funciones consolidadas de FLIR Service Manager

- **R-053 — Interfaz:** usar como referencia `docs/design.md`, `docs/Asistente de Inicio.html` y `docs/Dashboard Principal.html`. El asistente y el panel principal abren maximizados en el monitor correspondiente. Los diálogos siguen a su propietario y los controles de ventana son nativos. El menú muestra **Servidores Remotos**, **Dashboard** y **Credenciales**. El dashboard muestra métricas, incidencias y muestras de lecturas de la sesión. El pie de la tabla refleja el nombre, estado, inicio y color del servicio seleccionado. El icono se incluye en el ejecutable.
- **R-054 — Inventarios y CSV:** mantener separado el equipo local de los servidores remotos. **Servidores agregados** abre los remotos guardados y advierte si hay cambios sin guardar. La plantilla, importación y exportación usan los campos `Nombre,IPv4,Grupo,Municipio,PerfilCredencial`. La importación se valida completa, admite coma o punto y coma y guarda al confirmar. La exportación incluye el alias del perfil. Los servidores físicos remotos de inventarios anteriores se tratan según AC-03.
- **R-055 — Consultas por servidor y por grupo:** mantener la última lectura en memoria por destino. **Servicios totales** permite seleccionar destinos, asignar grupos y filtrar por nombre, IPv4, municipio, grupo o servicio. Las lecturas fallidas conservan los últimos datos con su hora. Las consultas consolidadas no realizan operaciones de escritura. Para un destino remoto se aplica WinRM HTTPS/5986 y la actualización de datos de revocación prevista en la sección 4.
- **R-056 — Servicio y mantenimiento:** **Aplicar a servicio** actúa sobre el servicio seleccionado por destino, con confirmación, resultado y auditoría. **Detener y deshabilitar** verifica la detención antes de cambiar el modo de inicio. Esta ampliación autoriza desarrollar la interfaz individual. Intervenir SafRun exige cumplir R-042 y R-043. Se excluyen lotes, secuencias y detención forzada. La medición de recuperación del Archiver y la instalación de actualizaciones tienen criterios propios y continúan pendientes.

## 14. Escritorio remoto integrado

- **R-057 — Sesión RDP:** mostrar un botón **RDP** bajo cada servidor remoto en el árbol. Abrir el escritorio dentro de la misma ventana mediante el cliente RDP nativo de Microsoft y la IPv4 del servidor por TCP/3389. WinRM y RDP tienen configuración y validación independientes.
- **R-058 — Identidad y credenciales:** exigir autenticación del servidor RDP, habilitar CredSSP y requerir NLA por defecto. Solo R-074 permite ampliar los protocolos por sesión. Reutilizar el nombre de usuario del perfil de credenciales asociado. Leer la contraseña guardada únicamente con confirmación expresa para esa conexión y respetar las políticas de Windows. Usar por defecto el diálogo nativo. La aplicación no habilita RDP ni cambia firewall, GPO o certificados. No guardar credenciales en archivos RDP, argumentos, inventario ni auditoría.
- **R-059 — Tamaño de sesión:** iniciar con las dimensiones del panel en píxeles y la escala de Windows del monitor de origen. Actualizar la resolución al restaurar la pestaña, redimensionar, maximizar o mover entre monitores. Mantener `SmartSizing` para servidores sin ajuste dinámico. Registrar solo destino, hora y resultado de conexión.
- **R-063 — Pestañas de sesión:** mantener una pestaña RDP por destino conectado en la barra **RDP**. **Minimizar sesión** vuelve al panel de servidores y conserva la conexión. Mostrar en verde la pestaña y el botón **RDP activo** del servidor mientras el cliente confirme que la sesión está conectada. Abrir cualquiera de los dos controles restaura el escritorio. Si el cliente está reconectando, retirar la pestaña hasta que confirme el restablecimiento. **Desconectar** cierra la pestaña de esa sesión, vuelve al panel de servidores y conserva las demás sesiones. Al cerrar la aplicación, liberar las conexiones.
- **R-064 — Diagnóstico RDP:** ante una desconexión inesperada, retirar la pestaña y conservar el diagnóstico accesible desde el árbol para mostrar la etapa alcanzada, el código nativo y su detalle cuando exista. Si Windows mostró un aviso de autenticación, indicar las comprobaciones de confianza e identidad del certificado en TCP/3389. Preparar y verificar el certificado del listener RDP por separado de WinRM. El servidor decide si reconecta la sesión de ese usuario conforme a su política de sesiones.
- **AC-26:** con dos Windows Server de laboratorio autorizados, abrir RDP desde la pestaña de cada equipo. Al minimizar, verificar el verde en **RDP activo** y en **Sesiones RDP** y alternar sesiones sin volver a autenticarse. Probar dos escalas y tamaños. **Desconectar** debe quitar solo esa pestaña, retirar su indicador y conservar la otra sesión. Ante un fallo de certificado, de credenciales o de red, comprobar que se conserve el diagnóstico sin el indicador de sesión activa.

## 15. Inicio y perfiles de conexión

- **R-060 — Asistente:** alinear tres tarjetas del mismo ancho y alto. **Servidores agregados** queda a la derecha de **Servidores remotos** y abre el inventario remoto guardado. Avisar si hay cambios pendientes y mantener el asistente abierto si el inventario guardado está vacío. La administración de credenciales se abre desde el panel principal. El asistente permite seleccionar perfiles de credenciales existentes.
- **R-061 — Guardar y continuar:** habilitar la acción tras elegir modalidad. Para el físico, exigir un nombre descriptivo. Para remotos, exigir que la lista tenga al menos un servidor válido y que tenga cambios por guardar. Incluir en el guardado un servidor válido que aún esté escrito en el formulario. Si faltan datos, hay un duplicado o falla el guardado, permanecer en el asistente. Después de guardar, mostrar el equipo local o la lista y pestañas remotas. El acceso a remotos guardados sin edición se hace con **Servidores agregados**.
- **R-062 — Perfiles de conexión:** crear, editar y eliminar conjuntos con un nombre único y al menos dos servidores existentes del inventario remoto. Un servidor puede pertenecer a varios perfiles. Persistir solo el identificador y nombre del perfil y los identificadores de sus servidores. Una vez abierto un perfil, mostrar sus equipos en el árbol y el consolidado abierto desde esa vista. **Todos los servidores** recupera el inventario completo. Si un perfil pierde miembros, mostrar los que siguen registrados cuando queden al menos dos. Con menos de dos, abrirlo desde el administrador para corregirlo. El CSV exporta el inventario completo. Cada destino conserva sus credenciales y la consulta se inicia desde los controles existentes.
- **AC-27:** las tres tarjetas aparecen alineadas y la de acceso directo es la tercera. Guardar un físico completo o un inventario remoto modificado abre la vista de servicios correspondiente. Una captura incompleta, la falta de cambios remotos y un fallo de persistencia mantienen abierto el asistente. **Servidores agregados** abre exclusivamente lo que ya se guardó.
- **AC-28:** guardar un perfil con dos servidores, reiniciar y seleccionarlo muestra ambos en el árbol y el consolidado remoto. **Todos los servidores** recupera el alcance completo. La edición y eliminación de perfiles conservan los servidores y un intento de guardar con un solo servidor se rechaza.

## 16. Reglas para contribuciones y asistentes de código

- Leer este archivo antes de cualquier cambio.
- Si una petición contradice R-001–R-032, señalar el riesgo y proponer una modificación explícita de requisitos antes de implementarla.
- No introducir valores de producción, IPs reales ni usuarios dentro del repositorio de ejemplo.
- Agregar funciones en módulos separados y mantener el instalador/publicación sin pasos ocultos.
- Nunca afirmar que un `.exe` fue compilado o probado en Windows sin evidencia de compilación y pruebas en un Windows real.

## Consola 0.6.0 · UI-0 a UI-6

La referencia visual permanente es [docs/design.md](docs/design.md). Reutilizar los recursos WPF y la iconografía Lucide local. Cada control conserva su destino, condición de habilitación, autorización y evento. Navegar, abrir Propiedades y cambiar tema solo afectan la presentación. Los comandos de consulta y Windows Update mantienen su ejecución explícita. Conservar separadas las señales de TLS, WinRM y RDP.

Se comprobó compilación, inventario, CSV, perfiles, reglas TLS y vistas sintéticas. Se mantiene pendiente la validación operativa de esta compilación. Esta entrega no autoriza nuevas operaciones de TIM. La aplicación conserva la asociación por alias, la protección de perfiles vinculados y el entorno de módulos limitado al proceso hijo incorporados en la base 0.6.0.


## v0.6.1 · Apertura de la consola

Mantener el selector visible durante la construcción inicial. Ajustar la ventana al monitor antes de maximizar una sola vez. Junto a **Aplicar a servicio** se omite la etiqueta redundante. Conservar el destino en la fila, confirmación, resultados y bitácora. Cada mejora publicada incrementa la versión del proyecto y usa su propia carpeta windows-v0.6.1, windows-v0.6.2 y así sucesivamente. Conservar las entregas anteriores.


## UI-V1.0 y UI-V1.1 · FLIR Service Manager 0.6.4

- 0.6.2 · UI-V1.0. Recursos WPF compartidos, tipografía local con alternativas, colores semánticos y geometrías Lucide. Referencias HTML y PNG en docs/ui-v1.
- 0.6.3 · UI-V1.1. Selector con tres modalidades, formulario contextual, filtros por grupo y municipio, tabla de inventario y acciones inferiores.
- 0.6.4 · Navegación solicitada. Panel plegable, árbol de equipos y accesos, barra superior con iconos para sesiones RDP conectadas. Conserva el inventario, las lecturas, las acciones de servicio y las confirmaciones. WinRM se consulta a petición. SSH y SFTP siguen fuera del cliente actual.

- **R-065 — Explorador.** Ocultar y mostrar el panel debe recuperar su ancho sin cambiar la selección, iniciar consultas ni cerrar sesiones. Agrupar por grupo, municipio en ausencia de grupo o Sin grupo. Mostrar únicamente accesos implementados para cada modalidad.
- **AC-29 — Sesiones.** Con inventario y sin conexión la barra no ocupa espacio. Dos sesiones conectadas generan dos pestañas con icono, agrupadas por protocolo. Minimizar mantiene la pestaña. Desconectar una conserva la otra. Una reconexión recupera su pestaña al confirmarse. El diagnóstico de fallo se conserva aparte. Filtrar el inventario no desconecta sesiones.

## 0.6.5 · UI-V1.2 · Vista Servicios

- **R-066 — Barra de servicios.** La barra superior conserva los comandos existentes. El encabezado identifica el equipo y reúne los contadores. El filtro de grupo, la búsqueda, Solo en ejecución, el selector de acción y Aplicar a servicio comparten una barra antes de la tabla. Propiedades comienza debajo de los filtros. Los resultados largos admiten desplazamiento. Mantener las seis acciones por fila, el clic derecho, los permisos y la confirmación. Los contadores representan la lectura filtrada y conservan el guion cuando aún no hay datos.
- **AC-30 — Distribución.** Comprobar ambos temas y escalas de 100, 125 y 150 %. Evitar controles encimados y reservar espacio para el encabezado y una fila aun con Propiedades abierto. Navegar, filtrar y cambiar el tamaño no ejecuta acciones sobre el servidor.

## 0.6.6 · UI-V1.3 · Barra superior de herramientas

La barra agrupa los comandos de Estructura, Conexión, Servicios, Seguridad y Vista. Los grupos se redistribuyen completos según el ancho y se muestran según modalidad, vista y selección. Se mantienen los menús y el árbol de conexiones.

- **R-067 — Herramientas contextuales.** Conservar los eventos y protecciones de los comandos existentes. Agregar servidor solo abre el formulario, incluso con el explorador oculto. Conectar RDP usa la selección del árbol y la autorización habitual. Mantener las seis acciones de servicio y su confirmación en la tabla.
- **AC-31 — Barra superior.** Probar distribución de grupos sin traslapes en ambos temas y escalas de 100, 125 y 150 %. Alternar equipos y comprobar el destino RDP sin conectar. Pasar de Servicios a Panel y regresar conservando la selección. En modo físico ocultar Estructura, RDP y Seguridad remota.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

- **R-068 — Búsqueda de equipos.** Filtrar únicamente el árbol dentro del perfil activo. Preservar la selección si coincide. Si queda fuera, limpiar el destino y exigir selección explícita. La búsqueda no inicia conexiones, no modifica el alcance del consolidado o del CSV y no cierra escritorios. Mantener selección y sesiones al plegar grupos. Asociar RDP activo exclusivamente a conexiones confirmadas.
- **AC-32 — Explorador.** Verificar ambos temas, búsqueda sin distinguir mayúsculas, perfil con un equipo externo, cero resultados, limpieza, contadores y plegado. Comprobar que los comandos por equipo queden inactivos sin destino y que dos sesiones sigan en la barra al ocultar un equipo por búsqueda.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

- **R-069 — Categorías de servicios.** Respetar la clasificación y prioridad existentes. Agrupar la lectura filtrada sin modificar registros, permisos ni operaciones. Plegar una categoría conserva los recuentos y limpia la selección si contiene el destino. Impedir la aplicación sobre filas plegadas. Conservar seis acciones por fila, confirmación y protección de servicios críticos. El encabezado solo expande o pliega.
- **AC-33 — Tabla agrupada.** Probar los tres grupos, ordenación, filtros combinados, estados pendientes y desconocidos, diagnóstico de error y menú contextual. Verificar que plegar otro grupo conserve la selección y que una selección indirecta de una fila plegada no habilite acciones. Comprobar ambos temas y escalas de 100, 125 y 150 %.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

- **R-070 — Propiedades.** Las pestañas solo cambian la vista. Conservar la asociación de perfil por equipo, las confirmaciones y la espera global. El acceso manual utiliza PasswordBox y conserva la limpieza al cambiar de cuenta o destino. El panel y la barra comparten los resultados de cada protocolo. Eliminar detalles anteriores al cambiar de destino o recibir una comprobación sin certificado. El contador RDP incluye sesiones minimizadas conectadas.
- **AC-34 — Estados.** Verificar acceso inicial, perfil ausente, modo físico, TLS pendiente, válido, inválido y sin respuesta, cambio de equipo, WinRM independiente y contador RDP con cero y dos sesiones. Comprobar distribución compacta, temas y escalas. La navegación por sí sola no inicia consultas ni guarda credenciales.

## 0.6.10 · UI-V1.7 · Panel y servicios totales

El panel distingue incidencias y lecturas anteriores. El resumen indica el origen de cada lectura. Resultados comunica el estado de la acción.

- **R-071.** Una consulta fallida debe distinguir los datos anteriores de una consulta exitosa.
- **AC-35.** Comprobar seis indicadores, dos incidencias y seis servicios, uno de lectura anterior. Filtrar por equipo y ejecución.

## 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones

Las pestañas distinguen la sesión seleccionada. El diagnóstico explica la desconexión. Las confirmaciones muestran el destino y ofrecen cancelación.

- **R-072.** Usar OperationPrompt para confirmar cambios de modalidad, baja del inventario, perfil, servicio y consentimiento RDP. Usar un perfil exige una decisión explícita.
- **AC-36.** Alternar dos sesiones simuladas, minimizar y mostrar diagnóstico. Revisar que cancelar sea seguro y que pedir credenciales a Windows sea independiente del perfil.

## 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento

El resumen separa nombre y dirección. Los filtros de servicio y ejecución conservan la lista de equipos y su selección.

- **R-073.** Etiquetar filtros y listas para automatización, conservar foco de teclado y virtualización de filas. Mostrar nombres completos en la ayuda cuando se recorten.
- **AC-37.** Revisar el resumen a 690 × 420 y 1180 × 680. Comprobar nombres accesibles, selección y resultados con carga sintética.

## 0.6.13 · L2.4 · Compatibilidad RDP

- **R-074.** Solo para un destino autorizado, permitir CredSSP y TLS con consentimiento explícito por sesión. El modo normal conserva CredSSP. Comprobar autenticación del servidor en ambos modos. En compatibilidad exigir cliente compatible con la lista restringida, pedir credenciales mediante Windows, omitir la lectura del perfil de FLIR y registrar el modo autorizado en el resultado local. No guardar la elección, cambiar el servidor, omitir avisos ni reintentar automáticamente con otros protocolos.
- **AC-38.** Pruebas locales aprobadas de configuración, diálogo y bloqueo ante rechazo del cliente. Pendiente abrir sesiones reales con y sin exigencia de NLA en laboratorio, comprobar rechazo de identidad inválida y aislamiento de perfiles y pestañas. La autorización del modo no acredita el protocolo negociado.
