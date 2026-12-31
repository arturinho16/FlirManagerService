# Plan de pruebas manuales — Fase 1

Realizar primero en equipo Windows de laboratorio y después en un servidor FLIR autorizado, **solo en lectura**.

| ID | Prueba | Resultado esperado |
|---|---|---|
| T01 | Abrir el programa | Asistente obligatorio; no se abre dashboard sin confirmar. |
| T02 | Elegir servidor físico | Solo un host local, con campos descriptivos y sin IP ni DNS. |
| T03 | Abrir con un inventario físico remoto antiguo con IPv4 | El destino aparece en la modalidad de servidores remotos y la ficha física solo administra este Windows. |
| T04 | Intentar agregar segundo físico | No existe botón de agregar físico; reemplazo solo mediante asistente. |
| T05 | Elegir virtual → sin VMs | No permite finalizar. |
| T06 | Añadir 3 VMs válidas | Se guardan tres IP diferentes y aparecen tres destinos. |
| T07 | Repetir IP | Rechaza duplicado. |
| T08 | Capturar texto que no es IP en VM | Rechaza valor no IPv4. |
| T09 | Cerrar/abrir app | Vuelve a pedir modo y recuerda inventarios. |
| T10 | Alternar físico/virtual | Listas separadas, sin pérdidas ni mezcla. |
| T11 | Consultar servicios locales | Lista real de servicios y estados. |
| T12 | Consultar remoto sin WinRM | Mensaje de conexión fallida; sin cambios al servidor. |
| T13 | Consultar remoto WinRM HTTPS válido | Lista real tras autenticación. |
| T14 | Filtrar FLIR / Windows Update | Clasificaciones y conteos coherentes. En un equipo con Latitude, comprobar que los servicios con nombre visible `DVTel.*`, como `DVTel.SafRun`, aparecen en «Solo FLIR». |
| T15 | Cerrar una sesión con contraseña | No existe contraseña guardada en JSON. |
| T16 | Buscar Start/Stop/Restart/Update | No hay acciones de escritura habilitadas en Fase 1. |
| T17 | Cancelar asistente de cambio | Sigue activo el modo e inventario anterior. |
| T18 | Quitar última VM en dashboard | No permite inventario virtual vacío. |
| T19 | Cambiar de VM durante una consulta | La respuesta del destino anterior no cambia el estado ni los resultados del nuevo. |
| T20 | Abrir y cancelar el asistente con una consulta en curso | Se conserva el destino y la consulta en curso. |
| T21 | Abrir el asistente en un perfil de prueba con un inventario inválido y otro válido | Se informa el archivo afectado y se precarga el inventario válido. |
| T22 | Abrir un inventario de laboratorio anterior con `useHttps: false` | El destino sigue precargado. El panel indica HTTPS/5986. Un equipo con solo HTTP no se consulta. |
| T23 | Consultar desde la laptop una VM Archiver Windows Server 2019 autorizada | Validar TCP/5986 y WinRM HTTPS desde esa laptop. Registrar la IPv4 de la VM en **Servidores remotos** y comparar los servicios y estados recibidos con Servicios de Windows en esa VM. |
| T24 | Agregar más VM Archiver autorizadas y alternar el destino seleccionado | Cada VM tiene su propia entrada. Los resultados y conteos corresponden al Archiver consultado. |
| T25 | Verificar el certificado de una VM de laboratorio por IPv4 | Se muestran sujeto, emisor, huella y vencimiento. El indicador TLS queda verde y WinRM sigue pendiente de consulta. |
| T26 | Consultar destinos de laboratorio con puerto cerrado o TLS incompatible | El panel diferencia que TCP no está disponible de un fallo durante la negociación TLS. |
| T27 | Verificar un destino de laboratorio con SAN incorrecto, cadena no confiable o certificado vencido | El indicador TLS queda rojo y no se ejecuta la consulta WinRM. |
| T28 | Probar TLS válido con una cuenta de laboratorio sin permiso de remoting | El certificado se muestra válido y la consulta WinRM indica fallo de autenticación o permisos. |
| T29 | Probar tiempo máximo remoto inválido y cambiar de destino durante la inspección | Se rechazan valores fuera de 5 a 300 segundos y el resultado anterior no cambia el panel del nuevo destino. |
| T30 | Consultar servicios y revisar el orden y diagnóstico | Se muestran el nombre interno y visible. SafRun y Archiver preceden a otros FLIR, luego se priorizan Windows Update y BITS. Los servicios detenidos muestran por separado el diagnóstico disponible en Windows. |

### Fase 2 — laboratorio autorizado

