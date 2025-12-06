namespace SistemNotaris.Api.Application.Client.GetClient;

public sealed class ClientResponse
{
    public string Id { get; init; }
    public string Nama { get; init; }
    public string Alamat { get; init; }
    public string NoTelfon { get; init; }
    public string NamaBank { get; init; } = "";
    public string NoRekening { get; init; } = "";
}