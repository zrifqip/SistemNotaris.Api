namespace SistemNotaris.Api.Contracts.Client;

public class ClientResponse
{
    public required string Nik { get; init; }
    public required string Nama { get; init; }
    public required string AlamatLengkap { get; init; }
    public required string NoTelfon { get; init; }
    public required string NamaBank { get; init; }
}