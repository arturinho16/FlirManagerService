# WinRM HTTPS con CA privada

FLIR Service Manager v0.3 consulta equipos Windows remotos exclusivamente por WinRM sobre TCP/5986. La laptop ejecuta la aplicación y cada VM Windows presenta su propio certificado. La consulta local usa CIM. Una red interna con conectividad, confianza y datos de revocación disponibles localmente permite operar sin DNS público ni acceso a internet.

## Preparación autorizada de una VM de laboratorio

1. Elige una VM Windows autorizada y confirma que su IPv4 es estable. Comprueba que la ruta desde la laptop llega al Windows invitado. Mantén el acceso restringido a la red o estaciones de administración autorizadas.
2. Usa una CA privada administrada, por ejemplo una PKI interna o una CA dedicada al laboratorio. Emite un certificado X.509 de **autenticación de servidor** (EKU `1.3.6.1.5.5.7.3.1`) para la VM. Incluye su IPv4 exacta en el SAN como `iPAddress`, con el nombre del equipo en el sujeto para facilitar la configuración de WinRM. Si usas DNS interno para un servidor físico, incluye ese nombre en el SAN como `dNSName`.
3. Genera preferentemente la solicitud y la clave privada en la VM. Instala allí el certificado emitido con su clave privada en **Equipo local → Personal** (`Cert:\LocalMachine\My`). Mantén un certificado y una clave propios para cada destino. La clave privada de la CA se conserva en su entorno de administración.
4. Distribuye a la laptop el certificado **público** de la raíz privada para el almacén de raíces de confianza de Windows y la cadena intermedia que corresponda. Verifica la huella de la raíz por un canal confiable antes de instalarla. Para redes cerradas, asegúrate de disponer de los intermedios y datos vigentes de revocación en Windows. La inspección usa el almacén y las cachés locales de Windows. Si la política exige revocación y los datos faltan o están vencidos, la cadena puede rechazarse. Windows PowerShell WinRM vuelve a validar el certificado en su propia conexión.
5. El administrador autorizado vincula el certificado al punto de escucha WinRM HTTPS en la VM y verifica la regla de entrada para TCP/5986. La huella del punto de escucha debe corresponder al certificado emitido para esa VM. Limita el acceso de red a los orígenes de administración autorizados. Los cambios de certificados, WinRM y firewall se preparan fuera de la aplicación.
6. Usa una cuenta Windows autorizada para acceder al punto de conexión de PowerShell Remoting y leer CIM. Para IPv4 o grupo de trabajo, especifica credenciales explícitas según las políticas de Windows. Este flujo no requiere certificados de cliente.

## Comprobaciones de solo lectura

Desde v0.5.2, cuando la única incidencia TLS es que falta información vigente de revocación, el inspector permite que Windows consulte la CRL publicada. Si esa consulta falla, verifica la vigencia y el acceso al punto de distribución desde la estación. La app sigue exigiendo la validación.

En la VM autorizada, comprueba que el punto de escucha esté habilitado en HTTPS/5986 y coincida la huella del certificado:

```powershell
winrm enumerate winrm/config/listener
```

Desde la laptop, sustituye la dirección reservada del ejemplo por la IPv4 de esa VM:

```powershell
$vm = '192.0.2.10'
Test-NetConnection -ComputerName $vm -Port 5986
Test-WSMan -ComputerName $vm -UseSSL -Port 5986
```

En el asistente, agrega el nombre y la IPv4 de la VM en **Servidores remotos**. Selecciónala y pulsa **Verificar certificado HTTPS**. Revisa sujeto, emisor, huella y vigencia. Después introduce el usuario y contraseña solo en la aplicación y pulsa **Consultar servicios**. Contrasta los servicios y sus estados con los observados dentro de esa VM. Repite con otros destinos solo después de aprobar la primera prueba.

| Resultado | Comprobación siguiente |
|---|---|
| TCP/5986 inaccesible | Ruta, firewall, estado del servicio WinRM y punto de escucha en esa IPv4. |
| TCP responde con error de negociación TLS | Verificar que el servicio del puerto es WinRM HTTPS y que las políticas TLS son compatibles. |
| Certificado inválido | Verificar SAN, vigencia, EKU, raíz, intermedios y datos de revocación. |
| TLS correcto y consulta WinRM rechazada | Verificar cuenta, contraseña, políticas de autenticación y permisos del punto de conexión y CIM. |

Si Windows PowerShell rechaza HTTPS por IPv4 aunque la inspección de la aplicación sea válida, comprueba primero el error de WinRM, el SAN, la configuración del cliente y sus políticas. El inventario de servidores remotos usa IPv4 y exige un SAN de tipo iPAddress.

[Microsoft Learn — Certificado WinRM HTTPS](https://learn.microsoft.com/es-es/troubleshoot/windows-client/system-management-components/configure-winrm-for-https) · [Microsoft Learn — Conexiones remotas por dirección IP](https://learn.microsoft.com/en-us/powershell/module/microsoft.powershell.core/about/about_remote_troubleshooting?view=powershell-5.1#how-to-use-an-ip-address-in-a-remote-command) · [RFC 9525 — Identidad TLS por IP](https://www.rfc-editor.org/rfc/rfc9525.html#section-6.4)
