using Dapper;
using FluentValidation;
using API.WEB.Common;
using API.WEB.Data;
using API.WEB.Features.Alumno.Dominio.DTO;
using AlumnoEntity = API.WEB.Features.Alumno.Dominio.Entities.Alumno;

namespace API.WEB.Features.Alumno;

public class AlumnoService
{
    private readonly DbContext _db;
    private readonly IValidator<CrearAlumnoDTO> _crearValidator;
    private readonly IValidator<ActualizarAlumnoDTO> _actualizarValidator;

    public AlumnoService(
        DbContext db,
        IValidator<CrearAlumnoDTO> crearValidator,
        IValidator<ActualizarAlumnoDTO> actualizarValidator)
    {
        _db = db;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
    }

    public async Task<ApiResponse<IEnumerable<AlumnoEntity>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = @"SELECT Matricula, Nombre, Tel, Correo, FecRegistro
                    FROM ALUMNO
                    ORDER BY Matricula";
        var alumnos = await connection.QueryAsync<AlumnoEntity>(sql);
        return ApiResponse<IEnumerable<AlumnoEntity>>.Ok(alumnos);
    }

    public async Task<ApiResponse<AlumnoEntity>> ObtenerPorMatricula(int matricula)
    {
        using var connection = _db.CreateConnection();
        var sql = @"SELECT Matricula, Nombre, Tel, Correo, FecRegistro
                    FROM ALUMNO
                    WHERE Matricula = @matricula";
        var alumno = await connection.QueryFirstOrDefaultAsync<AlumnoEntity>(sql, new { matricula });

        if (alumno is null)
            return ApiResponse<AlumnoEntity>.Error($"No se encontro el alumno con matricula {matricula}");

        return ApiResponse<AlumnoEntity>.Ok(alumno);
    }

    public async Task<ApiResponse> Crear(CrearAlumnoDTO dto)
    {
        var validacion = await _crearValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();

        // Verificar duplicados ignorando acentos, espacios y caracteres especiales (´ ')
        var nombreNorm = dto.Nombre.Replace("'", "").Replace("´", "").Replace(" ", "");

        var sqlDuplicado = @"
            SELECT COUNT(1) FROM ALUMNO
            WHERE REPLACE(REPLACE(REPLACE(Nombre, ' ', ''), '''', ''), '´', '')
                  COLLATE Latin1_General_CI_AI = @NombreNorm";

        var existe = await connection.QuerySingleAsync<int>(sqlDuplicado, new { NombreNorm = nombreNorm });

        if (existe > 0)
            return ApiResponse.Error("Ya existe un alumno con el mismo nombre");

        var sql = @"INSERT INTO ALUMNO (Nombre, Tel, Correo, FecRegistro)
                    VALUES (@Nombre, @Tel, @Correo, GETDATE())";

        await connection.ExecuteAsync(sql, new
        {
            dto.Nombre,
            dto.Tel,
            dto.Correo
        });

        return ApiResponse.Ok("Alumno creado correctamente");
    }

    public async Task<ApiResponse> Actualizar(int matricula, ActualizarAlumnoDTO dto)
    {
        var validacion = await _actualizarValidator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();

        // Verificar duplicados ignorando acentos, espacios y caracteres especiales (´ ')
        var nombreNorm = dto.Nombre.Replace("'", "").Replace("´", "").Replace(" ", "");

        var sqlDuplicado = @"
            SELECT COUNT(1) FROM ALUMNO
            WHERE REPLACE(REPLACE(REPLACE(Nombre, ' ', ''), '''', ''), '´', '')
                  COLLATE Latin1_General_CI_AI = @NombreNorm
              AND Matricula != @Matricula";

        var existe = await connection.QuerySingleAsync<int>(sqlDuplicado, new { NombreNorm = nombreNorm, Matricula = matricula });

        if (existe > 0)
            return ApiResponse.Error("Ya existe un alumno con el mismo nombre");

        var sql = @"UPDATE ALUMNO
                    SET Nombre = @Nombre,
                        Tel = @Tel,
                        Correo = @Correo
                    WHERE Matricula = @Matricula";

        var filas = await connection.ExecuteAsync(sql, new
        {
            Matricula = matricula,
            dto.Nombre,
            dto.Tel,
            dto.Correo
        });

        if (filas == 0)
            return ApiResponse.Error($"No se encontro el alumno con matricula {matricula}");

        return ApiResponse.Ok("Alumno actualizado correctamente");
    }

    public async Task<ApiResponse> Eliminar(int matricula)
    {
        using var connection = _db.CreateConnection();
        var sql = "DELETE FROM ALUMNO WHERE Matricula = @matricula";
        var filas = await connection.ExecuteAsync(sql, new { matricula });

        if (filas == 0)
            return ApiResponse.Error($"No se encontro el alumno con matricula {matricula}");

        return ApiResponse.Ok("Alumno eliminado correctamente");
    }
}
