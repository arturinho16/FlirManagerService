# Graph Report - FLIR-Service-Manager  (2026-12-31)

## Corpus Check
- 61 files · ~68,106 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 5 file(s) not represented in the graph (top: (none) 2, .cmd 1, .ico 1)

## Summary
- 1055 nodes · 1883 edges · 80 communities (52 shown, 28 thin omitted)
- Extraction: 95% EXTRACTED · 5% INFERRED · 0% AMBIGUOUS · INFERRED: 97 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `0f8e75b4`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- ServiceOverviewWindow
- RemoteDesktopClient
- Window
- FLIRServiceManager.Models
- ConnectionProfileRepository
- CHANGELOG.md
- CredentialProfilesWindow.CredentialProfilesWindow
- UserControl
- Reglas del proyecto — FLIR Service Manager
- Window
- TextBlock
- FLIR Service Manager · Diseño de la interfaz de escritorio
- OperationPrompt
- FLIR Service Manager — v0.6.13
- UserControl
- RemoteDesktopWorkspace
- Fases de implementación
- ServiceRecord
- WinRmTlsResult
- StartupWizardWindow
- Session
- PowerShellServiceQuery.GetServicesAsync
- Arquitectura técnica — FLIR Service Manager
- FLIR Service Manager · Diseño de la interfaz de escritorio
- ManagedHost
- Plan de pruebas manuales — Fase 1
- CultureInfo
- HostRepository
- Button
- ResourceDictionary
- design.md
- RoutedEventArgs
- HostRepository.Load
- Visibility
- MainWindow.RunServiceRequestAsync
- WindowsUpdateAction
- DesktopChecks.Main
- README.md
- FLIR Service Manager · Diseño de la interfaz de escritorio
- MainWindow
- MainWindow.FilterNavigation
- SelectionChangedEventArgs
- IsEnabled
- IEnumerable
- Border
- MainWindow.HostsListBox_SelectionChanged
- MainWindow.ServicesGrid_LoadingRow
- Primer inicio con Codex en Windows 11
- Grid
- MainWindow.ApplyFilter
- Instrucciones para Codex — FLIR Service Manager
- AccessView
- Verificación de FLIR Service Manager 0.6.10 a 0.6.12
- MainWindow.GroupExpanders
- HostValidator.IsValidIpv4
- EmiCerRemote
- WinRmTlsException
- DesktopChecks.csproj
- RemoteDesktopSize
- RemoteDesktopWorkspace.Minimize_Click
- InventoryChecks.csproj
- FLIRServiceManager.csproj
- AccessTab
- CertificateDetailsPanel
- ColumnDefinition
- RemoteDesktopWorkspace.SessionTabs_Changed
- CommandRibbon
- Dashboard
- DestinationStatus
- ExplorerSplitter
- LoadingBar
- RemoteDesktops
- SelectedServiceIndicator
- SessionRow
- Lucide.xaml

## God Nodes (most connected - your core abstractions)
1. `Window` - 123 edges
2. `MainWindow` - 78 edges
3. `ManagedHost` - 44 edges
4. `Window` - 43 edges
5. `RemoteDesktopWorkspace` - 31 edges
6. `StartupWizardWindow` - 31 edges
7. `ServiceRecord` - 29 edges
8. `Reglas del proyecto — FLIR Service Manager` - 29 edges
9. `RemoteDesktopClient` - 26 edges
10. `ServiceOverviewWindow` - 26 edges

## Surprising Connections (you probably didn't know these)
- `App` --inherits--> `Application`  [EXTRACTED]
  src/FLIRServiceManager/App.xaml.cs → src/FLIRServiceManager/App.xaml
- `MainWindow` --references--> `ConnectionProfileRepository`  [EXTRACTED]
  src/FLIRServiceManager/MainWindow.xaml.cs → src/FLIRServiceManager/Infrastructure/ConnectionProfileRepository.cs
- `MainWindow` --references--> `HostRepository`  [EXTRACTED]
  src/FLIRServiceManager/MainWindow.xaml.cs → src/FLIRServiceManager/Infrastructure/HostRepository.cs