| ID | Prueba | Resultado esperado |
|---|---|---|
| T31 | Confirmar **Habilitar e iniciar** con `wuauserv` deshabilitado y detenido | Cambia a inicio manual y se verifica `Running`. La bitácora contiene la solicitud y el resultado. |
| T32 | Probar habilitar, iniciar, detener y deshabilitar por separado | Cada acción cambia solo el estado o modo solicitado. Deshabilitar un servicio en ejecución pide detenerlo primero. |
| T33 | Rechazar la confirmación, probar con TLS inválido y usar una cuenta sin permisos sobre el servicio | Cancelar deja Windows intacto. TLS inválido bloquea la acción. Los fallos de permisos o el plazo agotado se muestran sin declarar éxito. No se guardan credenciales. |
| T34 | En un Windows remoto autorizado, introducir credenciales, consultar dos veces y aplicar **Habilitar** sin reintroducir la contraseña | Las consultas conservan la tabla y se verifica el cambio de `Disabled` a `Manual`. Tras un fallo provocado en laboratorio, se conserva la última lectura con su hora. Cambiar de usuario o destino limpia la contraseña. |
| T35 | En un Windows autorizado, elegir **Detener y deshabilitar** en el desplegable del listado, pulsar **Aplicar a Windows Update** y luego **Actualizar servicios** | Se pide una confirmación. El servicio se deshabilita solo tras observar `Stopped`. El indicador muestra **Deshabilitado · Stopped** en amarillo si se detuvo sin error. La actualización vuelve a leer el equipo con la misma sesión. |
| T36 | Abrir el asistente y el panel con el escalado de pantalla habitual y redimensionar la ventana principal | Los controles de minimizar, maximizar, restaurar y cerrar se ven. Los contadores ocupan una franja compacta y la tabla y su desplegable se pueden usar. |
| T37 | Registrar dos VM autorizadas con grupo, municipio y un mismo perfil guardado. Consultar ambas y alternar equipos desde el árbol | Se conserva la última lectura por equipo. El filtro de ejecución, los filtros del consolidado y la selección de varios equipos muestran solo los servicios esperados. Asignar un grupo y volver a abrir conserva los metadatos. |
| T38 | Crear un perfil de laboratorio, asignarlo, cerrar y volver a abrir bajo la misma cuenta | Se reutiliza el perfil y el JSON contiene solo el alias. Eliminarlo impide reutilizar la contraseña y la aplicación permite introducir otra. |
| T39 | Abrir el asistente, el dashboard y Credenciales, y consultar un destino de laboratorio | Se muestra la paleta oscura también en desplegables y perfiles. El dashboard empieza sin muestras y solo agrega cifras y actividad a partir de lecturas reales. |
| T40 | Abrir la aplicación y alternar filas con estados distintos en Servidores Remotos | El panel abre maximizado. El menú tiene tres entradas en el orden previsto. El pie cambia de nombre, estado y color al seleccionar otra fila. |
| T41 | Abrir con dos monitores de escalas distintas, cambiar la escala o el tamaño de una sesión RDP y reducir la ventana | La ventana abre dentro del monitor esperado. Los diálogos aparecen en el monitor de su propietario y el desplazamiento deja acceder a los controles en áreas pequeñas. El icono aparece en el ejecutable y en el panel. |
| T42 | Abrir el asistente e importar la plantilla con dos IPv4 de laboratorio. Guardar, reabrir por **Servidores agregados** y exportar | El asistente abre maximizado. La exportación conserva el inventario y sus campos. Una IPv4 repetida o una fila inválida deja el lote sin aplicar. El CSV solo incluye el alias de credenciales. |
| T43 | Abrir el asistente, verificar la alineación, elegir físico con nombre vacío y remoto sin cambios, e intentar guardar. Luego registrar un equipo local o introducir una captura remota válida y guardar. | El asistente sigue abierto ante una captura inválida o remotos sin cambios. El guardado válido abre directamente la vista de servicios. La tercera tarjeta abre el inventario remoto guardado y pide confirmación si se va a descartar una captura. |
| T44 | Con tres destinos de laboratorio, guardar un perfil con dos, reabrir la aplicación, entrar por **Servidores agregados** y abrir el perfil. Editarlo y eliminarlo. | El árbol y **Servicios totales** muestran los dos miembros. **Todos los servidores** vuelve a mostrar los tres. Se rechaza un perfil con un solo servidor. Al eliminar el perfil siguen registrados los tres. |
| T45 | En laboratorio, conectar por **RDP** a dos servidores y minimizar la primera sesión antes de abrir la segunda. Restaurar desde el botón **RDP activo** o desde **Sesiones RDP** y desconectar una. | Cada sesión conectada se muestra en verde aunque esté minimizada. Desconectar quita la pestaña y el verde de ese servidor, vuelve a la lista, conserva la otra sesión y genera una entrada de auditoría sin secretos. |
| T46 | Probar el escritorio con dos monitores y escalas distintas, maximizar, reducir la ventana y restaurar la pestaña después de moverla. Repetir con un host sin ajuste dinámico. | El escritorio usa el área de la aplicación. El servidor que admite cambio dinámico ajusta su resolución. En el otro se conserva el escalado del cliente. |
| T47 | En un entorno autorizado, probar un perfil con y sin consentimiento de contraseña, una cuenta sin permiso, un certificado RDP con identidad inválida y un destino inaccesible. | Windows presenta su autenticación cuando corresponde. Los fallos se muestran en la sesión. La inspección WinRM permanece independiente y no se guardan secretos en el registro RDP. |
| T48 | Probar un destino cuyo WinRM presenta un certificado válido y cuyo RDP presenta un autofirmado. Cerrar el aviso nativo de RDP. Tras vincular un certificado RDP autorizado, repetir. | El diagnóstico sigue visible con el código y la referencia al certificado del puerto 3389. Cuando Windows valida el certificado de RDP, puede continuar al inicio de sesión. |
| T49 | Si RDP devuelve 263 y WinRM sigue operativo, comparar la cadena del certificado de 3389 con `certutil -user -verify` y `certutil -verify`. | Se identifica si falta la confianza en los almacenes de equipo. Después de que un administrador distribuya la CA verificada, se comprueba la cadena de equipo y se repiten RDP y la consulta WinRM independientemente. |

