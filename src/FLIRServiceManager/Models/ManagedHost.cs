namespace FLIRServiceManager.Models;

public sealed class ManagedHost : System.Text.Json.Serialization.IJsonOnDeserializing
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string? CredentialProfile { get; set; }
    // Conserva el formato de inventarios anteriores. El transporte remoto siempre es HTTPS.
    public bool UseHttps { get; set; } = true;
    public bool IsLocal { get; set; }

    void System.Text.Json.Serialization.IJsonOnDeserializing.OnDeserializing() => Id = Guid.Empty;

    [System.Text.Json.Serialization.JsonIgnore]
    public string NavigationGroup => IsLocal ? "Local" :
        string.IsNullOrWhiteSpace(Group) ? (string.IsNullOrWhiteSpace(Municipality) ? "Sin grupo" : Municipality) : Group;

    public string Label => IsLocal
        ? $"{Name}  ·  Local"
        : $"{Name}  ·  {Address}";
}
