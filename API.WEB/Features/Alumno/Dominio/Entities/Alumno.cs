namespace API.WEB.Features.Alumno.Dominio.Entities;

public class Alumno
{
    public int Matricula { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tel { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateTime FecRegistro { get; set; }
}
