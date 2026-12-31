# Fases de implementación

## Fase 1 — Estructura, inventario, consulta

**Incluida en este código:** asistente obligatorio al iniciar, único servidor físico o múltiples VM por IPv4, inventarios separados, panel con estados FLIR/Update, consulta local y consulta remota por WinRM HTTPS/5986 con validación TLS previa. El operador verificó la consulta local en un equipo con Latitude. El 2 de diciembre de 2026 verificó la consulta remota desde la estación para un destino registrado en la modalidad de un solo equipo. Queda pendiente repetirla en el inventario virtualizado y alternar entre varias VM.

## Fase 2 — Control de servicios

La primera entrega incorpora control individual de `wuauserv` con confirmación, permisos de Windows, verificación posterior y bitácora local sin secretos. Las pruebas funcionales de escritura quedan pendientes de un entorno autorizado. La ampliación a otros servicios, los roles propios y el almacenamiento seguro de credenciales requieren aprobación.

La v0.5.7 incorpora el cliente de Escritorio remoto de Windows en el panel remoto, con una pestaña por destino y ajuste al monitor de origen. La validación con Windows Server se realiza según AC-26.

## Fase 3 — Diagnóstico FLIR Latitude

Medir desde la orden de inicio de SafRun hasta que Windows vea el servicio en ejecución, Admin Center vea el Archiver conectado, Control Center muestre video en vivo y se pueda reproducir una grabación nueva. Registrar cámaras recuperadas, hitos pendientes, topología y condiciones de prueba según R-042 y R-043. Las consultas de eventos 1053/7009/7036 y la integración con Latitude se evalúan por separado.

## Fase 4 — Windows Update

Separar control de servicios de actualización, búsqueda/descarga/instalación de actualizaciones y políticas de reinicio. Nunca ejecutar orden de reinicio/apagado desde la aplicación.

## Fase 5 — Operación avanzada

Monitoreo periódico, reportes, alertas, grupos por instalación, RBAC y operaciones masivas secuenciales con bloqueo de simultaneidad y ventanas de mantenimiento.

## UI-0 a UI-6 · Consola 0.6.0

Implementación visual y pruebas locales realizadas. Consulta [la matriz y las evidencias](design.md). La aceptación operativa en laboratorio queda pendiente. Se conserva el alcance funcional previo de TIM.


## Ampliación de UI-6 · servicio individual

Comprobar que **Aplicar a servicio** queda inactivo sin fila. Abrir con clic derecho una fila distinta y verificar que las seis opciones coincidan con el selector. Revisar equipo, nombre y acción en la confirmación y cancelar. Verificar filtros, cambio de equipo y consulta consolidada de solo lectura. Reservar las escrituras para un laboratorio autorizado.


## UI-V1.0 y UI-V1.1 · FLIR Service Manager 0.6.4

- 0.6.2 · UI-V1.0. Recursos WPF compartidos, tipografía local con alternativas, colores semánticos y geometrías Lucide. Referencias HTML y PNG en docs/ui-v1.
- 0.6.3 · UI-V1.1. Selector con tres modalidades, formulario contextual, filtros por grupo y municipio, tabla de inventario y acciones inferiores.
- 0.6.4 · Navegación solicitada. Panel plegable, árbol de equipos y accesos, barra superior con iconos para sesiones RDP conectadas. Conserva el inventario, las lecturas, las acciones de servicio y las confirmaciones. WinRM se consulta a petición. SSH y SFTP siguen fuera del cliente actual.

Validación local 0.6.4 con SDK 10.0.404. DesktopChecks en Debug e InventoryChecks en Release aprobados. Se verificaron temas claro y oscuro, filtro de grupos, panel plegable, dos sesiones simuladas, cambio de destino y retirada de pestañas, inventario, CSV, perfiles y reglas TLS locales. Evidencias con datos ficticios en ui-v1/validacion-0.6.4. Pendiente validar el cliente RDP nativo con dos destinos de laboratorio. Publicación win-x64 autocontenida con SHA-256 300C00B841830E778D31F1D9F87787769CF7BCF314957F48F64330EA9FCB059D.

## 0.6.5 · UI-V1.2 · Vista Servicios

La barra superior conserva los comandos existentes. El encabezado identifica el equipo y reúne los contadores. El filtro de grupo, la búsqueda, Solo en ejecución, el selector de acción y Aplicar a servicio comparten una barra antes de la tabla. Propiedades comienza debajo de los filtros. Los resultados largos admiten desplazamiento.