- `StartupWizardWindow` --references--> `HostRepository`  [EXTRACTED]
  src/FLIRServiceManager/Views/StartupWizardWindow.xaml.cs → src/FLIRServiceManager/Infrastructure/HostRepository.cs
- `MainWindow` --references--> `PowerShellServiceQuery`  [EXTRACTED]
  src/FLIRServiceManager/MainWindow.xaml.cs → src/FLIRServiceManager/Infrastructure/PowerShellServiceQuery.cs

## Import Cycles
- None detected.

## Communities (80 total, 28 thin omitted)

### Community 0 - "ServiceOverviewWindow"
Cohesion: 0.06
Nodes (31): Host, Previous, ReadAt, Service.DisplayName, Service.Name, Service.State, OverviewButton, ServiceSnapshot (+23 more)

### Community 1 - "RemoteDesktopClient"
Cohesion: 0.05
Nodes (28): RdpCompatibilityException, RemoteDesktopClient, Advanced, Client, IRdpAdvancedSettings, AuthenticationLevel, ClearTextPassword, EnableCredSspSupport (+20 more)

### Community 2 - "Window"
Cohesion: 0.05
Nodes (48): Count, CredentialProfile, Card, CsvStatus, Entry, FinishButton, GroupsList, GroupStats (+40 more)

### Community 3 - "FLIRServiceManager.Models"
Cohesion: 0.10
Nodes (7): FLIRServiceManager.Validation, FLIRServiceManager.Views, FLIRServiceManager.Models, FLIRServiceManager, FLIRServiceManager.Infrastructure, RemoteDesktopDisconnect, Codes

### Community 4 - "ConnectionProfileRepository"
Cohesion: 0.09
Nodes (19): IsSelected, ConnectionProfileRepository, ProfilePath, ConnectionScope, ConnectionProfile, ProfileName, RemoveButton, SavedProfiles (+11 more)

### Community 5 - "CHANGELOG.md"
Cohesion: 0.06
Nodes (35): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, 0.6.13 · L2.4 · Compatibilidad RDP, 0.6.5 · UI-V1.2 · Vista Servicios, 0.6.6 · UI-V1.3 · Barra superior de herramientas, 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios (+27 more)

### Community 6 - "CredentialProfilesWindow.CredentialProfilesWindow"
Cohesion: 0.14
Nodes (9): CredentialVault, Credential, PasswordBox, CredentialProfilesWindow, WindowLayout, MonitorInfo, Point, Rect (+1 more)

### Community 7 - "UserControl"
Cohesion: 0.08
Nodes (21): Color, Detail, Height, Time, Value, ChartEmpty, ContextText, IncidentEmpty (+13 more)

### Community 8 - "Reglas del proyecto — FLIR Service Manager"
Cohesion: 0.06
Nodes (34): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, 0.6.13 · L2.4 · Compatibilidad RDP, 0.6.5 · UI-V1.2 · Vista Servicios, 0.6.6 · UI-V1.3 · Barra superior de herramientas, 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios (+26 more)

### Community 9 - "Window"
Cohesion: 0.09
Nodes (26): ServiceHeaderWidth, ServiceSummary, DisplayName, Header, IsExpanded, IsLocal, ItemCount, ProcessId (+18 more)

### Community 10 - "TextBlock"
Cohesion: 0.10
Nodes (26): ConnectedAddresses.Count, Foreground, Items.Count, SelectedItem.Address, SelectedItem.Label, SelectedItem.Name, ConnectionAddress, ConnectionHost (+18 more)

### Community 11 - "FLIR Service Manager · Diseño de la interfaz de escritorio"
Cohesion: 0.08
Nodes (24): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, 0.6.5 · UI-V1.2 · Vista Servicios, 0.6.6 · UI-V1.3 · Barra superior de herramientas, 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios, 0.6.9 · UI-V1.6 · Propiedades y estado de conexión (+16 more)

### Community 12 - "OperationPrompt"
Cohesion: 0.13
Nodes (14): AcceptAction, CancelAction, CompatibilityHint, Description, Heading, OptionalNla, Window, WindowsAction (+6 more)

