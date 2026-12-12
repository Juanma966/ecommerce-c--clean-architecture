using FluentValidation;

namespace MiApp.Application.Features.Usuarios.Commands.CrearUsuario;

public class CrearUsuarioCommandValidator : AbstractValidator<CrearUsuarioCommand>
{
    private static readonly string[] RolesValidos = { "Admin", "User" };

    public CrearUsuarioCommandValidator()
    {
        RuleFor(x => x.NombreUsuario)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio")
            .MaximumLength(100).WithMessage("El nombre de usuario no puede superar 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio")
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(200).WithMessage("El email no puede superar 200 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres");

        RuleFor(x => x.Rol)
            .Must(rol => RolesValidos.Contains(rol))
            .WithMessage("El rol debe ser 'Admin' o 'User'");
    }
}
