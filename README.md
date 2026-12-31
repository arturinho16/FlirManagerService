# FLIR Service Manager — v0.6.13

Aplicación Windows con consulta local y remota por WinRM HTTPS. La Fase 2 inicial incorpora control individual de Windows Update.

## Escritorio remoto · 0.6.13

Elige RDP en el árbol o Conectar RDP. Confirma el nombre y la IPv4. Para la conexión normal deja la casilla desmarcada y usa Windows o autoriza tu perfil. Si el destino está autorizado para NLA opcional y requiere compatibilidad, marca la casilla y pulsa Conectar con Windows. FLIR no leerá el perfil para ese intento. Se requiere Windows 11 24H2 o posterior con control compatible. Si Windows rechaza la identidad del servidor, revisa el certificado de RDP. No uses la opción para corregir un error de confianza.

## Consola de administración

Abre artifacts/windows-v0.6.13/FLIR-Service-Manager.exe. Selecciona un equipo del árbol del explorador. En **Propiedades** revisa la autenticación y el tiempo de espera. **Verificar TLS** y **Actualizar servicios** son acciones independientes. Consulta la barra de estado y los detalles en Propiedades. Usa RDP debajo del destino. Consulta la [guía de la consola](docs/design.md) para revisar las fases visuales y sus límites.

## Abrir el proyecto con Codex en Windows 11

Descomprime el ZIP en `C:\Proyectos` para obtener `C:\Proyectos\FLIR-Service-Manager`. Abre **esa carpeta raíz** en Codex. El archivo `AGENTS.md` indica a Codex que debe consultar las reglas antes de realizar cambios. Lee la guía [Inicio con Codex en Windows 11](docs/INICIO_CON_CODEX_WINDOWS11.md) para el primer arranque, el comando `codex` y la compilación de prueba.

## Documentación de referencia

- [AGENTS.md](AGENTS.md) — instrucciones específicas para Codex.

- [REGLAS_DEL_PROYECTO.md](REGLAS_DEL_PROYECTO.md) — reglas obligatorias y criterios de aceptación.
- [docs/ARQUITECTURA.md](docs/ARQUITECTURA.md) — arquitectura, componentes y flujo técnico.
- [docs/FASES.md](docs/FASES.md) — fases y alcances.
- [docs/CA_PRIVADA_WINRM_HTTPS.md](docs/CA_PRIVADA_WINRM_HTTPS.md) — certificados y prueba de laboratorio por IPv4.
- [tests/PRUEBAS_MANUALES.md](tests/PRUEBAS_MANUALES.md) — pruebas recomendadas en Windows.

## ¿Qué pasa cuando abres el programa?

**Cada vez** aparecerá un asistente con tres tarjetas:

**Servidor físico:** se ejecuta en el Windows que se desea consultar. Puedes identificarlo con nombre descriptivo, grupo, municipio y perfil. La consulta local usa la sesión Windows actual.

**Servidores remotos:** registra uno o más servidores Windows, físicos o virtuales, con IPv4 única. Si habías guardado un único equipo en el modo físico remoto, búscalo en esta modalidad y confirma el inventario.

Ambos inventarios se conservan separados. Puedes cambiar de modalidad desde la ventana principal. El inventario solo guarda el alias del perfil de credenciales.

**Servidores agregados**, a la derecha, abre el inventario remoto guardado. **Guardar y continuar** abre la vista de servicios después de guardar un registro local válido o los cambios de la lista remota. En **Servidores remotos** puedes descargar una plantilla, importar un CSV con `Nombre,IPv4,Grupo,Municipio,PerfilCredencial` y confirmar el lote con **Guardar y continuar**. En el panel remoto, **Exportar servidores** genera un CSV con las mismas columnas.

En el panel remoto, abre **Administración → Editar grupos**, escribe un nombre, marca al menos dos servidores y pulsa **Guardar perfil**. El selector **Grupo de servidores** muestra los equipos guardados en el árbol. **Todos los servidores** vuelve al inventario completo. Los perfiles se guardan por usuario. El módulo **Credenciales** se abre desde el menú principal.

Pulsa **RDP** debajo del servidor para abrir su escritorio dentro de la aplicación. **Minimizar sesión** vuelve a la vista de servicios y conserva la conexión. La pestaña en **RDP** y el botón **RDP activo** aparecen en verde mientras la sesión esté conectada. Puedes restaurarla desde cualquiera de los dos. **Desconectar** cierra esa pestaña y vuelve a la vista de servicios. El escritorio se ajusta al espacio y a la escala del monitor local.