### Community 13 - "FLIR Service Manager — v0.6.13"
Cohesion: 0.08
Nodes (24): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, 0.6.5 · UI-V1.2 · Vista Servicios, 0.6.6 · UI-V1.3 · Barra superior de herramientas, 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios, 0.6.9 · UI-V1.6 · Propiedades y estado de conexión (+16 more)

### Community 14 - "UserControl"
Cohesion: 0.11
Nodes (18): IsConnected, DesktopPanel, DisconnectDetails, DisconnectNotice, NativeSurfaces, SessionStatus, SessionStrip, Tab (+10 more)

### Community 15 - "RemoteDesktopWorkspace"
Cohesion: 0.19
Nodes (5): RemoteDesktopWorkspace, Active, ConnectedAddresses, HasConnections, WorkspaceVisibility

### Community 16 - "Fases de implementación"
Cohesion: 0.11
Nodes (18): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, 0.6.13 · L2.4 · Validación local, 0.6.5 · UI-V1.2 · Vista Servicios, 0.6.6 · UI-V1.3 · Barra superior de herramientas, 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios (+10 more)

### Community 17 - "ServiceRecord"
Cohesion: 0.12
Nodes (15): ServiceRecord, DisplayName, ExitCode, Group, IsFlir, IsWindowsUpdate, Name, Priority (+7 more)

### Community 18 - "WinRmTlsResult"
Cohesion: 0.15
Nodes (9): WinRmCertificateDetails, WinRmTlsResult, NeedsRevocationRefresh, WinRmTlsStatus, HandshakeFailed, InvalidCertificate, Unreachable, Valid (+1 more)

### Community 19 - "StartupWizardWindow"
Cohesion: 0.20
Nodes (6): StartupWizardWindow, HasPendingRemoteFields, RemoteDraftChanged, Scope, Title, SelectedMode

### Community 20 - "Session"
Cohesion: 0.13
Nodes (12): Session, AllowTls, Client, Detail, Ended, Host, IsConnected, Label (+4 more)

### Community 21 - "PowerShellServiceQuery.GetServicesAsync"
Cohesion: 0.25
Nodes (3): PowerShellServiceQuery, QueryResponse, WinRmTlsInspector

### Community 22 - "Arquitectura técnica — FLIR Service Manager"
Cohesion: 0.13
Nodes (14): 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios, 0.6.9 · UI-V1.6 · Propiedades y estado de conexión, Arquitectura técnica — FLIR Service Manager, Certificado del listener RDP, Componentes actuales, Decisiones de diseño, Distinción importante (+6 more)

### Community 23 - "FLIR Service Manager · Diseño de la interfaz de escritorio"
Cohesion: 0.13
Nodes (14): 1. Estructura y alcance, 2. Mapa de controles por verificar en el código, 3. Pestañas, contexto y resultados, 4. Sistema visual, 5. Iconografía vectorial, 6. Fases de diseño y aceptación, 7. Regla de continuidad, Antes de editar (+6 more)

### Community 24 - "ManagedHost"
Cohesion: 0.14
Nodes (11): ManagedHost, Address, CredentialProfile, Group, Id, IsLocal, Label, Municipality (+3 more)

### Community 25 - "Plan de pruebas manuales — Fase 1"
Cohesion: 0.14
Nodes (14): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, 0.6.5 · UI-V1.2 · Vista Servicios, 0.6.6 · UI-V1.3 · Barra superior de herramientas, 0.6.7 · UI-V1.4 · Explorador lateral, 0.6.8 · UI-V1.5 · Tabla de servicios, 0.6.9 · UI-V1.6 · Propiedades y estado de conexión (+6 more)

### Community 26 - "CultureInfo"
Cohesion: 0.27
Nodes (3): RdpConnectedConverter, ServiceGroupSummary, ServiceHeaderWidth

### Community 27 - "HostRepository"
Cohesion: 0.21
Nodes (6): Application, App, LightTheme, HostRepository, HasLegacyRemoteArchive, LegacyRemoteArchive

### Community 28 - "Button"
Cohesion: 0.17
Nodes (7): ApplyServiceButton, ClearHostSearch, DashboardNav, ExplorerToggle, RefreshButton, ShowAddHost, Button

