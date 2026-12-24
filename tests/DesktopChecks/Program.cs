using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FLIRServiceManager;
using FLIRServiceManager.Infrastructure;
using FLIRServiceManager.Models;
using FLIRServiceManager.Views;

internal static class DesktopChecks
{
    [STAThread]
    public static void Main()
    {
        var app = new App();

        var folder = Directory.CreateTempSubdirectory("flir-ui-").FullName;
        var inventory = new HostRepository(folder);
        var groups = new ConnectionProfileRepository(folder);
        const LaunchMode mode = LaunchMode.VirtualizedServers;
        var hosts = new[] {
            new ManagedHost { Name = "Equipo de laboratorio", Group = "Norte", Municipality = "Prueba", Address = "192.0.2.14" },
            new ManagedHost { Name = "Ensayo de nombre largo de servidor", Address = "192.0.2.15", CredentialProfile = "Perfil ausente " + Guid.NewGuid().ToString("N") }
        };
        inventory.Save(mode, hosts);
        groups.Save(new ConnectionProfile(Guid.NewGuid(), "Laboratorio", hosts.Select(h => h.Id).ToArray()));
        App.ApplyTheme(false);
        var scopedInventory = new HostRepository(Directory.CreateTempSubdirectory("flir-scope-").FullName);
        scopedInventory.Save(mode, [.. hosts, new ManagedHost { Name = "Fuera del perfil", Address = "192.0.2.16" }]);
        var scoped = new MainWindow(mode, scopedInventory, groups);
        scoped.ConnectionScopeBox.SelectedIndex = 1;
        scoped.HostSearch.Text = "192.0.2.16";
        if (scoped.HostsListBox.Items.Count != 0) throw new Exception("La búsqueda excedió el perfil.");
        scoped.HostSearch.Clear();
        if (scoped.HostsListBox.Items.Count != 2) throw new Exception("Alcance de perfil incorrecto.");
        scoped.Close();
        var window = new MainWindow(mode, inventory, groups);
        inventory.Save(LaunchMode.PhysicalServer, new[] { new ManagedHost { Name = "Laboratorio local", Address = "localhost", IsLocal = true } });
        var probe = new MainWindow(mode, inventory, groups);
        var states = new List<WindowState>();
        probe.StateChanged += (_, _) => states.Add(probe.WindowState);
        new System.Windows.Interop.WindowInteropHelper(probe).EnsureHandle();
        if (probe.WindowState != WindowState.Maximized || states.Contains(WindowState.Normal))
            throw new Exception("Transición inicial de ventana incorrecta.");
        probe.Close();
        var local = new MainWindow(LaunchMode.PhysicalServer, inventory, groups);
        var wizard = new StartupWizardWindow(inventory);
        var editor = new CredentialProfilesWindow(_ => 1);
        foreach (var light in new[] { false, true })
        {
            App.ApplyTheme(light);
            var theme = light ? "claro" : "oscuro";
            window.LightBox.IsChecked = light;
            wizard.LightBox.IsChecked = light;
            window.HostsListBox.SelectedIndex = 0;
            if (window.ManualFields.Visibility != Visibility.Visible) throw new Exception("Falta acceso manual.");
            Render(window, 1280, 720, "servicios-" + theme);
            var beforeSearch = window.HostsListBox.SelectedItem;
            window.GroupToggle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (Descendants(window.HostsListBox).OfType<Expander>().Count(x => x.DataContext is System.Windows.Data.CollectionViewGroup && !x.IsExpanded) != 2)
                throw new Exception("Grupos sin contraer.");
            window.GroupToggle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (beforeSearch != window.HostsListBox.SelectedItem) throw new Exception("Cambio de destino al expandir.");
            window.ConnectionScopeBox.SelectedIndex = 1;
            foreach (string term in new[] { " nORte ", "PRUEBA", "laboratorio", "192.0.2.14" })
            {
                window.HostSearch.Text = term;
                if (window.HostsListBox.Items.Count != 1 || window.HostsListBox.SelectedItem != beforeSearch)
                    throw new Exception("Búsqueda incorrecta en el perfil.");
            }
            Render(window, 1366, 768, "busqueda-" + theme);
            if (window.HostCount.Text != "1") throw new Exception("Contador del árbol.");
            window.HostSearch.Text = "inexistente";
            Render(window, 1000, 680, "vacio-" + theme);
            if (window.HostsListBox.Items.Count != 0 || window.RefreshButton.IsEnabled || window.ConnectRdp.DataContext != null ||
                window.EmptyTree.Visibility != Visibility.Visible || window.RemoveVmButton.IsEnabled || window.VerifyCertificateButton.IsEnabled)
                throw new Exception("Acción disponible sin coincidencias.");
            window.HostSearch.Text = "192.0.2.15";
            if (window.HostsListBox.SelectedItem != null) throw new Exception("Destino asignado sin selección.");
            window.ClearHostSearch.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (window.ConnectionScopeBox.SelectedIndex != 1 || window.HostsListBox.Items.Count != 2)
                throw new Exception("Se perdió el perfil al limpiar.");
            window.HostSearch.Text = "Norte";
            window.ConnectionScopeBox.SelectedIndex = 0;
            if (window.HostSearch.Text != "" || window.HostsListBox.Items.Count != 2) throw new Exception("Filtro residual.");
            window.HostsListBox.SelectedIndex = 0;
            Render(window, 1280, 720, "explorador-" + theme);
            var node = Descendants(window.HostsListBox).OfType<Expander>().First(x => x.DataContext is ManagedHost);
            node.IsExpanded = true;
            Render(window, 1280, 800, "arbol-" + theme);
            window.ExplorerToggle.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (window.ExplorerPane.Visibility != Visibility.Collapsed || window.ExplorerColumn.Width.Value != 0) throw new Exception("Panel visible.");
            Render(window, 1024, 720, "plegado-" + theme);
            window.ShowAddHost.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (!window.VmHostAddPanel.IsExpanded || window.HostsListBox.Items.Count != 2)
                throw new Exception("El acceso de registro debe abrir el formulario sin agregar equipos.");
            window.VmHostAddPanel.IsExpanded = false;
            if (window.ExplorerPane.Visibility != Visibility.Visible || window.ExplorerColumn.Width.Value == 0) throw new Exception("Panel oculto.");
            var rdp = window.RemoteDesktops;
            const System.Reflection.BindingFlags hidden = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var sessionType = rdp.GetType().GetNestedType("Session", System.Reflection.BindingFlags.NonPublic)!;
            var session = Activator.CreateInstance(sessionType, hidden | System.Reflection.BindingFlags.Public, null, new object[]{window.HostsListBox.Items[0]}, null)!;
            var sessions = (System.Collections.IList)rdp.GetType().GetField("_sessions", hidden)!.GetValue(rdp)!;
            sessions.Add(session);
            void Online(bool value)
            {
                rdp.GetType().GetMethod("SetConnectionState",hidden)!.Invoke(rdp,new object[]{session,value,"Ensayo"});
                if (rdp.SessionTabs.Items.Count != (value ? 1 : 0)) throw new Exception("Pestañas incorrectas.");
            }
            if (rdp.SessionTabs.Items.Count != 0) throw new Exception("Inventario en pestañas.");
            Online(true);
            var second = Activator.CreateInstance(sessionType, hidden | System.Reflection.BindingFlags.Public, null, new object[]{window.HostsListBox.Items[1]}, null)!;
            sessions.Add(second);
            void SecondOnline(bool value) => rdp.GetType().GetMethod("SetConnectionState",hidden)!.Invoke(rdp,new object[]{second,value,"Ensayo"});
            SecondOnline(true);
            if (rdp.SessionTabs.Items.Count != 2) throw new Exception("Falta la segunda sesión.");
            Render(window, 1280, 800, "sesion-" + theme);
            if (window.RdpCount.Text != "2") throw new Exception("Contador RDP desactualizado.");
            if (window.SessionRow.ActualHeight < 44 || window.SessionRow.ActualHeight < rdp.SessionStrip.ActualHeight)
                throw new Exception("Las pestañas invaden el menú.");
            if (Descendants(window.HostsListBox).OfType<TextBlock>().Count(x => x.Text == "RDP activo" && x.Visibility == Visibility.Visible && x.ActualHeight > 0) != 2)
                throw new Exception("Indicador RDP ausente o duplicado.");
            window.HostSearch.Text = "Norte";
            if (rdp.SessionTabs.Items.Count != 2 || window.HostsListBox.Items.Count != 1) throw new Exception("Búsqueda alteró sesiones.");
            window.HostSearch.Clear();
            rdp.SessionTabs.SelectedIndex = 1;
            rdp.SessionTabs.SelectedIndex = 0;
            SecondOnline(false);
            sessions.Remove(second);
            if (rdp.SessionTabs.SelectedItem != session) throw new Exception("Se perdió la sesión activa.");
            rdp.SessionTabs.SelectedIndex = 0;
            if (rdp.WorkspaceVisibility != Visibility.Hidden) throw new Exception("Sesión oculta.");
            rdp.GetType().GetMethod("SelectSession",hidden)!.Invoke(rdp,new object?[]{null});
            Online(false);
            Online(true);
            Online(false);
            sessions.Remove(session);
            if (window.SessionRow.Height.Value != 0) throw new Exception("Barra vacía visible.");
            window.HostsListBox.SelectedIndex = 1;
            if (window.ManualFields.Visibility != Visibility.Collapsed || !window.ProfileHint.Text.Contains("no disponible"))
                throw new Exception("No se informó el perfil ausente.");
            foreach (var index in new[] { 0, 1, 0, 1 })
            {
                var item = (ManagedHost)window.HostsListBox.Items[index];
                window.HostsListBox.SelectedItem = item;
                if (window.ConnectRdp.DataContext != item || window.HostsListBox.SelectedItem != item || !window.SelectedHostText.Text.Contains(item.Name) ||
                    window.TotalCountText.Text != "—" || !window.WinRmStatusText.Text.Contains("Pendiente"))
                    throw new Exception("El contexto de la pestaña no corresponde al equipo.");
            }
            window.PropertiesToggle.IsChecked = true;
            Render(window, 1366, 768, "propiedades-" + theme);
            window.PropertiesToggle.IsChecked = false;
            window.HostsListBox.SelectedIndex = 0;
            var rows = new ServiceRecord[]
            {
                new() { Name = "DVTelDemo", DisplayName = "FLIR de prueba", State = "Running", ProcessId = 342, StartMode = "Auto" },
                new() { Name = "BITS", DisplayName = "Transferencia de prueba", State = "Stopped", StartMode = "Manual" },
                new() { Name = "Otro", DisplayName = "Otro", State = "Stopped", ExitCode = 5 },
                new() { Name = "EnProceso", DisplayName = "Transición", State = "Start Pending", StartMode = "Manual" },
                new() { Name = "Ejemplo", DisplayName = "Sin lectura de estado", State = "Unknown" }
            };
            typeof(MainWindow).GetField("_allServices", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(window, rows);
            window.SearchBox.Text = "prueba";
            window.UpdateLayout();
            window.ServicesGrid.SelectedIndex = -1;
            if (window.ApplyServiceButton.IsEnabled) throw new Exception("Acción habilitada sin servicio.");
            window.ServicesGrid.SelectedIndex = 0;
            var row = (DataGridRow)window.ServicesGrid.ItemContainerGenerator.ContainerFromIndex(1);
            var menu = row.ContextMenu;
            menu.PlacementTarget = row;
            menu.RaiseEvent(new RoutedEventArgs(ContextMenu.OpenedEvent));
            if (window.ServicesGrid.SelectedItem != rows[1] || !window.ApplyServiceButton.IsEnabled ||
                menu.Items.Count != 6 || !menu.Items.Cast<MenuItem>().Select(x => x.Tag)
                .SequenceEqual(window.UpdateActionBox.Items.Cast<ComboBoxItem>().Select(x => x.Tag)))
                throw new Exception($"Destino {window.ServicesGrid.SelectedIndex}, botón {window.ApplyServiceButton.IsEnabled}, opciones {menu.Items.Count}, consulta {window.RefreshButton.IsEnabled}.");
            menu.IsOpen = false;
            Expander Category(string name) => Descendants(window.ServicesGrid).OfType<Expander>()
                .Single(x => x.DataContext is System.Windows.Data.CollectionViewGroup group && Equals(group.Name, name));
            var flir = Category("FLIR");
            var update = Category("Windows Update");
            flir.IsExpanded = false;
            if (window.ServicesGrid.SelectedItem != rows[1] || !window.ApplyServiceButton.IsEnabled)
                throw new Exception("Plegar otra categoría cambió el destino.");
            update.IsExpanded = false;
            if (window.ServicesGrid.SelectedItem != null || window.ApplyServiceButton.IsEnabled)
                throw new Exception("Quedó habilitada una acción sobre un servicio oculto.");
            window.ServicesGrid.SelectedItem = rows[1];
            if (window.ServicesGrid.SelectedItem != null || window.ApplyServiceButton.IsEnabled)
                throw new Exception("Una selección indirecta activó un servicio plegado.");
            flir.IsExpanded = true;
            update.IsExpanded = true;
            if (window.TotalCountText.Text != "2" || window.RunningCountText.Text != "1" || window.StoppedCountText.Text != "1")
                throw new Exception("Recuentos incorrectos.");
            window.RunningOnlyBox.IsChecked = true;
            if (window.ServicesGrid.Items.Count != 1 || window.ServicesGrid.Items[0] != rows[0]) throw new Exception("Filtro de estado.");
            window.FilterBox.SelectedIndex = 2;
            if (window.ServicesGrid.Items.Count != 0) throw new Exception("Filtro combinado.");
            window.FilterBox.SelectedIndex = 0;
            window.RunningOnlyBox.IsChecked = false;
            window.SearchBox.Text = "";
            window.FilterBox.SelectedIndex = 3;
            Render(window, 1366, 768, "categorias-" + theme);
            var others = Category("Otros");
            if (window.ServicesGrid.Items.Count != 5 || window.StoppedCountText.Text != "2" ||
                !Descendants(others).OfType<TextBlock>().Any(t => t.Text.Contains("1 detenido") && t.Text.Contains("Otros estados 2")))
                throw new Exception("Resumen de transiciones o estados desconocidos incorrecto.");
            window.ServicesGrid.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(
                nameof(ServiceRecord.Name), System.ComponentModel.ListSortDirection.Descending));
            Render(window, 1366, 768, "orden-" + theme);
            if (window.ServicesGrid.Items.Count != 5 || window.ServicesGrid.Items.Groups?.Count != 3)
                throw new Exception("La ordenación alteró los grupos.");
            Category("FLIR").IsExpanded = false;
            Render(window, 1280, 800, "plegar-servicios-" + theme);
            window.FilterBox.SelectedIndex = 0;
            Render(window, 1000, 680, "filas-" + theme);
            foreach (var scale in new[] { 1d, 1.25, 1.5 })
            foreach (var (w, h) in new[] { (1366, 768), (1920, 1080) })
            {
                Render(window, w, h, $"consola-{theme}-{w}-{scale * 100}", scale);
                if (window.ServicesGrid.ActualHeight < 50 || window.SearchBox.ActualWidth < 100 ||
                    (w == 1920 && scale == 1 && window.ServicesGrid.ActualHeight < window.ServicesWorkspace.ActualHeight * .65))
                    throw new Exception($"Distribución insuficiente a {w} y {scale}.");
            }
            window.DashboardNav.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Render(window, 1366, 768, "panel-" + theme);
            if (window.ServiceTools.Visibility != Visibility.Collapsed || window.ConnectionTools.Visibility != Visibility.Collapsed ||
                window.ViewTools.Visibility != Visibility.Visible) throw new Exception("Herramientas fuera de contexto en el panel.");
            window.ServersNav.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (window.ServicesWorkspace.Visibility != Visibility.Visible || window.ServicesGrid.Items.Count != 2 ||
                window.HostsListBox.SelectedIndex != 0) throw new Exception("Se perdió el contexto del panel.");
            window.HostsListBox.SelectedIndex = 1;
            if (window.ServicesGrid.Items.Count != 0) throw new Exception("Se heredaron filas entre equipos.");
            window.HostsListBox.SelectedIndex = 0;
            window.PropertiesToggle.IsChecked = true;
            Render(window, 1366, 768, "manual-" + theme);
            if (window.AccessTab.IsChecked != true || window.AccessView.Visibility != Visibility.Visible ||
                window.DiagnosticsView.Visibility != Visibility.Collapsed || window.AccessView.ActualHeight <= 0 ||
                window.ConnectionPane.ActualWidth != 328 || window.RdpCount.Text != "0" ||
                !window.ConnectionAddress.Text.Contains(hosts[0].Address) || window.TimeoutBox.Text != "30")
                throw new Exception($"Propiedades sin acceso o datos incorrectos · {window.AccessTab.IsChecked}, {window.AccessView.Visibility}, {window.AccessView.ActualHeight}, {window.ConnectionPane.ActualWidth}, {window.RdpCount.Text}, {window.ConnectionAddress.Text}.");
            window.DiagnosticsTab.IsChecked = true;
            Render(window, 1366, 768, "pendiente-" + theme);
            if (window.AccessView.Visibility != Visibility.Collapsed || window.DiagnosticsView.Visibility != Visibility.Visible ||
                window.DiagnosticsView.ActualHeight <= 0 || !window.WinRmDetail.Text.Contains("Pendiente") ||
                window.CertificateDetailsPanel.Visibility != Visibility.Collapsed)
                throw new Exception("Diagnóstico inicial incorrecto.");
            void ShowSample(WinRmTlsResult result) => typeof(MainWindow).GetMethod("ShowTlsResult", hidden)!.Invoke(window, new object[] { result });
            ShowSample(new WinRmTlsResult(WinRmTlsStatus.Valid, "Certificado de prueba válido",
                new WinRmCertificateDetails("CN=equipo.example.test", "CN=Autoridad de laboratorio", "Muestra de prueba", DateTime.UtcNow.AddDays(30))));
            window.CertificateDetailsPanel.IsExpanded = true;
            Render(window, 1366, 768, "diagnostico-" + theme);
            if (window.TlsDetail.Text != window.TlsStatusText.Text || window.TlsDetail.Foreground != window.TlsStatusText.Foreground ||
                !window.WinRmDetail.Text.Contains("Pendiente") || !window.CertificateDetailsText.Text.Contains("example.test"))
                throw new Exception("TLS y WinRM no son independientes.");
            ShowSample(new WinRmTlsResult(WinRmTlsStatus.Unreachable, "Destino de laboratorio sin respuesta"));
            Render(window, 1000, 680, "sin-respuesta-" + theme);
            if (window.CertificateDetailsPanel.Visibility != Visibility.Collapsed || window.CertificateDetailsText.Text.Length != 0 || !window.TlsDetail.Text.Contains("sin respuesta"))
                throw new Exception("Diagnóstico de fallo obsoleto.");
            window.HostsListBox.SelectedIndex = 1;
            if (!window.TlsDetail.Text.Contains("Pendiente") || window.CertificateDetailsText.Text.Length != 0)
                throw new Exception("Se heredó el diagnóstico del equipo anterior.");
            window.HostsListBox.SelectedIndex = 0;
            window.AccessTab.IsChecked = true;
            Render(window, 1366, 768, "propiedades-compactas-" + theme, 1.5);
            if (Grid.GetRow(window.ConnectionStatus) != 1 || window.StatusLayout.ActualHeight < 40 ||
                window.ConnectionStatus.ActualWidth < 400 || window.AccessView.ActualHeight < 32)
                throw new Exception("Barra compacta o acceso sin espacio.");
            window.DiagnosticsTab.IsChecked = true;
            ShowSample(new WinRmTlsResult(WinRmTlsStatus.InvalidCertificate, "Identidad no válida para el equipo de laboratorio"));
            Render(window, 1366, 768, "identidad-" + theme, 1.25);
            if (window.TlsDetail.Text != window.TlsStatusText.Text || !window.WinRmDetail.Text.Contains("Pendiente"))
                throw new Exception("Fallo TLS sin reflejar en el panel.");
            window.AccessTab.IsChecked = true;
            window.PropertiesToggle.IsChecked = false;
            Render(local, 1280, 720, "local-" + theme);
            if (local.ConnectionStatus.Visibility != Visibility.Collapsed || local.RemotePanel.Visibility != Visibility.Collapsed)
                throw new Exception("Diagnóstico remoto visible en modo local.");
            if (local.StructureTools.Visibility != Visibility.Collapsed || local.ConnectRdp.Visibility != Visibility.Collapsed ||
                local.SecurityTools.Visibility != Visibility.Collapsed || local.RemotePanel.Visibility != Visibility.Collapsed || local.ExportServersButton.Visibility != Visibility.Collapsed ||
                local.VerifyCertificateButton.Visibility != Visibility.Collapsed) throw new Exception("Acción remota en modo local.");
            Render(window, 520, 360, "minima-" + theme);
            Render(wizard, 1080, 680, "inicio-" + theme);
            wizard.VirtualModeRadio.IsChecked = true;
            if (wizard.VmListBox.Items.Count != 2 || !wizard.FinishButton.IsEnabled) throw new Exception("Inventario inicial.");
            wizard.GroupsList.SelectedIndex = 1;
            if (wizard.VmListBox.Items.Count != 1) throw new Exception("Filtro de inventario.");
            wizard.GroupsList.SelectedIndex = 0;
            if (wizard.VmListBox.Items.Count != 2) throw new Exception("Falta inventario.");
            Render(wizard, 1280, 1024, "remoto-" + theme);
            Render(wizard, 1366, 768, "compacto-" + theme);
            wizard.PhysicalModeRadio.IsChecked = true;
            Render(wizard, 1080, 680, "fisico-" + theme);
            wizard.VirtualModeRadio.IsChecked = true;
            Render(editor, 760, 640, "editor-" + theme);
            Render(editor, 490, 315, "editor-minimo-" + theme);
        }
        if (inventory.Load(mode)[1].CredentialProfile != hosts[1].CredentialProfile)
            throw new Exception("Cambió la referencia almacenada.");
        Console.WriteLine("Vistas de prueba en " + folder);
        if (Environment.GetCommandLineArgs().Contains("--lectura-local"))
        {
            var previous = Environment.GetEnvironmentVariable("PSModulePath");
            var services = new PowerShellServiceQuery().GetServicesAsync(new ManagedHost { IsLocal = true },
                null, null, TimeSpan.FromSeconds(30), new Progress<WinRmTlsResult>(), CancellationToken.None)
                .GetAwaiter().GetResult();
            if (services.Count == 0 || previous != Environment.GetEnvironmentVariable("PSModulePath"))
                throw new Exception("Falló la lectura o se modificó el entorno del proceso padre.");
            Console.WriteLine("Consulta local de lectura correcta. Entorno padre intacto.");
        }

        void Render(Window view, int width, int height, string name, double scale = 1)
        {
            var pixelWidth = width;
            var pixelHeight = height;
            width = (int)Math.Ceiling(width / scale);
            height = (int)Math.Ceiling(height / scale);
            var panel = (FrameworkElement)view.Content;
            panel.Measure(new Size(width, height));
            panel.Arrange(new Rect(0, 0, width, height));
            panel.UpdateLayout();
            var buttons = Descendants(panel).OfType<Button>().Where(b => b.Content is string &&
                b.ActualHeight > 0 && b.Visibility == Visibility.Visible).ToList();
            if (buttons.Count == 0 || buttons.Any(b => b.ActualHeight < 32))
                throw new Exception($"Altura de botones en {name}: {string.Join(", ", buttons.Select(b => b.Content + "=" + b.ActualHeight))}");
            if (view is MainWindow console && console.ServicesWorkspace.Visibility == Visibility.Visible)
            {
                var ribbon = console.CommandRibbon;
                GroupBox[] groups = [console.StructureTools, console.ConnectionTools, console.ServiceTools, console.SecurityTools, console.ViewTools];
                var sections = new List<Rect>();
                foreach (var group in groups.Where(g => g.Visibility == Visibility.Visible))
                {
                    var bounds = new Rect(group.TranslatePoint(new Point(), ribbon), group.RenderSize);
                    if (bounds.Width < 1 || bounds.Right > ribbon.ActualWidth + 1 || bounds.Bottom > ribbon.ActualHeight + 1 ||
                        sections.Any(b => Rect.Intersect(b, bounds) is { Width: > 1, Height: > 1 }))
                        throw new Exception($"Grupo fuera de la barra en {name} · {group.Header}.");
                    sections.Add(bounds);
                }
                if (console.ConnectRdp.Visibility == Visibility.Visible &&
                    (sections.Count != 5 || console.ConnectRdp.DataContext != console.HostsListBox.SelectedItem))
                    throw new Exception($"Destino o grupos incorrectos en {name}.");
                var bar = console.ServiceBar;
                FrameworkElement[] controls = [console.FilterBox, console.SearchBox, console.RunningOnlyBox,
                    console.UpdateActionBox, console.ApplyServiceButton];
                var boxes = controls.Select(c => new Rect(c.TranslatePoint(new Point(), bar), c.RenderSize)).ToArray();
                for (int i = 0; i < boxes.Length; i++)
                {
                    var box = boxes[i];
                    if (box.IsEmpty || box.Width < 1 || box.Left < -1 || box.Right > bar.ActualWidth + 1 ||
                        box.Bottom > bar.ActualHeight + 1 || boxes.Take(i).Any(b => b.IntersectsWith(box)))
                        throw new Exception($"Barra de servicios en {name}, {controls[i].Name} {box}, área {bar.RenderSize}.");
                }
                if (boxes[4].Top < boxes[3].Bottom && boxes[4].Left - boxes[3].Right < 7)
                    throw new Exception($"Separación insuficiente en {name}.");
                if (console.ServicesGrid.ActualHeight < 100) throw new Exception($"Tabla sin espacio en {name} ({console.ServicesGrid.ActualHeight}).");
            }
            var canvas = new DrawingVisual();
            using (var dc = canvas.RenderOpen())
            {
                var rect = new Rect(0, 0, width, height);
                dc.DrawRectangle(view.Background, null, rect);
            }
            var image = new RenderTargetBitmap(pixelWidth, pixelHeight, 96 * scale, 96 * scale, PixelFormats.Pbgra32);
            image.Render(canvas);
            image.Render(panel);
            if (view is MainWindow main &&
                main.ModeLabel.TranslatePoint(new Point(0, main.ModeLabel.ActualHeight), panel).Y > height + 1)
                throw new Exception("Barra de estado fuera de la vista en " + name);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            using var output = File.Create(Path.Combine(folder, name + ".png"));
            encoder.Save(output);
        }
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }
}


