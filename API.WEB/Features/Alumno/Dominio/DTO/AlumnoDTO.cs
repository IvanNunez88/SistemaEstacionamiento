namespace API.WEB.Features.Alumno.Dominio.DTO;

public class CrearAlumnoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Tel { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}

public class ActualizarAlumnoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Tel { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
}
