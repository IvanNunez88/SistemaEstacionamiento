using FluentValidation;
using API.WEB.Features.Alumno.Dominio.DTO;

namespace API.WEB.Features.Alumno;

public class CrearAlumnoValidator : AbstractValidator<CrearAlumnoDTO>
{
    public CrearAlumnoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(180).WithMessage("El nombre no puede tener mas de 180 caracteres");

        RuleFor(x => x.Tel)
            .NotEmpty().WithMessage("El telefono es requerido")
            .MaximumLength(15).WithMessage("El telefono no puede tener mas de 15 caracteres");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es requerido")
            .EmailAddress().WithMessage("El correo no es valido")
            .MaximumLength(220).WithMessage("El correo no puede tener mas de 220 caracteres");
    }
}

public class ActualizarAlumnoValidator : AbstractValidator<ActualizarAlumnoDTO>
{
    public ActualizarAlumnoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(180).WithMessage("El nombre no puede tener mas de 180 caracteres");

        RuleFor(x => x.Tel)
            .NotEmpty().WithMessage("El telefono es requerido")
            .MaximumLength(15).WithMessage("El telefono no puede tener mas de 15 caracteres");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es requerido")
            .EmailAddress().WithMessage("El correo no es valido")
            .MaximumLength(220).WithMessage("El correo no puede tener mas de 220 caracteres");
    }
}
