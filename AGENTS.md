# Instrucciones para Codex — FLIR Service Manager

Este archivo aplica a todo el repositorio. Lee `REGLAS_DEL_PROYECTO.md` como fuente normativa ANTES de editar el código. Consulta `README.md`, `docs/ARQUITECTURA.md`, `docs/FASES.md` y `tests/PRUEBAS_MANUALES.md` según la tarea.

## Objetivo actual

Desarrollar y verificar FLIR Service Manager, aplicación de escritorio Windows híbrida (local y remota), hecha con WPF/C#/.NET 10. La Fase 1 define inventario y consulta. La **Fase 2 inicial** añade acciones explícitas solo para `wuauserv` según R-039 a R-041. La ampliación posterior R-056 admite acciones individuales sobre la fila seleccionada. Las pruebas de escritura requieren autorización específica y para SafRun aplican R-042 y R-043.

## Restricciones obligatorias

1. Respeta las reglas y los criterios de aceptación de `REGLAS_DEL_PROYECTO.md` según la fase aplicable. Si la petición entra en conflicto, explícalo antes de modificar código.
2. No agregues ni ejecutes automáticamente comandos para **iniciar, detener, reiniciar servicios, reiniciar/apagar Windows o instalar actualizaciones** en Fase 1.
3. No cambies configuración de WinRM, firewall, certificados, GPO ni registro de Windows en hosts administrados sin instrucción expresa del usuario.
4. Nunca almacenes credenciales en el repositorio, fuentes, inventarios, capturas o logs. Usa exclusivamente WinRM HTTPS/5986 y valida la cadena de confianza, la vigencia y la identidad SAN. Mantén habilitadas las comprobaciones TLS del cliente WinRM. Para la preparación del laboratorio, consulta `docs/CA_PRIVADA_WINRM_HTTPS.md`.
5. No asumas que `Running` de DVTel garantiza que Latitude grabe. `SafRun` controla procesos; no inventes ni automatices una secuencia de reinicio de Archiver.
6. No inventes servidores/IP de producción. Usa ejemplos reservados o datos claramente ficticios. La app debe reportar servicios reales, no simulados.
7. Mantén el inventario físico (exactamente uno) separado del virtual (una o varias VM con IPv4 única). Muestra el selector de modalidad al **iniciar cada ejecución**.
8. Mantén compatibilidad con Windows x64, Windows PowerShell 5.1 para consulta y .NET 10/WPF. No afirmes que Windows o WinRM se probó sin evidencia.

## Flujo de trabajo en este proyecto

1. Antes de tocar archivos, resume brevemente lo que entendiste de la tarea y qué archivos revisarás.
2. Lee primero los documentos y localiza el código correspondiente. Evita reescrituras masivas no solicitadas.
3. Implementa cambios pequeños y comprobables. No toques servidores remotos ni credenciales sin autorización.
4. Para pruebas: intenta `dotnet --info`; después `dotnet build .\src\FLIRServiceManager\FLIRServiceManager.csproj -c Debug`, y para publicar ejecuta `build.cmd` o `dotnet publish`. Si falla, informa errores exactos sin afirmar éxito.
5. Revisa `tests/PRUEBAS_MANUALES.md`; no ejecutes pruebas destructivas ni que alteren grabaciones.
6. Si cambian requisitos o funcionamiento, actualiza `REGLAS_DEL_PROYECTO.md`, `README.md`, `CHANGELOG.md` y documentos relacionados.
7. Al terminar informa: archivos modificados, comandos ejecutados, resultado comprobado, pendientes y riesgos.

## Primer encargo recomendado en Codex

Haz **solo auditoría y compilación local**: lee `AGENTS.md`, `REGLAS_DEL_PROYECTO.md`, `README.md`, `docs/ARQUITECTURA.md` y `docs/FASES.md`; inspecciona la estructura; verifica el SDK; compila; reporta errores y, si se autoriza, corrige solo errores de compilación. **No conectes a producción ni ejecutes operaciones de cambio sobre servicios.**
