# Verificación de FLIR Service Manager 0.6.10 a 0.6.12

Las tres entregas son acumulativas. Desde la raíz, con SDK 10.0.404 y dependencias locales, se ejecutaron por versión los siguientes pasos.

- `dotnet build src/FLIRServiceManager -c Debug` compiló la aplicación.
- `dotnet run --project tests/DesktopChecks -c Debug` verificó vistas WPF sin mostrar ventanas interactivas, con inventarios temporales. Se renderizaron los temas claro y oscuro. La consola se comprobó a 1366 × 768 y 1920 × 1080 con escalas simuladas de 100, 125 y 150 %.
- `dotnet run --project tests/InventoryChecks -c Release` validó inventarios, CSV, perfiles y reglas TLS locales.
- `dotnet publish` produjo ejecutables Release win-x64 autocontenidos en carpetas independientes con la licencia Lucide. Las pruebas anteriores pasaron sobre código fuente. Los ejecutables publicados se cotejaron por versión y huella.

## 0.6.10 · UI-V1.7 · Panel y servicios totales

El panel distingue incidencias y lecturas anteriores. El resumen indica el origen de cada lectura. Resultados comunica el estado de la acción.

Comprobar seis indicadores, dos incidencias y seis servicios, uno de lectura anterior. Filtrar por equipo y ejecución.

[Capturas con datos ficticios](ui-v1/validacion-0.6.10/) · SHA-256 del ejecutable `42976D6157C86F4F15F24277BCE70B16F4B89EF8EEADCF5C938B0E0255B59426`

## 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones

Las pestañas distinguen la sesión seleccionada. El diagnóstico explica la desconexión. Las confirmaciones muestran el destino y ofrecen cancelación.

Alternar dos sesiones simuladas, minimizar y mostrar diagnóstico. Revisar que cancelar sea seguro y que pedir credenciales a Windows sea independiente del perfil.

[Capturas con datos ficticios](ui-v1/validacion-0.6.11/) · SHA-256 del ejecutable `71899C4E80E30EA0502AE33C04CE6FE85294BE84CD180CFD9FAB7A2809307558`

## 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento

El resumen separa nombre y dirección. Los filtros de servicio y ejecución conservan la lista de equipos y su selección.

Revisar el resumen a 690 × 420 y 1180 × 680. Comprobar nombres accesibles, selección y resultados con carga sintética.

[Capturas con datos ficticios](ui-v1/validacion-0.6.12/) · SHA-256 del ejecutable `99D62F6C801F05AFB257617F937851C8BBC5655F385271B482397F191F4A6CE8`

### Prueba de carga de 0.6.12

Con 120 equipos ficticios y 1,000 servicios de un equipo, 20 cambios de filtro alternaron entre 10 y 1,000 coincidencias en 37 ms en la corrida local. Se midió el filtrado síncrono antes del renderizado. A 1366 × 768 se crearon 12 filas visuales. No se midió latencia de red ni tiempo de arranque. La prueba exige resultados correctos y virtualización, sin imponer un umbral de tiempo.

### Regresión y límites

Se conservaron las verificaciones de inicio, explorador, acciones de servicio, propiedades, estados TLS y WinRM simulados y modalidad local. Las versiones de archivo de las carpetas principales 0.6.0 a 0.6.9 coinciden con su numeración. Las huellas de 0.6.4 a 0.6.9 aparecen en FASES.md. No se ejecutaron los binarios históricos.

En laboratorio queda probar navegación completa con teclado y lector de pantalla, DPI físico, botones de los diálogos modales, consentimiento de perfil con Windows y conexión, minimización, reconexión y cierre con ActiveX RDP real. No se usaron servidores productivos ni se modificaron servicios.