### Community 29 - "ResourceDictionary"
Cohesion: 0.18
Nodes (11): ActualWidth, Content, IsDropDownOpen, Item, PART_Popup, ResourceDictionary, Surface, Symbol (+3 more)

### Community 30 - "design.md"
Cohesion: 0.17
Nodes (11): Colors, Components, Consola de escritorio vigente · FLIR Service Manager 0.6.0, Elevation & Depth, Layout & Spacing, Motion & Micro-interaction, Overview, Shapes (+3 more)

### Community 31 - "RoutedEventArgs"
Cohesion: 0.20
Nodes (4): ExportServersButton, LightBox, RemoveVmButton, MenuItem

### Community 32 - "HostRepository.Load"
Cohesion: 0.24
Nodes (3): LaunchMode, PhysicalServer, VirtualizedServers

### Community 33 - "Visibility"
Cohesion: 0.24
Nodes (10): Visibility, ConnectionTools, ProfileHint, PropertiesToggle, SecurityTools, ServiceTools, StructureTools, ViewTools (+2 more)

### Community 35 - "WindowsUpdateAction"
Cohesion: 0.20
Nodes (8): ServiceOperationAudit, WindowsUpdateAction, Disable, Enable, EnableAndStart, Start, Stop, StopAndDisable

### Community 37 - "README.md"
Cohesion: 0.27
Nodes (3): Comprobaciones de solo lectura, Preparación autorizada de una VM de laboratorio, WinRM HTTPS con CA privada

### Community 38 - "FLIR Service Manager · Diseño de la interfaz de escritorio"
Cohesion: 0.20
Nodes (9): 1. Estructura y alcance, 2. Mapa de controles por verificar en el código, 3. Pestañas, contexto y resultados, 4. Sistema visual, 5. Iconografía vectorial, 6. Fases de diseño y aceptación, 7. Regla de continuidad, Botones y controles (+1 more)

### Community 41 - "SelectionChangedEventArgs"
Cohesion: 0.25
Nodes (5): ConnectionScopeBox, CredentialProfileBox, NewProfileBox, UpdateActionBox, ComboBox

### Community 43 - "IsEnabled"
Cohesion: 0.25
Nodes (8): IsEnabled, SelectedItem, ConnectionProfilePanel, ConnectRdp, ManageProfilesButton, ManualFields, Label, StackPanel

### Community 45 - "Border"
Cohesion: 0.25
Nodes (8): ExplorerPane, Frame, HostSurface, RemotePanel, ServiceBar, ServicesWorkspace, Tab, Border

### Community 46 - "MainWindow.HostsListBox_SelectionChanged"
Cohesion: 0.33
Nodes (4): ConnectedAddresses, HostsListBox, ServersNav, ListBox

### Community 48 - "Primer inicio con Codex en Windows 11"
Cohesion: 0.29
Nodes (6): 1. Ubicación recomendada, 2. Abrir en Codex, 3. Primer mensaje que puedes enviar a Codex, 4. Comprobar SDK y compilar, 5. Antes de probar servidores remotos, Primer inicio con Codex en Windows 11

### Community 49 - "Grid"
Cohesion: 0.29
Nodes (5): ConnectionStatus, ConsolePanel, StatusLayout, WorkspaceLayout, Grid

### Community 50 - "MainWindow.ApplyFilter"
Cohesion: 0.29
Nodes (4): FilterBox, RunningOnlyBox, SearchBox, CheckBox

### Community 51 - "Instrucciones para Codex — FLIR Service Manager"
Cohesion: 0.33
Nodes (5): Flujo de trabajo en este proyecto, Instrucciones para Codex — FLIR Service Manager, Objetivo actual, Primer encargo recomendado en Codex, Restricciones obligatorias

### Community 52 - "AccessView"
Cohesion: 0.53
Nodes (6): PanelVisibility, IsChecked, AccessView, ConnectionPane, DiagnosticsView, ScrollViewer

### Community 53 - "Verificación de FLIR Service Manager 0.6.10 a 0.6.12"
Cohesion: 0.33
Nodes (6): 0.6.10 · UI-V1.7 · Panel y servicios totales, 0.6.11 · UI-V1.8 · Sesiones RDP y confirmaciones, 0.6.12 · UI-V1.9 · Accesibilidad y rendimiento, Prueba de carga de 0.6.12, Regresión y límites, Verificación de FLIR Service Manager 0.6.10 a 0.6.12