Para verificar inventarios en un directorio temporal y las reglas TLS con certificados de prueba en memoria:

```powershell
dotnet run --project .\tests\InventoryChecks\InventoryChecks.csproj -c Debug
```

**Verificado por el operador en el servidor físico con Latitude instalado directamente:** consulta local con 237 servicios recibidos, 12 FLIR, 5 de Windows Update y 17 con el filtro combinado. Buscar `DVTel.SafRun` devolvió una fila, con nombre interno `SafRun.exe`. Las cantidades corresponden a esa consulta.

**Verificado por el operador en modo físico remoto el 2 de diciembre de 2026:** certificado HTTPS válido, consulta autenticada, 238 servicios recibidos y 12 FLIR en ejecución.

**Pruebas pendientes:** registrar múltiples entradas desde el asistente WPF y comprobar WinRM HTTPS con VM Archiver autorizadas. La prueba de inventario con IPv4 de ejemplo se puede hacer sin consultar servicios. También quedan pendientes las demás versiones de Windows Server contempladas, WinRM HTTPS por DNS interno, el control de `wuauserv` en laboratorio y la prueba de recuperación de Archiver de R-042 y R-043. Sigue la [guía de CA privada](../docs/CA_PRIVADA_WINRM_HTTPS.md).

## Validación de consola UI-6 en laboratorio aislado

1. Abrir ambos temas y verificar teclado, foco, lector de pantalla y contraste con dos escalas físicas. Revisar menús desplegados y avisos largos.
2. Alternar A/B/A y Panel/Servicios. Verificar que no se inicien conexiones y que el destino coincida con el árbol, diagnóstico y resultados.
3. Abrir Propiedades, cancelar una asociación ficticia y verificar que se conserve la anterior. Revisar manual, perfil ausente y cambio de modalidad.
4. Comparar filtros y columnas con la base. Expandir Windows Update sin aplicar. Verificar que la barra de estado permanezca accesible al reducir la ventana. Las pruebas operativas requieren un alcance independiente.


## Ampliación de UI-6 · servicio individual

Comprobar que **Aplicar a servicio** queda inactivo sin fila. Abrir con clic derecho una fila distinta y verificar que las seis opciones coincidan con el selector. Revisar equipo, nombre y acción en la confirmación y cancelar. Verificar filtros, cambio de equipo y consulta consolidada de solo lectura. Reservar las escrituras para un laboratorio autorizado.

## UI-V1 · AC-29

1. En ambos temas comprobar el selector, filtrar el inventario, recuperar Todos y abrir Servidores agregados. Sin conectar, comprobar la ausencia de pestañas.
2. Ajustar el ancho del panel, plegar y restaurar. Verificar la selección, lectura y acceso a resultados.
3. Solo en laboratorio autorizado, conectar dos escritorios, minimizar, cambiar de pestaña, filtrar el árbol y desconectar uno. Comprobar los indicadores y la ausencia de traslapes a distintas escalas.
4. Verificar el diagnóstico tras una interrupción en segundo plano. Cerrar el diagnóstico y recuperar la conexión. Confirmar que un fallo no aparece como sesión activa.

