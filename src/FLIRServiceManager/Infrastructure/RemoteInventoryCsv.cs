using System.IO;
using System.Text;
using Microsoft.VisualBasic.FileIO;
using FLIRServiceManager.Models;
using FLIRServiceManager.Validation;

namespace FLIRServiceManager.Infrastructure;

internal static class RemoteInventoryCsv
{
    private static readonly string[] Columns = ["Nombre", "IPv4", "Grupo", "Municipio", "PerfilCredencial"];

    internal static void Export(string path, IEnumerable<ManagedHost> hosts)
    {
        var lines = new[] { string.Join(",", Columns) }.Concat(hosts.Select(h => string.Join(",",
            new[] { h.Name, h.Address, h.Group, h.Municipality, h.CredentialProfile ?? "" }.Select(Escape))));
        File.WriteAllLines(path, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    internal static IReadOnlyList<ManagedHost> Import(string path, IEnumerable<ManagedHost> existing)
    {
        using var reader = new StreamReader(path, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: true);
        string? header = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(header))
            throw new InvalidDataException("El CSV está vacío.");
        char delimiter = header.Contains(';') ? ';' : ',';
        var headings = header.Split(delimiter).Select(value => value.Trim().Trim('"')).ToArray();
        if (headings.Length != Columns.Length || !headings.SequenceEqual(Columns, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException("Usa el encabezado de la plantilla: " + string.Join(", ", Columns) + ".");

        using var parser = new TextFieldParser(reader) { HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = false };
        parser.SetDelimiters(delimiter.ToString());
        var seen = new HashSet<string>(existing.Select(h => h.Address), StringComparer.OrdinalIgnoreCase);
        var result = new List<ManagedHost>();
        while (!parser.EndOfData)
        {
            long line = parser.LineNumber + 1;
            string[] fields;
            try { fields = parser.ReadFields() ?? []; }
            catch (MalformedLineException ex) { throw new InvalidDataException($"Fila {line}: las comillas o separadores son inválidos.", ex); }
            if (fields.Length != Columns.Length)
                throw new InvalidDataException($"Fila {line}: debe contener {Columns.Length} campos.");

            var values = fields.Select(value => Unescape(value).Trim()).ToArray();
            if (string.IsNullOrWhiteSpace(values[0]) || !HostValidator.IsValidIpv4(values[1]))
                throw new InvalidDataException($"Fila {line}: indica un nombre y una IPv4 válida.");
            if (values[2..].Any(value => value.Length > 80))
                throw new InvalidDataException($"Fila {line}: grupo, municipio y perfil admiten hasta 80 caracteres.");
            if (!seen.Add(values[1]))
                throw new InvalidDataException($"Fila {line}: la IPv4 {values[1]} ya está en el inventario o aparece dos veces.");
            result.Add(new ManagedHost
            {
                Name = values[0], Address = values[1], Group = values[2], Municipality = values[3],
                CredentialProfile = values[4].Length == 0 ? null : values[4]
            });
        }
        if (result.Count == 0) throw new InvalidDataException("El CSV no contiene servidores.");
        return result;
    }

    private static string Escape(string value)
    {
        if (NeedsLiteralPrefix(value)) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static string Unescape(string value) =>
        value.StartsWith('\'') && NeedsLiteralPrefix(value[1..]) ? value[1..] : value;

    private static bool NeedsLiteralPrefix(string value) =>
        value.TrimStart(' ').FirstOrDefault() is '\'' or '=' or '+' or '-' or '@' or '\t' or '\r' or '\n';
}
