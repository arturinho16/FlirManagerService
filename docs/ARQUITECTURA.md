# Arquitectura técnica — FLIR Service Manager

## Decisiones de diseño

**Tipo de programa:** C# WPF, .NET 10, un proceso de escritorio Windows. **No** requiere backend, Docker, una BD ni un agente en los equipos remotos durante Fase 1.

```text
FLIR-Service-Manager.exe
  ├─ App.OnStartup → StartupWizardWindow (obligatorio cada vez)
  │      ├─ PhysicalServer: equipo local
  │      ├─ VirtualizedServers: registro remoto por IPv4
  │      └─ Servidores agregados: acceso directo al inventario remoto guardado
  ├─ HostRepository → JSON por modalidad en %LOCALAPPDATA%
  ├─ ConnectionProfileRepository → perfiles por usuario con referencias a equipos remotos
  └─ MainWindow
         ├─ lista del modo activo, agregar/quitar VM si procede
         ├─ filtros FLIR, Windows Update, Todos
         └─ PowerShellServiceQuery
                ├─ local: Win32_Service (CIM)
                └─ remoto: WinRmTlsInspector → Invoke-Command -UseSSL -Port 5986
```

### Componentes actuales

| Archivo | Responsabilidad |
|---|---|
| `App.xaml.cs` | Crea el asistente obligatorio y abre la vista de servicios cuando se guarda o se elige el inventario remoto guardado. |
| `Views/StartupWizardWindow.xaml(.cs)` | Elección físico/virtual, validación de entradas, precarga y guardado de inventarios. |
| `Models/LaunchMode.cs` | Enumeración con dos modos excluyentes. |
| `Models/ManagedHost.cs` | Nombre, dirección, local/remoto, preferencia WinRM HTTPS. |
| `Validation/HostValidator.cs` | Rechaza IPv4 inválidas y formato de dirección no aceptado. |
| `Infrastructure/HostRepository.cs` | Serialización JSON y validación de cantidad/duplicados. |
| `Views/ConnectionProfilesWindow.xaml(.cs)`, `Infrastructure/ConnectionProfileRepository.cs` | Editan conjuntos de servidores remotos y guardan sus identificadores en un JSON por usuario. |
| `Infrastructure/PowerShellServiceQuery.cs` | Obtiene servicios Windows sin modificarlos; timeout/cancelación. |
| `Infrastructure/WinRmTlsInspector.cs` | Prueba TCP/5986, negocia TLS con la confianza de Windows y valida la identidad SAN. Devuelve resultado y metadatos del certificado. |
| `Models/ServiceRecord.cs` | Clasifica FLIR, Update u Otros. Para FLIR comprueba el prefijo `DVTel` tanto en `Name` como en `DisplayName`. |
| `MainWindow.xaml(.cs)` | Dashboard, lista, filtros y acciones de consulta. |
| `Views/RemoteDesktopWorkspace.xaml(.cs)`, `Infrastructure/RemoteDesktopClient.cs` | Pestañas persistentes durante la ejecución y cliente ActiveX Microsoft RDP en `WindowsFormsHost`. |

### Frontera de seguridad

El control de Fase 2 circula por el mismo adaptador PowerShell y usa la misma comprobación TLS que la consulta remota. La solicitud serializa una acción enumerada. El script restringe el destino de escritura a `wuauserv` y devuelve un inventario CIM actualizado. La bitácora de cada operación guarda la intención y el resultado en un archivo por operación bajo `%LOCALAPPDATA%\FLIRServiceManager\service-audit`.

El proceso de escritorio se ejecuta con la cuenta Windows que lo abre. La consulta local utiliza CIM. La consulta remota requiere los permisos de Windows. Los perfiles explícitos se guardan en el Administrador de credenciales de Windows y el inventario conserva su alias. El campo de contraseña temporal se limpia al cambiar de usuario o destino. La lectura más reciente de cada destino se conserva en memoria y alimenta la vista del equipo y el consolidado.

La comprobación previa no usa credenciales. `SslStream` exige cadena, identidad SAN, vigencia y autenticación de servidor. Primero usa los datos de revocación locales. Si la cadena solo falla por falta de datos de revocación, reintenta con revocación en línea dentro del plazo de la operación. PowerShell WinRM aplica su propia validación en una conexión independiente.

### Persistencia

Los dos archivos JSON contienen datos **no secretos**. El inventario virtual no comparte filas con el físico. Reemplazar el físico no elimina las VMs y viceversa.

El asistente carga cada archivo por separado. El repositorio recorta espacios exteriores en las direcciones antes de comparar duplicados y devuelve o guarda las direcciones normalizadas.