Si Windows rechaza la identidad del servidor, revisa el certificado que presenta su listener RDP por **TCP/3389**. El panel del escritorio conserva el diagnóstico después de cerrar el diálogo de Windows. [Preparación del certificado RDP](docs/ARQUITECTURA.md#certificado-del-listener-rdp).

- **Escenario 1, ejecución local.** Abre el ejecutable dentro del Windows del servidor físico o de cada VM y selecciona **Servidor físico** en la interfaz actual. La consulta local se realiza mediante CIM. El caso validado tiene FLIR Latitude instalado directamente en el Windows de un servidor físico.
- **Escenario 2, consulta desde la laptop.** Abre el ejecutable en la laptop y elige **Servidores remotos**. En el despliegue VMware de referencia, las diez VM Windows Server 2019 se llaman **Archiver 01** a **Archiver 10**. Agrega la IPv4 de cada VM y selecciona un Archiver por consulta. El ejecutable se usa en la laptop y cada VM responde por WinRM HTTPS.

## Requisitos

- Para compilar: Windows x64 con SDK **.NET 10** (o Visual Studio con herramientas de desarrollo de escritorio .NET).
- Para ejecutar: Windows 11 x64 o Windows Server 2016, 2019, 2022 o 2025 x64 con escritorio, y Windows PowerShell 5.1. La publicación incluye el runtime de .NET. Consulta los [requisitos de .NET para Windows](https://learn.microsoft.com/dotnet/core/install/windows).
- Consulta remota: WinRM HTTPS en TCP/5986, certificado emitido por una CA privada de confianza en el cliente, SAN válido para la IPv4 o DNS interno del destino y cuenta autorizada.
- Escritorio remoto: cliente RDP de Windows (`mstscax.dll`), destino con RDP habilitado y NLA obligatoria por defecto, acceso autorizado a TCP/3389 y certificado RDP de confianza válido para la IPv4 registrada.
- En modo local no se requiere WinRM para consultar los servicios del propio equipo.

## Compilación

Abre PowerShell en la carpeta raíz:

```powershell
.\build.ps1
```

O para desarrollo:

```powershell
dotnet run --project .\src\FLIRServiceManager\FLIRServiceManager.csproj
```

Salida prevista de publicación: `publish\win-x64\FLIR-Service-Manager.exe`.

Compila y ejecuta las pruebas de la aplicación WPF en Windows.

## Operación Fase 1

1. Ejecuta el `.exe` y elige una modalidad.
2. Carga el servidor físico único o las IPs de cada VM.
3. Guarda y continúa. Selecciona el servidor de la lista.
4. Para un destino remoto, puedes usar **Verificar certificado HTTPS** y revisar sujeto, emisor, huella y vencimiento. El tiempo máximo remoto se ajusta entre 5 y 300 segundos para esa sesión. Proporciona credenciales explícitas si consultas por IPv4 o en un grupo de trabajo. Con DNS interno de dominio puedes probar con la cuenta integrada si está autorizada.
5. Pulsa **Actualizar servicios** y aplica filtros FLIR / Windows Update.
6. Para editar la modalidad, pulsa **Cambiar modalidad**. En virtualizado puedes agregar nuevas VMs sin abandonar el panel.

La aplicación no escanea redes ni configura WinRM. Un host inaccesible produce error y no afecta a los demás.

### Windows Update — Fase 2 inicial

Selecciona el equipo, actualiza los servicios, elige la fila de Windows Update y selecciona **Habilitar e iniciar** y pulsa **Aplicar a servicio**. Confirma el destino y el cambio. Cuando `wuauserv` está deshabilitado, la aplicación lo cambia a inicio manual y lo inicia. También puedes habilitar, deshabilitar, iniciar o detener el servicio por separado. Para deshabilitarlo, primero debe estar detenido.

El panel verifica el estado y el modo de inicio informados por Windows y deja una bitácora en `%LOCALAPPDATA%\FLIRServiceManager\service-audit`. Si una operación falla, la tabla conserva la última lectura y el mensaje muestra su hora. Windows puede actuar según sus políticas de actualización vigentes.

Elige **Detener y deshabilitar** en el selector bajo la tabla y pulsa **Aplicar a servicio**. La aplicación exige observar el servicio detenido antes de deshabilitarlo. **Actualizar servicios** vuelve a leer el equipo. El modo de inicio y el estado de ejecución de Windows Update se muestran debajo de la tabla.

El filtro **Solo FLIR** reconoce servicios Latitude que muestran el prefijo `DVTel` en el nombre visible de Windows.

Las entradas antiguas se conservan. La v0.3 usa HTTPS incluso si el inventario previo indicaba HTTP. Si un destino solo escucha en HTTP, prepara WinRM HTTPS antes de consultarlo.

## Conectividad (solo diagnósticos, sin cambios)

Si la caché de revocación está desactualizada, la aplicación permite a Windows recuperar la información vigente antes de autenticarse. El destino se bloquea si Windows no puede verificar la cadena.

Desde el equipo administrador:

```powershell
Test-NetConnection 192.0.2.10 -Port 5986
Test-WSMan -ComputerName 192.0.2.10 -UseSSL -Port 5986
```

*La IP es un ejemplo. WinRM sobre IP exige configuración de certificado/identidad y permisos adecuados.* No se recomienda usar `TrustedHosts=*` ni desactivar validaciones TLS.

## Rutas de datos

Inventario sin contraseñas, por usuario Windows:

```text
%LOCALAPPDATA%\FLIRServiceManager\inventory-physical.json
%LOCALAPPDATA%\FLIRServiceManager\inventory-virtual.json
```

## Alcance actual y limitaciones

- Implementado en el código: asistente al iniciar, físico único, varias IPv4 de VMs, inventarios separados, búsqueda/filtros y lectura de servicios locales/remotos.
- Validado por el operador en un servidor físico con Latitude instalado directamente: consulta local, filtros FLIR y Windows Update, filtro combinado y búsqueda por nombre visible.
- El operador validó la consulta WinRM de extremo a extremo en un destino el 2 de diciembre de 2026. Quedan pendientes el inventario con varias VM y las demás versiones de Windows Server del plan de pruebas.
- El control de `wuauserv` requiere una prueba funcional autorizada. El clic derecho selecciona la fila y ofrece las mismas seis opciones para un servicio individual. Verifica siempre el equipo y el nombre antes de confirmar. Gestión de parches, reinicio de servicios, roles propios, alertas y monitoreo quedan en fases posteriores.
- El estado `Stopped` se muestra separado del diagnóstico basado en el código que devuelve Windows. `Running` indica el estado del servicio, mientras que la grabación se verifica por separado.
- La contraseña se reutiliza en memoria mientras se mantengan el equipo y el usuario. Puedes borrarla desde el campo correspondiente. Se borra al cambiar de equipo, usuario o modalidad y al cerrar el panel. Se transmite a PowerShell mediante entrada estándar.
- Por ahora solo IPv4 para máquinas virtuales; falta la implementación y prueba de IPv6.

## Publicación

El icono del ejecutable y de las ventanas principales está en `src/FLIRServiceManager/Assets/FLIR-Service-Manager.ico`. Puedes sustituirlo por un ICO multirresolución con transparencia y recompilar. Los tamaños recomendados son 16, 24, 32, 48 y 256 píxeles.

En la consola, selecciona un servidor del árbol para ver la última lectura de un equipo. **Ver resumen** reúne las lecturas y permite consultar, filtrar y agrupar varios destinos. En **Administración → Gestionar credenciales** puedes guardar un perfil en el Administrador de credenciales de Windows y asignarlo en el asistente o en el panel de conexión. El inventario guarda el alias del perfil.

El **Dashboard operativo** muestra el inventario, las últimas lecturas y las incidencias verificadas. En **Servidores** están el explorador, los controles TLS y **Aplicar a servicio**. La gráfica muestra muestras de la sesión y se llena al consultar equipos.

El portal interno de certificados **EmiCerRemote** está en diseño. Consulta su [arquitectura y plan de despliegue](docs/EMICERREMOTE.md) y las reglas R-044 a R-052.

Este es un proyecto interno **no afiliado a Teledyne FLIR**. No incorpora componentes propietarios del fabricante.


## v0.6.1 · Apertura de la consola

Mantener el selector visible durante la construcción inicial. Ajustar la ventana al monitor antes de maximizar una sola vez. Junto a **Aplicar a servicio** se omite la etiqueta redundante. Conservar el destino en la fila, confirmación, resultados y bitácora. Cada mejora publicada incrementa la versión del proyecto y usa su propia carpeta windows-v0.6.1, windows-v0.6.2 y así sucesivamente. Conservar las entregas anteriores.


## UI-V1.0 y UI-V1.1 · FLIR Service Manager 0.6.4

- 0.6.2 · UI-V1.0. Recursos WPF compartidos, tipografía local con alternativas, colores semánticos y geometrías Lucide. Referencias HTML y PNG en docs/ui-v1.
- 0.6.3 · UI-V1.1. Selector con tres modalidades, formulario contextual, filtros por grupo y municipio, tabla de inventario y acciones inferiores.
- 0.6.4 · Navegación solicitada. Panel plegable, árbol de equipos y accesos, barra superior con iconos para sesiones RDP conectadas. Conserva el inventario, las lecturas, las acciones de servicio y las confirmaciones. WinRM se consulta a petición. SSH y SFTP siguen fuera del cliente actual.

Usa **Ocultar panel** y **Mostrar panel** para recuperar espacio. Expande un equipo y elige **WinRM** para ver servicios o **RDP** para abrir el escritorio. Si falló una sesión minimizada, vuelve al mismo acceso para leer y cerrar el diagnóstico antes de reintentar.

## 0.6.5 · UI-V1.2 · Vista Servicios

La barra superior conserva los comandos existentes. El encabezado identifica el equipo y reúne los contadores. El filtro de grupo, la búsqueda, Solo en ejecución, el selector de acción y Aplicar a servicio comparten una barra antes de la tabla. Propiedades comienza debajo de los filtros. Los resultados largos admiten desplazamiento.

Selecciona una fila antes de aplicar la acción o abre el menú contextual de la fila. Revisa equipo y servicio en la confirmación.

## 0.6.6 · UI-V1.3 · Barra superior de herramientas

La barra agrupa los comandos de Estructura, Conexión, Servicios, Seguridad y Vista. Los grupos se redistribuyen completos según el ancho y se muestran según modalidad, vista y selección. Se mantienen los menús y el árbol de conexiones.

En Servicios, selecciona un equipo remoto para usar **Conectar RDP**. **Agregar servidor** despliega el registro del explorador sin guardar datos. **Grupos** abre el editor. **Ver panel** y **Ver servicios** permanecen disponibles con el explorador oculto.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

En **Navegación**, escribe parte del dato y selecciona el equipo. **Limpiar** o Esc quita el filtro. Si la búsqueda oculta el destino, vuelve a seleccionarlo antes de operar. **Contraer grupos** y **Expandir grupos** afectan la presentación del árbol. Cambiar de perfil limpia la búsqueda. **Resumen** mantiene el alcance del perfil en Servicios.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

Pulsa el encabezado para plegar o expandir una categoría. **Total filtrado** incluye las filas plegadas. Al plegar la categoría de la selección, vuelve a desplegarla y selecciona una fila antes de aplicar una acción. **Todos los servicios** incluye la categoría Otros si hay coincidencias.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

Selecciona el equipo y abre **Propiedades → Acceso**. Elige un perfil o usa el acceso manual. Deja ambos campos vacíos para usar tu sesión de Windows. **Gestionar credenciales** abre el editor de perfiles de Windows. La espera de 5 a 300 segundos se aplica a toda la ventana.

Pulsa **Verificar TLS** para comprobar la identidad. Usa **Actualizar servicios** para comprobar también WinRM. En **Diagnóstico** puedes leer los mensajes completos y ver los detalles del certificado cuando estén disponibles.

## 0.6.10 · UI-V1.7 · Panel y servicios totales

El panel distingue incidencias y lecturas anteriores. El resumen indica el origen de cada lectura. Resultados comunica el estado de la acción.

## 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones

Las pestañas distinguen la sesión seleccionada. El diagnóstico explica la desconexión. Las confirmaciones muestran el destino y ofrecen cancelación.

## 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento

El resumen separa nombre y dirección. Los filtros de servicio y ejecución conservan la lista de equipos y su selección.

[Pruebas y límites de las tres entregas](docs/VALIDACION-UI-V1.md).
