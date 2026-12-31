---
name: "FLIR Service Manager — Enterprise Desktop Design System"
description: "Sistema de diseño empresarial nativo para Windows 11 y Windows Server (WPF/XAML), enfocado en observabilidad, administración de servicios FLIR Latitude 9.2 y diagnóstico WinRM HTTPS."
---

## Overview

**FLIR Service Manager** es una consola administrativa nativa de escritorio para Windows 11 y Windows Server (implementada en C# .NET 10, WPF y MVVM). Su estética **Enterprise Premium** fusiona la claridad geométrica de Windows 11 Fluent Design, la densidad estructurada de Microsoft Azure Portal y la precisión operativa de Windows Admin Center.

El sistema prioriza el **modo oscuro como entorno principal** sobre superficies gris grafito profundas para reducir la fatiga visual durante jornadas prolongadas de monitoreo, acompañado de un **modo claro completo** de alto contraste para entornos de oficina iluminados. Transmite seguridad, confiabilidad, control y rapidez: cada estado crítico (servicios caídos, errores de certificado X.509 o fallos WinRM) destaca de inmediato mediante señales semánticas claras, sin depender únicamente del color y sin decoraciones superfluas.

## Colors

La paleta se construye sobre superficies **gris grafito** neutras para evitar halos luminosos y maximizar la legibilidad de tablas densas, combinadas con acentos **azul Windows** (`primary`) y **cian operativo** (`secondary`). Los colores semánticos (`success`, `warning`, `error`, `info`, `unknown`) están reservados estrictamente para estados de infraestructura, certificados y servicios.

- **Primary (Azul Enterprise):** Acciones principales, foco de navegación activa y controles de confirmación.
- **Secondary (Cian Operativo):** Indicadores de conectividad WinRM HTTPS, progreso de validación y acentos técnicos.
- **Success / Warning / Error / Unknown:** Verde para servicios en ejecución y validaciones exitosas; amarillo ámbar para advertencias y servicios detenidos normalmente; rojo para errores confirmados (Error 1053, certificados vencidos); gris neutro para estados desconocidos o sin conexión.

```yaml
colors:
  light:
    primary: "#005FAA"
    on-primary: "#FFFFFF"
    primary-container: "#0078D4"
    on-primary-container: "#FFFFFF"
    secondary: "#00677D"
    on-secondary: "#FFFFFF"
    secondary-container: "#B3EBFF"
    on-secondary-container: "#004E5F"
    tertiary: "#5B5D78"
    on-tertiary: "#FFFFFF"
    tertiary-container: "#DCDDFE"
    on-tertiary-container: "#3D3F58"
    error: "#B6252F"
    on-error: "#FFFFFF"
    error-container: "#FFDAD8"
    on-error-container: "#7A0010"
    background: "#F5F7FA"
    on-background: "#1B2026"
    surface: "#F5F7FA"
    surface-dim: "#DCE2EC"
    surface-bright: "#FFFFFF"
    surface-container-lowest: "#FFFFFF"
    surface-container-low: "#EFF2F7"
    surface-container: "#E6EAF2"
    surface-container-high: "#DDE2EC"
    surface-container-highest: "#D4DBE7"
    on-surface: "#1B2026"
    surface-variant: "#DDE2EC"
    on-surface-variant: "#4B525C"
    outline: "#6E7580"
    outline-variant: "#C2C8D2"
    inverse-surface: "#161A1F"
    inverse-on-surface: "#E0E6F0"
    inverse-primary: "#A3C9FF"
    shadow: "#000000"
    scrim: "#000000"
    success: "#006C49"
    on-success: "#FFFFFF"
    success-container: "#D1FAE5"
    on-success-container: "#003824"
    warning: "#855300"
    on-warning: "#FFFFFF"
    warning-container: "#FEF3C7"
    on-warning-container: "#472A00"
    info: "#00668A"
    on-info: "#FFFFFF"
    info-container: "#E0F2FE"
    on-info-container: "#00354A"
    unknown: "#525866"
    on-unknown: "#FFFFFF"
    unknown-container: "#E5E7EB"
    on-unknown-container: "#1F2937"
  dark:
    primary: "#60A5FA"
    on-primary: "#002B4D"
    primary-container: "#0078D4"
    on-primary-container: "#FFFFFF"
    secondary: "#22D3EE"
    on-secondary: "#002C37"
    secondary-container: "#004150"
    on-secondary-container: "#67E8F9"
    tertiary: "#C4C6E7"
    on-tertiary: "#2B2D42"
    tertiary-container: "#3D3F58"
    on-tertiary-container: "#E2E3FF"
    error: "#F87171"
    on-error: "#490008"
    error-container: "#7F1D1D"
    on-error-container: "#FECACA"
    background: "#0F1115"
    on-background: "#E6EAF0"
    surface: "#0F1115"
    surface-dim: "#0B0D10"
    surface-bright: "#262B33"
    surface-container-lowest: "#090B0E"
    surface-container-low: "#14171C"
    surface-container: "#1A1E24"
    surface-container-high: "#22272F"
    surface-container-highest: "#2A303A"
    on-surface: "#E6EAF0"
    surface-variant: "#22272F"
    on-surface-variant: "#9CA3AF"
    outline: "#6B7280"
    outline-variant: "#2E343E"
    inverse-surface: "#F5F7FA"
    inverse-on-surface: "#1B2026"
    inverse-primary: "#005FAA"
    shadow: "#000000"
    scrim: "#000000"
    success: "#34D399"
    on-success: "#003824"
    success-container: "#064E3B"
    on-success-container: "#A7F3D0"
    warning: "#FBBF24"
    on-warning: "#451A03"
    warning-container: "#78350F"
    on-warning-container: "#FDE68A"
    info: "#38BDF8"
    on-info: "#00354A"
    info-container: "#0C4A6E"
    on-info-container: "#BAE6FD"
    unknown: "#9CA3AF"
    on-unknown: "#111827"
    unknown-container: "#2D333B"
    on-unknown-container: "#D1D5DB"
```

## Typography

Para la implementación nativa en WPF se especifica **Segoe UI Variable**; en el prototipo HTML interactivo se utiliza **Alata** para encabezados geométricos, **Instrument Sans** para lectura funcional y controles densos, y **Red Hat Mono** para direcciones IPv4, puertos TCP (`5986`), huellas digitales de certificados (`Thumbprint`), códigos de evento (`1053`) y cifras tabulares (`tabular-nums`).

```yaml
typography:
  display-lg:
    fontFamily: "Alata"
    fontSize: 36px
    fontWeight: 400
    lineHeight: 44px
    letterSpacing: -0.5px
  display-lg-mobile:
    fontFamily: "Alata"
    fontSize: 28px
    fontWeight: 400
    lineHeight: 34px
    letterSpacing: -0.25px
  headline-lg:
    fontFamily: "Alata"
    fontSize: 24px
    fontWeight: 400
    lineHeight: 32px
    letterSpacing: -0.25px
  headline-md:
    fontFamily: "Alata"
    fontSize: 20px
    fontWeight: 400
    lineHeight: 28px
    letterSpacing: 0px
  title-lg:
    fontFamily: "Instrument Sans"
    fontSize: 18px
    fontWeight: 600
    lineHeight: 24px
    letterSpacing: 0px
  title-md:
    fontFamily: "Instrument Sans"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0px
  body-md:
    fontFamily: "Instrument Sans"
    fontSize: 14px
    fontWeight: 400
    lineHeight: 20px
    letterSpacing: 0px
  body-sm:
    fontFamily: "Instrument Sans"
    fontSize: 13px
    fontWeight: 400
    lineHeight: 18px
    letterSpacing: 0px
  label-lg:
    fontFamily: "Instrument Sans"
    fontSize: 14px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0.1px
  label-md:
    fontFamily: "Instrument Sans"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 16px
    letterSpacing: 0.2px
  label-sm:
    fontFamily: "Instrument Sans"
    fontSize: 11px
    fontWeight: 600
    lineHeight: 14px
    letterSpacing: 0.3px
  mono-md:
    fontFamily: "Red Hat Mono"
    fontSize: 13px
    fontWeight: 500
    lineHeight: 18px
    letterSpacing: 0px
  mono-sm:
    fontFamily: "Red Hat Mono"
    fontSize: 12px
    fontWeight: 500
    lineHeight: 16px
    letterSpacing: 0px
```

## Layout & Spacing

Diseñado para una ventana de escritorio inicial de **1440 × 900** (adaptable desde **1280 × 720** hasta pantallas **4K**). La estructura sigue una retícula fluida de **12 columnas** con una barra lateral fija de navegación (`240px`), barra superior contextual (`56px`), área principal de trabajo con relleno de `24px` y una barra inferior de conectividad (`28px`). Escala estricta basada en múltiplos de `4px`.

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 12px
  gutter-lg: 16px
  gutter-xl: 24px
  section: 32px
  page-margin: 24px
```

## Elevation & Depth

Jerarquía basada en **capas tonales** (`surface` → `surface-container-low` → `surface-container` → `surface-container-high`) combinadas con **bordes sutiles de 1px** (`outline-variant`). No se utilizan efectos neón ni desenfoques excesivos (`backdrop-blur`) que resten nitidez en pantallas de escritorio o dificulten la traducción directa a `Border` y `DropShadowEffect` en WPF XAML.

## Shapes

Esquinas redondeadas inspiradas en **Windows 11 Fluent Design**: firmes, técnicas y limpias, evitando formas excesivamente redondeadas en tarjetas de datos o botones de acción.

```yaml
rounded:
  sm: 4px
  DEFAULT: 6px
  md: 8px
  lg: 12px
  xl: 16px
  full: 9999px
```

## Motion & Micro-interaction

Transiciones rápidas y discretas para mantener la sensación de software nativo de respuesta inmediata. Solo se animan `transform`, `opacity` y `color`. Se respeta `prefers-reduced-motion`.

```yaml
motion:
  state-change:
    duration: 100ms
    delay: 0ms
    timingFunction: ease-out
  surface-enter:
    duration: 180ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  surface-exit:
    duration: 120ms
    delay: 0ms
    timingFunction: cubic-bezier(0.3, 0, 1, 1)
```

## Voice & Content Strategy

Toda la interfaz se redacta en **español de México**, con un tono técnico, directo, confiable y sin adornos promocionales.

- **Capitalización:** Tipo oración (*Sentence case*) en títulos, botones, pestañas y etiquetas.
- **Acciones:** Verbos en infinitivo claros y orientados al resultado ("Probar conexión WinRM", "Ejecutar diagnóstico de solo lectura", "Finalizar configuración").
- **Fase 1 (Solo lectura):** Las acciones destructivas o de control remoto de servicios (`Iniciar`, `Detener`, `Reiniciar`) se muestran claramente deshabilitadas con la leyenda explícita: *"Disponible en una fase posterior"*.
- **Datos numéricos y técnicos:** Uso obligatorio de `tabular-nums` y tipografía monoespaciada para direcciones IPv4, puertos, marcas de tiempo y códigos de error.

## Components

Component implementations live as individual HTML sticker sheet files in
`components/`. Each file contains the canonical, styled HTML components with
`<!-- COMPONENT: name -->` comment markers. Read each file before use.

- **Badge** → `@components/badge.html` — `badge-numeric`, `badge-dot`
- **Button** → `@components/button.html` — `button-primary`, `button-icon`, `button-with-icon`
- **Card** → `@components/card.html` — `card-elevated`, `card-action`, `card-interactive`, `card-interactive-2`
- **Input Field** → `@components/input-field.html` — `input-field-text`, `input-field-icon`
- **Stepper** → `@components/stepper.html` — `stepper-standard`, `stepper-invalid`
- **Table** → `@components/table.html` — `table-standard`, `table-interactive`, `table-selectable`
- **Typography** → `@components/typography.html` — `typography-display`, `typography-body`, `typography-label`

## Consola de escritorio vigente · FLIR Service Manager 0.6.0

Esta sección y la especificación integrada a continuación prevalecen para las vistas WPF. Las referencias HTML, la paleta anterior y las fases históricas se conservan como antecedentes. En Windows este archivo existente docs/design.md es el DESIGN.md canónico. El cliente usa WPF con eventos en C# y enlaces de datos sobre .NET 10 x64. El escritorio nativo usa WindowsFormsHost. Las reglas de 32 a 36 unidades para controles compactos corresponden a FLIR. El portal y sus asistentes conservan sus propias medidas.

### UI-0 · Matriz de paridad

Las filas sin ruta corresponden a MainWindow.xaml y MainWindow.xaml.cs. La prueba de paridad compara identificadores, cantidad y enlaces de eventos con la base previa a UI-1. Las operaciones reales quedan fuera del ensayo visual.

| Control de origen y símbolo | Alcance y habilitación | Destino | Prueba segura |
|---|---|---|---|
| StartupWizardWindow · Mode_Changed, OpenSavedServers_Click, DownloadTemplate_Click, ImportServers_Click, AddVm_Click, RemoveVm_Click, Finish_Click, Cancel_Click | Modalidad y validación del asistente al inicio | Asistente existente | Renderizado e inspección de cierre y cancelación |
| ExportServersButton · ExportServers_Click | Inventario remoto completo, incluso con grupo activo | Archivo | Comparar alcance y CSV ficticio |
| LightBox · ToggleTheme | Sesión actual, oscuro inicial | Ver y asistente | Alternar paleta sin persistencia |
| ServersNav · Servers_Click, DashboardNav · Dashboard_Click | Vista principal y panel general, guardas originales | Ver y navegación | Alternar sin consultas |
| OverviewButton · Overview_Click | Grupo visible desde Servicios o inventario desde Panel. Bloqueado durante consultas y cambios | Barra contextual | Inspección de alcance y diálogo |
| OperationalDashboard · OpenOverview, OpenMode | OverviewRequested y ModeRequested enlazados al crear la ventana | Panel | Inspección de suscripciones |
| ChangeModeButton_Click | Valida la salida con sesiones activas y respeta cancelación | Barra contextual | Inspección del flujo y retorno |
| ManageCredentials_Click · CredentialProfilesWindow | Almacén del usuario, sin consulta activa. Nuevo, guardar, eliminar y cancelar según validación original | Administración y diálogo | Renderizado sin escritura |
| ConnectionProfilePanel · ManageConnectionProfiles_Click, ConnectionScope_Changed | Solo remoto. Usa el estado de HostsListBox | Administración y explorador | Pruebas de grupos y filtro |
| ConnectionProfilesWindow · New_Click, SavedProfile_Changed, Save_Click, Remove_Click, Close_Click | Identificadores del grupo y miembros existentes | Diálogo | Persistencia con datos de prueba |
| HostsListBox · HostsListBox_SelectionChanged, doble clic Servers_Click | Misma colección filtrada y selección estable | Explorador | Recorrido A/B/A sin red |
| VmHostAddPanel · AddHostButton_Click, RemoveVmButton · RemoveHostButton_Click | Remoto, validación y confirmación originales | Explorador, acciones separadas | Inspección sin altas ni bajas reales |
| HostTabs · OpenRemoteDesktop_Click | Destino de la plantilla por DataContext. Solo remoto | RDP en cada pestaña | Inspección de autorización y alcance |
| RemoteDesktopWorkspace · Minimize_Click, Disconnect_Click, SessionTabs_Changed, ViewportChanged | Sesiones existentes, control nativo y redimensionamiento | Espacio RDP independiente | Revisar enlaces sin conectar |
| CredentialProfileBox · ProfileChanged, UsernameBox_TextChanged, TimeoutBox | Perfil por equipo, datos manuales y límite compartido de ventana. Asociación con confirmación | Propiedades | Perfil ausente y revisión de cancelación |
| VerifyCertificateButton · VerifyCertificateButton_Click | Manual, remoto, destino disponible | Barra y diagnóstico | Sin invocación al navegar |
| RefreshButton · RefreshButton_Click | Selección activa sin operación en curso | Acción principal de Servicios | Sin consultas al cambiar vista |
| RunningOnlyBox y FilterBox · FilterBox_SelectionChanged, SearchBox_TextChanged | Filtros de la ventana y recuentos de ApplyFilter | Línea de filtros | Combinaciones locales |
| ServicesGrid · ServicesGrid_SelectionChanged | Fila actual, columnas originales | Tabla y pie | Inspección de columnas y selección |
| UpdateActionBox · ApplyUpdateAction_Click | Servicio seleccionado, ligado a RefreshButton y confirmación con destino | Barra visible bajo la tabla y menú contextual por fila | Comparación de opciones y controlador sin ejecutar |
| LoadingBar, StatusText, TlsStatusText, WinRmStatusText, CertificateDetailsPanel | Resultado actual del contexto activo | Actividad, diagnóstico y estado | Estado inicial desconocido y mensajes |
| ServiceOverviewWindow · FilterChanged, HostSelectionChanged, Refresh_Click, AssignGroup_Click | Selección y alcance recibidos, validaciones del consolidado | Diálogo existente | Inspección de eventos sin operaciones reales |


# FLIR Service Manager · Diseño de la interfaz de escritorio

Especificación para integrar en DESIGN.md. Registrar allí la versión del proyecto revisada, el framework detectado y las excepciones comprobadas. Este documento regula exclusivamente la presentación. Las fases UI son independientes de las fases funcionales de TIM.

## 1. Estructura y alcance

El operador debe identificar el destino activo, encontrar la acción y leer el resultado sin cambiar de contexto. Respetar las etiquetas y el idioma actuales. Inspirarse en la organización de Royal TS sin copiar su identidad gráfica. Mantener el nombre y la marca actuales.

| Zona | Contenido y comportamiento |
|---|---|
| Menú superior | Archivo para exportación, Ver para paneles y tema, Administración para grupos y credenciales. Omitir menús vacíos. |
| Barra contextual | Acciones existentes del destino activo. Agrupar por alcance y separar con espacio. Mantener texto en acciones frecuentes y sensibles. |
| Explorador izquierdo | Grupos y equipos, con nombre e IP. Usar el modelo real. Si solo hay un filtro de grupo, conservarlo sobre la lista. Mostrar árbol solo cuando represente fielmente las relaciones existentes. |
| Pestañas principales | Una por equipo ya abierto en la modalidad actual. Etiqueta de equipo y marca de selección. Mantener orden y ciclo de vida existentes. |
| Centro | Cabecera breve de destino, navegación de vistas, filtros y tabla flexible. |
| Propiedades | Panel derecho bajo demanda para ajustes ya editables. Reutilizar diálogos existentes si tienen su propio ciclo de validación o guardado. |
| Actividad | Franja inferior para resultados, progreso y errores existentes. Conservar los avisos modales y confirmaciones originales. |
| Estado | Modalidad, destino y últimos estados disponibles. Evitar repetir mensajes largos. |

Pestañas principales responden a «¿en qué equipo estoy?». La navegación interna responde a «¿qué quiero revisar?». Ejemplo con Huasca activo y Zempoala abierto en segundo plano. Mostrar el nombre de Huasca, su IP y HTTPS/5986 tomados del modelo. En Servicios, dejar junto a la tabla Actualizar servicios, los filtros y las acciones que ya admita el servicio seleccionado. Abrir Propiedades solo cuando se necesite cambiar el perfil o el límite. Conservar la visibilidad de los requisitos de autorización.

## 2. Mapa de controles por verificar en el código

| Elemento visible | Destino de diseño | Condición de paridad |
|---|---|---|
| Ver panel, Ver resumen | Inicio o vista Resumen según su alcance real | Si abren contenidos diferentes, conservar ambos accesos diferenciados. |
| Cambiar modalidad | Selector o comando de modalidad junto al destino | Mantener el flujo local/remoto, sus pasos y validaciones. |
| Tema claro | Ver → Tema claro | Mantener ambos temas, su valor inicial y persistencia actual. |
| Grupo de servidores, equipos registrados | Explorador | Mantener filtro, orden, selección e IP. |
| Agregar servidor, editar grupos, quitar servidor | Cabecera del explorador y menú contextual | Conservar formularios, selección y confirmaciones. Separar Quitar. |
| Exportar servidores, gestionar credenciales | Archivo y Administración | Conservar alcance, formatos y diálogo original. |
| Pestañas y RDP | Pestañas de equipo y comando de conexión | Mover RDP a la barra únicamente si mantiene el destino y el acceso directo por equipo. En otro caso conservar un botón compacto por pestaña. |
| Perfil, límite en segundos y ayuda | Propiedades de conexión | Mantener alcance real, enlaces, edición, validaciones y momento de aplicación. Identificar si son globales. |
| Verificar certificado HTTPS | Diagnóstico o sección de conexión | Conservar disparo manual y resultado. No verificar por navegar. |
| TLS y WinRM | Estado compacto, con detalle en Diagnóstico | Diferenciar pendiente, consultado y error. Nunca inferir éxito. |
| Ver servicios, Actualizar servicios | Vista Servicios y comando destacado | Mantener la consulta bajo su disparador original. |
| Visibles, en ejecución, detenidos | Línea de recuento encima de la tabla | Conservar cálculo y guion cuando se desconoce. Sin filtros nuevos. |
| Grupo FLIR + Windows Update, Buscar servicio, Solo en ejecución | Una línea de filtros sobre la tabla | Conservar opciones, alcance y combinación de criterios. |
| Administrar Windows Update | Vista secundaria si el contenido es independiente, o sección desplegable propia | Conservar el servicio en los resultados existentes y respetar los permisos. |
| Tabla y acciones de servicio | Centro y barra contextual de la tabla | Conservar columnas, selección, ordenación y acciones existentes. |
| Estado de selección, ayuda, leyenda y errores | Pie de tabla, estado y actividad | Mantener los mensajes accesibles y el significado actual de cada color. |

Si hay otras funciones en el código, añadirlas al mapa. Si falta una, omitir su control. No crear pantallas vacías ni duplicar vistas con efectos al cargarse.

## 3. Pestañas, contexto y resultados

- Mantener una única fuente de verdad para el destino. Usar la identidad estable actual del equipo, nunca el texto, índice o IP como sustituto improvisado.
- Al cambiar de pestaña, el título, la selección, los comandos y los resultados deben corresponder al mismo destino. No conectar, consultar, validar certificados ni lanzar RDP por un cambio puramente visual.
- Mantener los filtros globales como globales y los individuales como individuales. Conservar desplazamiento y foco cuando el framework lo permita sin alterar selección ni disparar eventos de negocio.
- Si una respuesta tardía de A puede aparecer en B, documentar el riesgo y mantener la presentación segura anterior en esa parte. No rediseñar el transporte ni modificar la concurrencia en este trabajo.
- Respetar el comportamiento de cierre. No agregar botones de cierre, reconexión, división de vista o sesiones nuevas si no existen.
- Clic derecho y menú de más opciones reutilizan el mismo comando, destino y regla de habilitación. Evitar acciones sobre una fila distinta. Proporcionar acceso visible y por teclado. No añadir atajos operativos.
- Al inicio sin consulta, mostrar la instrucción existente para actualizar. Distinguir consulta vacía, filtro sin coincidencias, fallo y carga solo si el modelo ya expone esos estados. No mostrar «0» cuando el dato es desconocido.
- El panel de actividad presenta únicamente información ya producida. Si solo hay un mensaje actual, mostrarlo sin inventar historial, registro, marcas de tiempo ni auditoría. Nunca exponer secretos.

## 4. Sistema visual

Estilo de consola de escritorio compacta. Superficies planas, separadores de 1 unidad lógica, bordes discretos y un acento azul. Evitar paneles dentro de paneles, tarjetas decorativas, sombras fuertes, degradados e iconos multicolor. Centralizar recursos y reutilizar los temas actuales.

| Recurso semántico | Oscuro | Claro |
|---|---|---|
| Fondo | #111418 | #F4F6F8 |
| Explorador | #181C22 | #F0F3F6 |
| Superficie | #1D222A | #FFFFFF |
| Puntero encima | #272E38 | #E8EEF4 |
| Separador decorativo | #303844 | #D6DDE5 |
| Texto | #F1F5F9 | #17212D |
| Texto secundario | #A2ADBD | #475569 |
| Acento y foco | #38BDF8 | #075985 |
| Texto sobre acento | #082032 | #FFFFFF |
| Selección | #173C52 | #D9EEFC |
| Correcto | #4ADE80 | #166534 |
| Advertencia | #FBBF24 | #854D0E |
| Error | #F87171 | #B91C1C |
| Desconocido | #94A3B8 | #475569 |

Usar el color de estado junto con un símbolo y texto. Conservar las categorías reales del proyecto, incluso si agrupan detenido y transición. No reinterpretar la salud de un servicio. Respetar alto contraste del sistema. Verificar contraste de texto normal de al menos 4.5 a 1 y de indicadores esenciales y foco de al menos 3 a 1. Los separadores decorativos no sirven como único indicador de un campo.

| Componente | Medida inicial en unidades lógicas a 96 DPI |
|---|---|
| Texto de interfaz | Segoe UI Variable o Segoe UI, 13–14, encabezados 16–20 semibold |
| Datos técnicos | Cascadia Mono o Consolas para PID y fragmentos técnicos |
| Espaciado | 4, 8, 12, 16, 24. Radio 4–6 |
| Menú, herramientas, pestañas, estado | 32, 44, 36, 26 de alto |
| Explorador | 280 de ancho inicial, ajustable donde sea viable |
| Propiedades | 320–380, cerrado inicialmente |
| Actividad | 180–250 expandido, compacto en reposo |
| Filas, botones y campos | 32–36 de alto, ampliables según fuente y escala |

Adaptar a las unidades del framework. Evitar tamaños fijos que corten texto. El centro debe crecer primero. Con paneles plegados, aspirar a que la tabla ocupe al menos el 65 % de la altura del área central en 1920 × 1080. En ventanas pequeñas compactar etiquetas secundarias y mover acciones de baja frecuencia al menú de desbordamiento. Mantener visible el destino y accesible cada acción. Permitir desplazamiento horizontal de columnas cuando sea necesario.

### Botones y controles

- Primario con relleno de acento y texto contrastante. Uno por contexto, por ejemplo Actualizar servicios.
- Secundario plano, icono y texto. Borde discreto solo si facilita reconocer el control.
- Icono solo para acciones familiares de espacio reducido, con ayuda emergente y nombre accesible.
- Acciones sensibles con texto explícito y separación visual. Reservar rojo para error o riesgo. Mantener todas las confirmaciones.
- Definir normal, puntero encima, presionado, seleccionado, foco visible y deshabilitado. Respetar las condiciones de habilitación existentes.
- Pestaña activa con superficie seleccionada, subrayado de 2 unidades y texto destacado. Foco distinguible de selección. Encabezado de tabla discreto, filas compactas y alineación numérica para PID.
- Orden de tabulación coherente. Al cerrar un panel devolver el foco al control que lo abrió. Sin animaciones que retrasen la interacción.

## 5. Iconografía vectorial

Familia principal Lucide, estilo lineal monocromático. Davi Icons queda como alternativa puntual para un objeto especializado sin equivalente, solo si las reglas del repositorio permiten su uso y la fuente y licencia están verificadas. No mezclar dos familias para una misma acción.

Usar SVG local con viewBox 0 0 24 24, trazo 2, extremos y uniones redondos, relleno vacío salvo detalles originales. Tamaños 16 para árbol y tabla, 18 para menús y 20 para herramientas. Resolver currentColor mediante el recurso de primer plano del tema si el motor no lo interpreta. Respetar la proporción y el escalado. Evitar filtros, scripts, fuentes de iconos, recursos externos y red en ejecución.

| Uso | Identificador Lucide sugerido |
|---|---|
| Grupo y equipo | folder, server |
| Nuevo y editar | plus, pencil |
| Buscar y actualizar | search, refresh-cw |
| RDP y credencial | monitor, key-round |
| Propiedades y diagnóstico | settings-2, activity |
| Certificado | shield-check |
| Servicios y Windows Update | settings, download |
| Iniciar, detener, reiniciar | play, square, rotate-cw |
| Error y más acciones | circle-alert, ellipsis |

Verificar nombres en la versión elegida. Registrar origen, versión o commit, licencia y avisos aplicables. Fuentes candidatas [Lucide](https://github.com/lucide-icons/lucide) y [Davi Icons](https://github.com/2hjaito/davi-icons). Reutilizar el renderizador aprobado del proyecto. Si no admite SVG, convertir en compilación o preparación a geometrías vectoriales nativas cuando sea viable, comprobar fidelidad y conservar la fuente. Si no hay vía compatible sin dependencias nuevas, mantener texto o iconos actuales y registrar la limitación. No instalar un framework nuevo para dibujar iconos.

## 6. Fases de diseño y aceptación

| Fase | Entrega | Prueba de salida |
|---|---|---|
| UI-0 | Inventario real, línea base y mapa de comandos | Cada control tiene origen, alcance, destino, disparador y evidencia. |
| UI-1 | Recursos de tema, tipografía, botones e iconos piloto | Comprobar un botón, una fila, una pestaña y un icono en ambos temas y escalas. |
| UI-2 | Menús, explorador, barra y estado | Todos los comandos siguen accesibles con el mismo destino y permisos. |
| UI-3 | Pestañas y cabecera de equipo | Alternar A/B/A y revisar modalidad, autorización RDP y aislamiento de resultados. |
| UI-4 | Tabla, filtros y propiedades | Verificar búsqueda combinada, recuentos, columnas, edición y cancelación cuando existan. |
| UI-5 | Windows Update, diagnóstico y actividad | Mismos disparadores, mensajes, confirmaciones y tratamiento de errores. |
| UI-6 | Revisión de paridad y documentación | Compilación, pruebas disponibles, revisión visual y diferencias documentadas. |

Actualizar el estado de cada fase con evidencia real. Distinguir implementado, verificado, pendiente y bloqueado. Usar datos de prueba locales. Comprobar 1366 × 768 y 1920 × 1080, 100 %, 125 % y 150 %, ambos temas y teclado. No ocultar fallos previos ni declarar pruebas que no se ejecutaron.

## 7. Regla de continuidad

Antes de agregar cualquier vista futura, especificar su objeto, alcance, propiedades, acciones y resultados. Ubicarla en la estructura existente, reutilizar los recursos de tema y actualizar el mapa y las pruebas. Los módulos futuros requieren su propia autorización funcional.

## Registro de implementación y comprobaciones de la consola 0.6.0

La referencia previa a UI-0 fue la compilación local 0.6.0. La entrega visual se identifica por la carpeta artifacts/windows-v0.6.0-ui6. La carpeta de trabajo carecía de metadatos Git. Se compararon archivos y enlaces contra una copia local de la base.

| Fase | Implementación | Evidencia local |
|---|---|---|
| UI-0 | Inventario y matriz anterior | Línea base Debug y pruebas seguras |
| UI-1 | App.ApplyTheme, ConsoleTheme.xaml, Lucide.xaml | Construcción de controles y vistas claras y oscuras |
| UI-2 | Archivo, Ver y Administración. Explorador con divisor, grupo real y lista de equipos | Recuento de nombres, eventos y opciones del XAML contra la base |
| UI-3 | Pestañas de equipo, conexión RDP directa y barra contextual | Alternancia A/B/A con inventario temporal, contexto y recuentos |
| UI-4 | Propiedades bajo demanda, filtros, columnas y PID | Datos sintéticos, perfil ausente y manual, consulta combinada y cero coincidencias |
| UI-5 | Acción de Windows Update separada, diagnóstico en Propiedades y últimos resultados al pie | Comparación de los seis valores de acción y controlador. Sin aplicar operaciones |
| UI-6 | Paridad de navegación, distribución adaptable, manual y vistas | Pruebas WPF, modos local y remoto simulados y publicación win-x64 |

### Reutilización y alcance

- Los recursos ConsoleBackground, ConsoleExplorer, ConsoleSurface, ConsoleRaised, ConsoleHover, ConsoleLine, ConsoleBorder, ConsoleText, ConsoleMuted, ConsoleAccent, ConsoleOnAccent, ConsoleConnectedText, ConsoleWarning, ConsoleDanger y ConsoleUnknown se resuelven por tema. Conservar los colores del sistema en alto contraste. ConsoleButton, PrimaryAction, ConsoleCombo, ConsolePassword, CellLabel y Glyph concentran la apariencia. Los campos principales y filas de servicios tienen un mínimo de 32 unidades. Los botones normales tienen un mínimo de 34.
- Los originales locales de Assets/Lucide proceden del conjunto Lucide 0.469.0 ya disponible en EmiCerRemote. Conservar LICENSE con los avisos ISC y MIT de Feather. Views/Lucide.xaml contiene geometrías vectoriales equivalentes para WPF. Glyph escala el trazo y usa el primer plano del control. Reservar Tag para una geometría solo en botones sin valor de negocio. Conservar la marca del producto y los controles nativos de Windows.
- El explorador inicia con 280 unidades y se compacta en ventanas angostas. Agregar está en su cabecera. Quitar permanece separado al pie para conservar selección y confirmación. Los grupos se editan desde Administración. Se evitó duplicar acciones mediante un menú contextual con destino ambiguo. Ver panel conserva el tablero y Ver resumen abre el consolidado.
- El panel derecho de 328 unidades se abre con Propiedades. La espera y los filtros corresponden a la ventana. La asociación de perfil corresponde al equipo. Los estados completos se consultan en Diagnóstico. La barra inferior y los resultados muestran información actual. El botón RDP conserva el contexto del elemento de cada pestaña.
- En ventanas pequeñas las acciones pasan al siguiente renglón. Las columnas y el área de trabajo admiten desplazamiento cuando se supera el espacio disponible. En 1920 × 1080 al 100 % la prueba exige que la tabla ocupe al menos 65 % de la altura de Servicios con paneles cerrados.

### Verificación reproducible

Desde la raíz, dotnet build src/FLIRServiceManager -c Debug --no-restore compila la aplicación. dotnet run --project tests/InventoryChecks -c Release --no-restore prueba inventario, CSV, grupos y reglas TLS. dotnet run --project tests/DesktopChecks -c Debug --no-restore crea vistas en un directorio temporal y comprueba la presentación. Ejecutados tras cada fase. El banco de pruebas se amplió progresivamente. No usar la opción de lectura local durante una revisión visual.

Se generaron vistas de 1366 × 768 y 1920 × 1080 a 100, 125 y 150 % en ambos temas mediante RenderTargetBitmap. Se midió el contraste de los tokens sobre ConsoleSurface. El mínimo de texto principal, secundario y avisos fue 5.78 a 1 en oscuro y 6.47 a 1 en claro. ConsoleBorder superó 4 a 1 en ambos. Es una medición de la paleta, no una certificación de accesibilidad.

Pruebas pendientes en estación aislada incluyen DPI físico y cambio de monitor, alto contraste real, navegación completa con teclado y lector de pantalla, ventanas emergentes, cancelación de diálogos y respuestas tardías. Los enlaces operativos, la autorización y la cancelación se revisaron estáticamente. No se invocaron servicios, RDP, certificados, autenticación remota ni cambios de Windows Update en las fases visuales. No se adelantaron funciones de TIM.

[Vistas de laboratorio en tema oscuro](ui-6/consola-oscuro-1366-100.png) · [Propiedades en tema claro](ui-6/manual-claro.png) · [Escala de 125 %](ui-6/consola-claro-1920-125.png) · [Escala de 150 %](ui-6/consola-oscuro-1366-150.png)



## v0.6.1 · Apertura de la consola

Mantener el selector visible durante la construcción inicial. Ajustar la ventana al monitor antes de maximizar una sola vez. Junto a **Aplicar a servicio** se omite la etiqueta redundante. Conservar el destino en la fila, confirmación, resultados y bitácora. Cada mejora publicada incrementa la versión del proyecto y usa su propia carpeta windows-v0.6.1, windows-v0.6.2 y así sucesivamente. Conservar las entregas anteriores.


## UI-V1.0 y UI-V1.1 · FLIR Service Manager 0.6.4

- 0.6.2 · UI-V1.0. Recursos WPF compartidos, tipografía local con alternativas, colores semánticos y geometrías Lucide. Referencias HTML y PNG en docs/ui-v1.
- 0.6.3 · UI-V1.1. Selector con tres modalidades, formulario contextual, filtros por grupo y municipio, tabla de inventario y acciones inferiores.
- 0.6.4 · Navegación solicitada. Panel plegable, árbol de equipos y accesos, barra superior con iconos para sesiones RDP conectadas. Conserva el inventario, las lecturas, las acciones de servicio y las confirmaciones. WinRM se consulta a petición. SSH y SFTP siguen fuera del cliente actual.

### Navegación · Pestaña con icono

Mantener el árbol grupo → equipo e IPv4 → accesos. Separar la selección del equipo de la apertura del escritorio. Mostrar el control de recuperación del panel fuera del propio panel. Usar icono Lucide local, etiqueta de destino y texto de estado además del verde. Reservar el alto de la franja RDP incluyendo desplazamiento horizontal. Colapsar cuando no haya sesiones conectadas.

En el selector usar ModeCard, encabezados HeadingFont, texto BodyFont y direcciones TechnicalFont. Resolver fuentes con alternativas de Windows. Usar ConsoleSurface, ConsoleExplorer y ConsoleAccent según el tema. Conservar las acciones de salida y guardado visibles y los textos largos consultables. Los prototipos son referencias visuales, sin descargas externas ni datos de muestra en producción.

## 0.6.5 · UI-V1.2 · Vista Servicios

La barra superior conserva los comandos existentes. El encabezado identifica el equipo y reúne los contadores. El filtro de grupo, la búsqueda, Solo en ejecución, el selector de acción y Aplicar a servicio comparten una barra antes de la tabla. Propiedades comienza debajo de los filtros. Los resultados largos admiten desplazamiento.

Referencia en ui-v1/screen-inicio.png. ServiceCount agrupa etiqueta y valor con los colores del tema. ServiceBar utiliza WrapPanel y mantiene el selector y la acción juntos cuando caben, con 8 unidades de separación y 32 de alto. Al reducir el ancho se redistribuyen los controles antes de recortar etiquetas. Conservar el árbol y las pestañas solo para sesiones activas conforme a AC-29.

## 0.6.6 · UI-V1.3 · Barra superior de herramientas

La barra agrupa los comandos de Estructura, Conexión, Servicios, Seguridad y Vista. Los grupos se redistribuyen completos según el ancho y se muestran según modalidad, vista y selección. Se mantienen los menús y el árbol de conexiones.

Referencia en ui-v1/code-inicio.html y ui-v1/screen-inicio.png. CommandRibbon usa WrapPanel. El estilo RibbonSection conserva el título inferior, separador y comandos de cada grupo en la misma fila. Usar iconos Lucide locales, colores semánticos, foco por teclado y una acción principal de consulta. Conservar la barra de sesiones exclusivamente para conexiones activas. A escalas grandes permitir desplazamiento vertical.

## 0.6.7 · UI-V1.4 · Explorador lateral

El árbol remoto permite buscar por nombre, IPv4, grupo o municipio dentro del perfil elegido. Muestra el número de coincidencias, recuentos por grupo y el estado RDP confirmado tanto con el equipo plegado como desplegado.

Referencia en ui-v1/code-inicio.html y ui-v1/screen-inicio.png. Mantener el contador junto a Navegación, icono de búsqueda Lucide local, limpieza accesible, guía vertical de grupo, selección con borde de acento e IPv4 en TechnicalFont. Mostrar el estado RDP con texto y color una sola vez por equipo en el árbol. Si no hay resultados, ofrecer orientación y retirar el énfasis de acciones deshabilitadas.

## 0.6.8 · UI-V1.5 · Tabla de servicios

La tabla agrupa las filas por FLIR, Windows Update y Otros según los filtros activos. Cada encabezado presenta el total de la categoría y separa los servicios en ejecución, detenidos y en otros estados. El color acompaña al texto de estado y al diagnóstico.

Referencias en ui-v1/code-inicio.html y ui-v1/screen-inicio.png. El estilo ServiceCategory usa un expansor WPF con título de acento, recuento y resumen alineado a la derecha. Mantener 32 unidades mínimas por fila, nombre interno y PID en TechnicalFont, texto nativo de estado y diagnóstico independiente. Usar ConsoleConnectedText, ConsoleWarning y ConsoleDanger con los indicadores existentes. El total refleja el filtro, incluso con categorías plegadas.

## 0.6.9 · UI-V1.6 · Propiedades y estado de conexión

Propiedades mantiene visibles el nombre, la dirección y el puerto del destino. Acceso reúne perfil, autenticación manual, gestión de credenciales y espera global. Diagnóstico separa la identidad TLS de la autenticación WinRM. La barra inferior muestra el destino, ambos estados y el número de sesiones RDP conectadas.

Referencia en ui-v1/code-inicio.html y ui-v1/screen-inicio.png. Panel derecho de 328 unidades. Usar ConnectionTab con selección local por ventana, foco visible e iconos Lucide, ConnectionNote para ayuda y DiagnosticCard para los estados completos. Mantener la identidad del equipo por encima del desplazamiento de cada sección. Separar Perfil guardado de Cuenta de Windows en el editor y atenuar Eliminar perfil cuando esté deshabilitado.

En menos de 980 unidades disponibles en StatusLayout, llevar TLS y WinRM a un segundo renglón. Mantener el texto, el color semántico y la ayuda completa. El modo físico omite los indicadores remotos.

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

## L2.4 · Confirmación RDP

OperationPrompt muestra destino, IPv4, puerto, decisión temporal y ayuda al marcar compatibilidad. Mantener la casilla desmarcada al abrir, el foco inicial en Windows y Cancelar disponible. Ocultar Usar perfil y su explicación en compatibilidad. Conservar temas, tipografía, foco y ajuste de líneas. Los demás diálogos no muestran la opción.