DesktopChecks simula cambios de estado sin conectar al cliente nativo. La prueba con escritorios reales queda pendiente.

## 0.6.5 · UI-V1.2 · Vista Servicios

1. Con inventario de laboratorio, revisar ambos temas en 1366 × 768 y 1920 × 1080 a 100, 125 y 150 %. Alternar Propiedades y el explorador. Verificar que los filtros no se encimen y que se pueda recorrer la tabla y los resultados.
2. Verificar que Aplicar a servicio quede deshabilitado sin selección. Revisar las seis opciones al hacer clic derecho en otra fila. Cancelar antes de ejecutar cambios.

## 0.6.6 · UI-V1.3 · Barra superior de herramientas

La barra agrupa los comandos de Estructura, Conexión, Servicios, Seguridad y Vista. Los grupos se redistribuyen completos según el ancho y se muestran según modalidad, vista y selección. Se mantienen los menús y el árbol de conexiones.

1. Comprobar AC-31 con y sin selección, con Propiedades abierto y con el explorador oculto. Recorrer los botones por teclado en ambos temas.
2. Abrir Agregar servidor y verificar que el inventario permanezca intacto sin guardar. Cambiar el equipo seleccionado y comprobar el destino de Conectar RDP.
3. Solo en laboratorio autorizado, probar apertura, minimización y restauración de RDP por ambos accesos. Verificar TLS y actualizar servicios por separado.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

1. Con dos equipos del perfil y uno fuera, probar coincidencias parciales, Esc, Limpiar y cambio de perfil. Verificar que la búsqueda no asigne un destino distinto.
2. Plegar grupos con teclado y ratón. Revisar el foco, la selección y el registro en ancho mínimo.
3. Solo en laboratorio autorizado, abrir dos sesiones, filtrar una y recuperar ambas desde la barra. Comparar el resumen del perfil y la exportación completa.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

1. En laboratorio, comprobar las tres categorías con Todos los servicios. Ordenar por nombre, buscar y alternar Solo en ejecución. Comparar totales con la lectura.
2. Plegar el grupo seleccionado y verificar que Aplicar a servicio se deshabilite. Recorrer la tabla con teclado. Desplegar y usar el menú contextual sobre otra fila. Cancelar antes de ejecutar cambios.
3. Probar con Propiedades abierto, en ambos temas y escalas, con muchas filas. Verificar desplazamiento, lectura de nombres largos y diagnóstico.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

1. En ambos temas abrir Propiedades con teclado, alternar Acceso y Diagnóstico, revisar el foco y los mensajes completos con desplazamiento en escala de 150 %.
2. En laboratorio comprobar que los campos manuales se limpien al cambiar de destino y la contraseña al cambiar de usuario. Comprobar cancelación de asociación y protección de perfiles vinculados.
3. Con autorización y destinos de laboratorio, validar TLS sin autenticación, consultar WinRM y minimizar dos escritorios. Verificar cada indicador y la limpieza de los datos anteriores.

## 0.6.10 · UI-V1.7 · Panel y servicios totales

El panel distingue incidencias y lecturas anteriores. El resumen indica el origen de cada lectura. Resultados comunica el estado de la acción.

## 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones

Las pestañas distinguen la sesión seleccionada. El diagnóstico explica la desconexión. Las confirmaciones muestran el destino y ofrecen cancelación.

## 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento

El resumen separa nombre y dirección. Los filtros de servicio y ejecución conservan la lista de equipos y su selección.

En laboratorio aislado, simular una consulta fallida tras una lectura válida. Revisar el origen anterior y filtrar sin perder la selección. Usar teclado y lector de pantalla. Cancelar con Esc cada confirmación y verificar que nada se ejecute. Con dos sesiones RDP autorizadas, probar pedir credenciales, minimizar, alternar y desconectar una sin afectar la otra. Registrar DPI y tema.

## AC-38 · L2.4 · Solo laboratorio autorizado

1. Con un equipo que exige NLA, comprobar el modo normal, cancelar y reabrir. Usar un perfil de laboratorio solo con permiso explícito.
2. En un equipo con TLS de confianza y NLA opcional, marcar la excepción, comprobar que se oculta el perfil y elegir Conectar con Windows. Validar una sesión y el registro local. La aceptación del diálogo no demuestra el protocolo utilizado.
3. Cerrar y volver a abrir. Verificar que la elección no persiste y el otro destino sigue en su modo. Comprobar Tab, Espacio y Esc en ambos temas.
4. Con un certificado de laboratorio incorrecto o cliente incompatible, confirmar bloqueo sin sesión activa, reintento ni transferencia del perfil. No intervenir en servidores productivos.