Validación local con SDK 10.0.404. dotnet build Debug sin errores ni advertencias. DesktopChecks Debug e InventoryChecks Release aprobados, incluidos filtros, menú por fila, inventario, perfiles, CSV, TLS local y sesiones simuladas. Se corrigió la falta de espacio para la tabla al abrir Propiedades a 1366 × 768 al 150 %. Capturas sintéticas en ui-v1/validacion-0.6.5. Publicación win-x64 autocontenida SHA-256 22CC12DF903F0FDFBF83EC639A88706DC80C2FDBF5AA066D93E8A2B4AB0026B6. Pendiente validación operativa con conexiones reales.

## 0.6.6 · UI-V1.3 · Barra superior de herramientas

La barra agrupa los comandos de Estructura, Conexión, Servicios, Seguridad y Vista. Los grupos se redistribuyen completos según el ancho y se muestran según modalidad, vista y selección. Se mantienen los menús y el árbol de conexiones.

SDK 10.0.404. dotnet build Debug sin errores ni advertencias. DesktopChecks e InventoryChecks aprobados con datos ficticios. Se comprobó la distribución en 1366 × 768 y 1920 × 1080 a 100, 125 y 150 %, cambio de vista y destino, apertura del formulario, sesiones simuladas, menú de servicio, inventario, perfiles, CSV y reglas TLS locales. Capturas en ui-v1/validacion-0.6.6. Pendiente verificación interactiva con teclado y conexiones reales. Publicación win-x64 autocontenida SHA-256 99143ECCF81DDAF8591F68E7729C58A8D83F17B05D99E503162AEFFC29ACF927.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

SDK 10.0.404. Compilación Debug sin errores ni advertencias. DesktopChecks e InventoryChecks aprobados con datos ficticios, filtros por perfil, grupos, selección, CSV, TLS local y dos sesiones RDP simuladas. Vistas WPF en claro y oscuro, 1366 × 768 y 1920 × 1080 al 100, 125 y 150 %. Evidencia en ui-v1/validacion-0.6.7. Pendientes pruebas con teclado y conexiones reales. Publicación win-x64 autocontenida SHA-256 527B2202060573CCA0CAB443E4821113C39D892297257092F12BE9375272BB1E.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

SDK 10.0.404. dotnet build Debug sin advertencias ni errores. DesktopChecks e InventoryChecks aprobados. Datos ficticios en tres grupos, plegado, selección indirecta, menú de seis acciones, filtros, ordenación, inventario, perfiles, CSV, TLS local y sesiones simuladas. Vistas WPF en ambos temas a 1366 × 768 y 1920 × 1080 al 100, 125 y 150 %. Evidencia en ui-v1/validacion-0.6.8. Pendientes teclado interactivo y lectura real de laboratorio. Publicación win-x64 autocontenida SHA-256 42C3F772C6D7327A3C3A712A3EEB8A6CC7AF2CAF4A3D14D8ED3F6B09F7B0ADDB.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

SDK 10.0.404. dotnet build Debug sin errores ni advertencias. DesktopChecks Debug e InventoryChecks Release aprobados. Se corrigió una selección de pestañas compartida entre ventanas de prueba. Validación con datos ficticios de acceso inicial, perfil ausente, modo local, cambio de equipo, TLS válido, inválido y sin respuesta, WinRM pendiente y recuento RDP simulado. Temas claro y oscuro, consola en 1366 × 768 y 1920 × 1080 al 100, 125 y 150 %. Capturas en ui-v1/validacion-0.6.9. Pendientes teclado interactivo, cambios reales de credenciales y conexiones en laboratorio. Publicación win-x64 autocontenida SHA-256 8C94DBA653C6A0978737D8935678A6F976E5C29E2F3B939D9C23CC2FE49E259B.

## 0.6.10 · UI-V1.7 · Panel y servicios totales

El panel distingue incidencias y lecturas anteriores. El resumen indica el origen de cada lectura. Resultados comunica el estado de la acción.

## 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones

Las pestañas distinguen la sesión seleccionada. El diagnóstico explica la desconexión. Las confirmaciones muestran el destino y ofrecen cancelación.

## 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento

El resumen separa nombre y dirección. Los filtros de servicio y ejecución conservan la lista de equipos y su selección.

Compilación, DesktopChecks e InventoryChecks aprobados en las tres entregas. [Evidencia, huellas y pendientes de laboratorio](VALIDACION-UI-V1.md).

## 0.6.13 · L2.4 · Validación local

SDK 10.0.404. Debug y publicación win-x64 correctos. DesktopChecks e InventoryChecks aprobados. Diálogo con y sin perfil en claro y oscuro, 560 × 360 y 490 × 550 con escala simulada 125 % en compatibilidad. El control local admitió ambas configuraciones sin llamar a Connect. No se probaron conexiones reales, producción, DPI físico ni teclado integral. Pendiente AC-38.