`connection-profiles.json` guarda nombres de perfil e identificadores de los miembros. La vista remota resuelve esos identificadores contra el inventario actual y utiliza el resultado para el árbol y su vista consolidada. El dashboard y la exportación de inventario abarcan todos los servidores registrados.

El panel invalida la consulta activa al cambiar de destino o cerrar la ventana. Solo la consulta activa puede actualizar los resultados, mensajes y controles. Abrir o cancelar el asistente de cambio conserva la consulta en curso.

El adaptador usa HTTPS/5986 para toda consulta remota. El campo JSON histórico `useHttps` permanece por compatibilidad. La consulta no usa ese campo para elegir el transporte.

El escritorio remoto usa el cliente local `mstscax.dll` y TCP/3389. Cada sesión conserva su propia superficie nativa al cambiar de pestaña. El panel calcula píxeles y escala a partir del monitor activo, solicita los cambios por `UpdateSessionDisplaySettings` y mantiene `SmartSizing`. Los eventos se registran en `%LOCALAPPDATA%\FLIRServiceManager\rdp-audit` sin credenciales.

El indicador verde sigue los eventos de inicio de sesión, reconexión y desconexión del cliente nativo. Se muestra en la pestaña de escritorio y en el botón del servidor. La desconexión solicitada libera esa superficie y quita su pestaña. Un fallo conserva el diagnóstico en el panel del escritorio hasta que el operador lo cierre.

### Certificado del listener RDP

RDP y WinRM conservan vinculaciones independientes. Un certificado válido en 5986 puede coexistir con un certificado autofirmado en 3389. El panel RDP muestra la etapa de la sesión, el aviso de autenticación indicado por Windows y los códigos de desconexión disponibles.

