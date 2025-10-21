namespace ApiEmpresa.Models;

public class Clientes
{
    public long Id { get; set; }
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? direccion { get; set; }
    public string? telefono { get; set; }
    public string? fecha_nacimiento { get; set; }
}