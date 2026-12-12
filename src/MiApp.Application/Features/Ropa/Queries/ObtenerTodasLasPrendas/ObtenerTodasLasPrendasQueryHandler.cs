using MediatR;
using MiApp.Application.Contracts.Persistence;

namespace MiApp.Application.Features.Ropa.Queries.ObtenerTodasLasPrendas;

public class ObtenerTodasLasPrendasQueryHandler : IRequestHandler<ObtenerTodasLasPrendasQuery, List<ObtenerTodasLasPrendasResponse>>
{
    private readonly IPrendaRepository _prendas;

    public ObtenerTodasLasPrendasQueryHandler(IPrendaRepository prendas)
    {
        _prendas = prendas;
    }

    public async Task<List<ObtenerTodasLasPrendasResponse>> Handle(ObtenerTodasLasPrendasQuery request, CancellationToken cancellationToken)
    {
        var prendas = await _prendas.GetAllWithCategoryAsync(cancellationToken);

        return prendas
            .Select(p => new ObtenerTodasLasPrendasResponse
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Categoria = p.Category?.Name ?? "Sin categoría",
                Precio = p.Precio,
                StockDisponible = p.Stock
            })
            .ToList();
    }
}
