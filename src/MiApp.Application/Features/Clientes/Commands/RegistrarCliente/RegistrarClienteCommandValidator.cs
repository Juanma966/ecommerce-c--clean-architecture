using FluentValidation;

namespace MiApp.Application.Features.Clientes.Commands.RegistrarCliente;

public class RegistrarClienteCommandValidator : AbstractValidator<RegistrarClienteCommand>
{
    public RegistrarClienteCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres");

        RuleFor(x => x.Apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio")
            .MaximumLength(100).WithMessage("El apellido no puede superar 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio")
            .EmailAddress().WithMessage("El formato del email es inválido")
            .MaximumLength(200).WithMessage("El email no puede superar 200 caracteres");

        RuleFor(x => x.Telefono)
            .MaximumLength(50).WithMessage("El teléfono no puede superar 50 caracteres");
    }
}
