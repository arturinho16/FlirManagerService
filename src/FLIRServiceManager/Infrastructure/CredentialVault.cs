using System.ComponentModel;
using System.Runtime.InteropServices;

namespace FLIRServiceManager.Infrastructure;

internal static class CredentialVault
{
    private const string Prefix = "FLIRServiceManager:";
    private const int NotFound = 1168;

    internal static IReadOnlyList<string> List()
    {
        if (!CredEnumerateW(Prefix + "*", 0, out int count, out nint entries))
        {
            if (Marshal.GetLastWin32Error() == NotFound) return [];
            throw new Win32Exception();
        }
        try
        {
            return Enumerable.Range(0, count)
                .Select(i => Marshal.PtrToStructure<Credential>(Marshal.ReadIntPtr(entries, i * IntPtr.Size)).TargetName[Prefix.Length..])
                .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase).ToArray();
        }
        finally { CredFree(entries); }
    }

    internal static (string User, string Password) Read(string name)
    {
        if (!CredReadW(Prefix + name, 1, 0, out nint entry)) throw new Win32Exception();
        try
        {
            var credential = Marshal.PtrToStructure<Credential>(entry);
            return (credential.UserName, Marshal.PtrToStringUni(credential.Blob, credential.BlobSize / 2) ?? "");
        }
        finally { CredFree(entry); }
    }

    internal static string ReadUser(string name)
    {
        if (!CredReadW(Prefix + name, 1, 0, out nint entry)) throw new Win32Exception();
        try { return Marshal.PtrToStructure<Credential>(entry).UserName; }
        finally { CredFree(entry); }
    }

    internal static void Save(string name, string user, string password)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 80 ||
            string.IsNullOrWhiteSpace(user) || user.Length > 256 || password.Length is < 1 or > 1280)
            throw new ArgumentException("Indica nombre de perfil, usuario y contraseña válidos.");

        nint blob = Marshal.StringToCoTaskMemUni(password);
        try
        {
            var entry = new Credential
            {
                Type = 1, TargetName = Prefix + name, UserName = user,
                Blob = blob, BlobSize = password.Length * 2, Persist = 2
            };
            if (!CredWriteW(ref entry, 0)) throw new Win32Exception();
        }
        finally { Marshal.ZeroFreeCoTaskMemUnicode(blob); }
    }

    internal static void Remove(string name)
    {
        if (!CredDeleteW(Prefix + name, 1, 0)) throw new Win32Exception();
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Credential
    {
        public int Flags, Type;
        public string TargetName;
        public nint Comment;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public int BlobSize;
        public nint Blob;
        public int Persist, AttributeCount;
        public nint Attributes, TargetAlias;
        public string UserName;
    }

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredEnumerateW(string filter, int flags, out int count, out nint credentials);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredReadW(string target, int type, int flags, out nint credential);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredWriteW(ref Credential credential, int flags);
    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CredDeleteW(string target, int type, int flags);
    [DllImport("advapi32.dll")]
    private static extern void CredFree(nint buffer);
}