### Community 58 - "EmiCerRemote"
Cohesion: 0.50
Nodes (4): Alternativa sin contenedores, Arquitectura propuesta, Desarrollo y despliegue, EmiCerRemote

### Community 62 - "RemoteDesktopWorkspace.Minimize_Click"
Cohesion: 0.50
Nodes (3): DisconnectButton, MinimizeButton, Button

### Community 65 - "AccessTab"
Cohesion: 0.67
Nodes (3): AccessTab, DiagnosticsTab, RadioButton

### Community 66 - "CertificateDetailsPanel"
Cohesion: 0.67
Nodes (3): CertificateDetailsPanel, VmHostAddPanel, Expander

### Community 67 - "ColumnDefinition"
Cohesion: 0.67
Nodes (3): ExplorerColumn, SplitterColumn, ColumnDefinition

## Knowledge Gaps
- **187 isolated node(s):** `LightTheme`, `net10.0-windows`, `Microsoft.NET.Sdk`, `ProfilePath`, `LegacyRemoteArchive` (+182 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 458 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **28 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Window` connect `Window` to `ServiceOverviewWindow`, `ConnectionProfileRepository`, `CredentialProfilesWindow.CredentialProfilesWindow`, `TextBlock`, `StartupWizardWindow`, `Button`, `RoutedEventArgs`, `HostRepository.Load`, `Visibility`, `MainWindow.RunServiceRequestAsync`, `MainWindow`, `MainWindow.FilterNavigation`, `SelectionChangedEventArgs`, `IsEnabled`, `Border`, `MainWindow.HostsListBox_SelectionChanged`, `MainWindow.ServicesGrid_LoadingRow`, `Grid`, `MainWindow.ApplyFilter`, `AccessView`, `MainWindow.GroupExpanders`, `HostValidator.IsValidIpv4`, `AccessTab`, `CertificateDetailsPanel`, `ColumnDefinition`, `CommandRibbon`, `Dashboard`, `DestinationStatus`, `ExplorerSplitter`, `LoadingBar`, `RemoteDesktops`, `SelectedServiceIndicator`, `SessionRow`?**
  _High betweenness centrality (0.196) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `MainWindow` (e.g. with `App.OnStartup()` and `DesktopChecks.Main()`) actually correct?**
  _`MainWindow` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `LightTheme`, `net10.0-windows`, `Microsoft.NET.Sdk` to the rest of the system?**
  _187 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `ServiceOverviewWindow` be split into smaller, more focused modules?**
  _Cohesion score 0.055904961565338925 - nodes in this community are weakly interconnected._
- **Why does `MainWindow` connect `MainWindow` to `ServiceOverviewWindow`, `FLIRServiceManager.Models`, `ConnectionProfileRepository`, `Window`, `OperationPrompt`, `ServiceRecord`, `StartupWizardWindow`, `PowerShellServiceQuery.GetServicesAsync`, `ManagedHost`, `HostRepository`, `Button`, `RoutedEventArgs`, `HostRepository.Load`, `Visibility`, `MainWindow.RunServiceRequestAsync`, `WindowsUpdateAction`, `DesktopChecks.Main`, `MainWindow.FilterNavigation`, `SelectionChangedEventArgs`, `MainWindow.HostsListBox_SelectionChanged`, `MainWindow.ServicesGrid_LoadingRow`, `Grid`, `MainWindow.ApplyFilter`, `MainWindow.GroupExpanders`, `HostValidator.IsValidIpv4`?**
  _High betweenness centrality (0.170) - this node is a cross-community bridge._
- **Are the 6 inferred relationships involving `ManagedHost` (e.g. with `RemoteInventoryCsv.Import()` and `MainWindow.AddHostButton_Click()`) actually correct?**
  _`ManagedHost` has 6 INFERRED edges - model-reasoned connections that need verification._
- **Should `RemoteDesktopClient` be split into smaller, more focused modules?**
  _Cohesion score 0.050980392156862744 - nodes in this community are weakly interconnected._