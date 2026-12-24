# Primer inicio con Codex en Windows 11

## 1. Ubicación recomendada

Guarda el proyecto completo en `C:\Proyectos\FLIR-Service-Manager\`. No lo copies dentro de `C:\Program Files`, ni en la carpeta de instalación de Codex. `AGENTS.md` y `REGLAS_DEL_PROYECTO.md` deben quedar en la **raíz** de `FLIR-Service-Manager`.

Si descargaste un ZIP, extráelo en `C:\Proyectos`. La ruta debe ser exactamente:

```text
C:\Proyectos\FLIR-Service-Manager\AGENTS.md
C:\Proyectos\FLIR-Service-Manager\REGLAS_DEL_PROYECTO.md
C:\Proyectos\FLIR-Service-Manager\src\FLIRServiceManager\FLIRServiceManager.csproj
```

Evita duplicar carpetas como `C:\Proyectos\FLIR-Service-Manager\FLIR-Service-Manager\`.

## 2. Abrir en Codex

- **Codex CLI:** abre PowerShell en Windows 11 y ejecuta:

```powershell
cd C:\Proyectos\FLIR-Service-Manager
codex
```

- **Aplicación Codex de escritorio:** abre/agrega el proyecto seleccionando la carpeta `C:\Proyectos\FLIR-Service-Manager` (la raíz, no `src`).
- **Extensión para Visual Studio Code:** utiliza `File > Open Folder` y selecciona la misma carpeta raíz, luego abre Codex.

Codex detecta `AGENTS.md` como instrucciones de repositorio. `REGLAS_DEL_PROYECTO.md` contiene las reglas completas.

## 3. Primer mensaje que puedes enviar a Codex

```text
Lee primero AGENTS.md y REGLAS_DEL_PROYECTO.md. Después lee README.md,
docs/ARQUITECTURA.md, docs/FASES.md y tests/PRUEBAS_MANUALES.md.
No modifiques todavía la lógica del proyecto ni te conectes a servidores.
Comprueba que tengo .NET 10 SDK instalado, revisa el archivo .csproj y
la estructura WPF, y ejecuta una compilación local de prueba.
Muéstrame los errores, si los hay, y propón el siguiente paso antes de
hacer cambios. Conserva la Fase 1 de solo lectura.
```

## 4. Comprobar SDK y compilar

Desde la raíz del proyecto en PowerShell:

```powershell
dotnet --info
dotnet build .\src\FLIRServiceManager\FLIRServiceManager.csproj -c Debug
```

Si hay errores, pide a Codex que los investigue. Para generar después el ejecutable autocontenido:

```powershell
.\build.cmd
```

Salida prevista: `publish\win-x64\FLIR-Service-Manager.exe`. No se incluye un EXE precompilado en el ZIP.

## 5. Antes de probar servidores remotos

Valida primero **solo lectura en la máquina local**. WinRM requiere configuración de acceso en cada host y políticas adecuadas; esa configuración no debe automatizarse sin autorización. La Fase 1 no puede iniciar, detener o reiniciar servicios.
