using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Ropa.Queries.ObtenerPrendaPorId;

public class ObtenerPrendaPorIdQueryHandler : IRequestHandler<ObtenerPrendaPorIdQuery, ObtenerPrendaPorIdResponse>
{
    private readonly IPrendaRepository _prendas;

    public ObtenerPrendaPorIdQueryHandler(IPrendaRepository prendas)
    {
        _prendas = prendas;
    }

    public async Task<ObtenerPrendaPorIdResponse> Handle(ObtenerPrendaPorIdQuery request, CancellationToken cancellationToken)
    {
        var prenda = await _prendas.GetByIdWithCategoryAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Prenda), request.Id);

        return new ObtenerPrendaPorIdResponse
        {
            Id = prenda.Id,
            Nombre = prenda.Nombre,
            Descripcion = prenda.Descripcion,
            Talle = prenda.Talle,
            Color = prenda.Color,
            Categoria = prenda.Category?.Name ?? "Sin categoría",
            Precio = prenda.Precio,
            StockDisponible = prenda.Stock
        };
    }
}
