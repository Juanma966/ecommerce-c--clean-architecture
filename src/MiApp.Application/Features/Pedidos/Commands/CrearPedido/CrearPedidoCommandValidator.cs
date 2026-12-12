using FluentValidation;

namespace MiApp.Application.Features.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommandValidator : AbstractValidator<CrearPedidoCommand>
{
    public CrearPedidoCommandValidator()
    {
        // UsuarioId is taken from the JWT by the controller
        RuleFor(x => x.UsuarioId)
            .NotEmpty().WithMessage("El usuario es obligatorio");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("El pedido debe tener al menos una prenda");

        // Each item is validated; errors come indexed: Items[0].Cantidad
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.PrendaId)
                .NotEmpty().WithMessage("La prenda es obligatoria");

            item.RuleFor(i => i.Cantidad)
                .InclusiveBetween(1, 100).WithMessage("La cantidad debe estar entre 1 y 100");
        });
    }
}
