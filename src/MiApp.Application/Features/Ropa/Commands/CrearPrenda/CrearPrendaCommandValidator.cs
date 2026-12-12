using FluentValidation;

namespace MiApp.Application.Features.Ropa.Commands.CrearPrenda;

public class CrearPrendaCommandValidator : AbstractValidator<CrearPrendaCommand>
{
    public CrearPrendaCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la prenda es obligatorio")
            .MaximumLength(150).WithMessage("El nombre no puede superar 150 caracteres");

        RuleFor(x => x.Descripcion)
            .MaximumLength(500).WithMessage("La descripción no puede superar 500 caracteres");

        RuleFor(x => x.Talle)
            .NotEmpty().WithMessage("El talle es obligatorio")
            .MaximumLength(10).WithMessage("El talle no puede superar 10 caracteres");

        RuleFor(x => x.Color)
            .MaximumLength(50).WithMessage("El color no puede superar 50 caracteres");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("La categoría es obligatoria");

        RuleFor(x => x.Precio)
            .GreaterThan(0m).WithMessage("El precio debe ser mayor a cero");

        RuleFor(x => x.StockInicial)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo");
    }
}
