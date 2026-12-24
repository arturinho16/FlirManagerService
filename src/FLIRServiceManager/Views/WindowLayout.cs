using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace FLIRServiceManager.Views;

internal static class WindowLayout
{
    internal static void FitInitialSize(Window window, bool maximize = false)
    {
        window.SourceInitialized += (_, _) => FitToMonitor(window, maximize);
    }

    private static void FitToMonitor(Window window, bool maximize)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (window.WindowState == WindowState.Maximized) return;
        var owner = window.Owner is null ? IntPtr.Zero : new WindowInteropHelper(window.Owner).Handle;
        var monitor = owner != IntPtr.Zero ? MonitorFromWindow(owner, 2)
            : GetCursorPos(out var pointer) ? MonitorFromPoint(pointer, 2) : MonitorFromWindow(handle, 2);
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (monitor == IntPtr.Zero || !GetMonitorInfo(monitor, ref info)) return;

        var work = info.Work;
        double preferredWidth = window.Width, preferredHeight = window.Height;
        SetWindowPos(handle, IntPtr.Zero, work.Left + 8, work.Top + 8, 0, 0, 0x0015);
        double scale = Math.Max(96u, GetDpiForWindow(handle)) / 96.0;
        int availableWidth = Math.Max(1, work.Right - work.Left - 16);
        int availableHeight = Math.Max(1, work.Bottom - work.Top - 16);
        window.MinWidth = Math.Min(window.MinWidth, availableWidth / scale);
        window.MinHeight = Math.Min(window.MinHeight, availableHeight / scale);
        int width = (int)Math.Min(availableWidth, Math.Ceiling(preferredWidth * scale));
        int height = (int)Math.Min(availableHeight, Math.Ceiling(preferredHeight * scale));
        SetWindowPos(handle, IntPtr.Zero, work.Left + (work.Right - work.Left - width) / 2,
            work.Top + (work.Bottom - work.Top - height) / 2, width, height, 0x0014);
        if (maximize) window.WindowState = WindowState.Maximized;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Point { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo { public int Size; public Rect Monitor, Work; public int Flags; }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out Point point);
    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(Point point, uint flags);
    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(IntPtr window, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo info);
    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr window);
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
}