Si la inspección TLS desde la cuenta del operador funciona pero el cliente integrado devuelve 263, comprueba la cadena del certificado públicamente presentado por el puerto 3389 desde los dos contextos de la estación Windows. `certutil -user -verify <certificado.cer>` usa los almacenes del usuario. `certutil -verify <certificado.cer>` comprueba el contexto de equipo. Si solo falla el segundo con `CERT_E_CHAINING`, revisa que la raíz aprobada esté en **Entidades de certificación raíz de confianza** y que su emisora intermedia esté en **Entidades de certificación intermedias**, ambas de **Equipo local**. La distribución de confianza en este ámbito requiere autorización de la estación y verificación previa de las huellas de la CA. [Microsoft Learn — Ámbitos de los almacenes de certificados](https://learn.microsoft.com/en-us/windows-server/identity/ad-cs/inspect-certificates-manage-certificate-stores).

En el Windows Server autorizado, consulta la huella vigente de **RDP-Tcp** desde PowerShell con permisos administrativos:

```powershell
$rdp = Get-CimInstance -Namespace 'root/cimv2/TerminalServices' -ClassName Win32_TSGeneralSetting -Filter "TerminalName='RDP-Tcp'"
$rdp | Select-Object TerminalName, SSLCertificateSHA1Hash, SSLCertificateSHA1HashType, UserAuthenticationRequired
```

Si se autoriza el cambio y la vinculación es administrada localmente, selecciona un certificado de servidor vigente instalado en **Personal** del equipo local (`Cert:\LocalMachine\My`). Comprueba que tiene clave privada, EKU de autenticación de servidor, un SAN con la IPv4 registrada y una cadena verificable desde la estación. Si se reutiliza el certificado de WinRM, confirma que la política de PKI autoriza ambos usos. Concede a `NETWORK SERVICE` permiso de **lectura** de la clave desde **Administrar claves privadas** si hace falta y conserva la huella previa para reversión. Si una directiva controla la vinculación, gestiona el certificado vía esa directiva.

```powershell
$huellaAprobada = Read-Host 'Huella verificada del certificado RDP'
$huellaAprobada = ($huellaAprobada -replace '\s','').ToUpperInvariant()
if ($huellaAprobada -notmatch '^[A-F0-9]{40}$') { throw 'La huella no es válida.' }
$certificado = Get-Item -Path "Cert:\LocalMachine\My\$huellaAprobada" -ErrorAction Stop
if (-not $certificado.HasPrivateKey -or $certificado.NotBefore -gt (Get-Date) -or $certificado.NotAfter -le (Get-Date)) {
    throw 'El certificado debe estar vigente y tener clave privada.'
}
if ($rdp.SSLCertificateSHA1HashType -eq 2) { throw 'La vinculación está controlada por directiva.' }
Set-CimInstance -InputObject $rdp -Property @{ SSLCertificateSHA1Hash = $huellaAprobada } -ErrorAction Stop
```

Antes de cerrar la vía de administración que ya funciona, confirma desde la estación que RDP presenta la huella aprobada y permite iniciar sesión con validación estricta. La política de sesión única del servidor y la identidad Windows efectiva determinan si el segundo cliente retoma la sesión anterior. [Microsoft Learn — Vinculación RDP](https://learn.microsoft.com/es-es/troubleshoot/windows-server/remote/remote-desktop-listener-certificate-configurations) · [Microsoft Learn — Política de sesión única](https://learn.microsoft.com/en-us/windows/client-management/mdm/policy-csp-admx-terminalserver#ts_single_session).

### Proyección modular

Al ampliar el producto, introducir carpetas `Application/UseCases`, `Services/Flir`, `Services/WindowsUpdate`, `Security`, `ViewModels` y `Tests/Unit`. El primer prototipo mantiene `code-behind` limitado para facilitar la revisión; **no** se presenta como MVVM completo.

### Distinción importante

**Modo de operación**: local o remoto. **Tipo de destino**: servidor físico o VM. Son ejes diferentes: el software puede ejecutarse en un Windows físico y administrar una VM remota, o ejecutarse dentro de una VM y consultar otro servidor físico remoto. El asistente elige el *inventario de destino*; cada elemento se consulta por su IP o por la API local, según corresponda.

En el escenario local, una copia del ejecutable corre dentro de cada Windows que se desea consultar, físico o virtual. **Servidor físico** usa CIM en ese Windows. En el escenario remoto, el ejecutable corre en la laptop. VMware aloja los diez Windows Server 2019 de referencia, **Archiver 01** a **Archiver 10**. Cada entrada del inventario **Servidores remotos** apunta a la IPv4 de una VM, y el panel presenta los servicios que ese Windows devuelve por WinRM HTTPS.

## Presentación WPF 0.6.0

MainWindow conserva los eventos y la selección del inventario. El panel de propiedades utiliza visibilidad enlazada. App.ApplyTheme suministra tokens dinámicos a ConsoleTheme.xaml y Lucide.xaml contiene las geometrías locales. El cliente RDP mantiene su superficie nativa. Los cambios de dimensiones se limitan a ResizeWorkspace. El banco DesktopChecks opera sobre archivos temporales.

RemoteDesktopWorkspace mantiene por separado las sesiones del cliente y la colección de conexiones confirmadas que alimenta SessionTabs. Los filtros y la selección de HostsListBox actúan en el inventario. NavigationGroup es de presentación y no se serializa.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

FilterNavigation aplica un predicado al ICollectionView del árbol. El resumen de Servicios resuelve el perfil directamente sobre el inventario. La búsqueda no se persiste. El estado del escritorio se obtiene de ConnectedAddresses mediante RdpConnectedConverter.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

ApplyFilter conserva la lista priorizada y crea una ListCollectionView agrupada por ServiceRecord.Group. ServiceGroupSummary calcula el resumen de CollectionViewGroup y ServiceHeaderWidth dimensiona el encabezado. La selección conserva referencias al registro de servicio de la lectura actual. El plegado opera en la vista.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

Los controles de diagnóstico enlazan Text y Foreground a los indicadores TLS y WinRM. RdpCount usa ConnectedAddresses del cliente de escritorio. Los cambios de pestaña no crean clientes ni duplican llamadas. El editor sigue usando CredentialVault con las mismas confirmaciones y restricciones de eliminación.

## UI-V1.7 a UI-V1.9

OperationalDashboard y ServiceOverviewWindow distinguen la lectura anterior. ServiceOverviewWindow actualiza solo las filas al filtrar servicios. OperationPrompt centraliza confirmaciones y conserva las respuestas Yes, No y Cancel de los llamadores. RemoteDesktopWorkspace mantiene el control de sesiones. Los transportes y la persistencia de credenciales se mantienen independientes de la presentación.

## L2.4 · Cliente RDP integrado

RemoteDesktopWorkspace conserva la autorización en la sesión. OperationPrompt permite optar por compatibilidad. RemoteDesktopClient mantiene AuthenticationLevel 1 y CredSSP habilitado, exige la restricción CredSSP;TLS para esa excepción y bloquea credenciales proporcionadas por FLIR en ese modo. El control elige el protocolo. No hay sondeo del servidor ni cambio de WinRM. Véase [IMsRdpExtendedSettings de Microsoft](https://learn.microsoft.com/en-us/windows/win32/termserv/imsrdpextendedsettings-property).
