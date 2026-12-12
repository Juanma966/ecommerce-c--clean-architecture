using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Ropa.Commands.CrearPrenda;

public class CrearPrendaCommandHandler : IRequestHandler<CrearPrendaCommand, CrearPrendaResponse>
{
    private readonly IPrendaRepository _prendas;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPrendaCommandHandler(IPrendaRepository prendas, ICategoryRepository categories, IUnitOfWork unitOfWork)
    {
        _prendas = prendas;
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearPrendaResponse> Handle(CrearPrendaCommand request, CancellationToken cancellationToken)
    {
        if (!await _categories.ExistsAsync(request.CategoryId, cancellationToken))
            throw new NotFoundException(nameof(Category), request.CategoryId);

        var prenda = Prenda.Create(
            request.Nombre, request.Descripcion, request.Talle, request.Color,
            request.CategoryId, request.Precio, request.StockInicial);

        await _prendas.AddAsync(prenda, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CrearPrendaResponse
        {
            Exito = true,
            Mensaje = $"Se agregó correctamente la prenda: {prenda.Nombre} (Talle: {prenda.Talle})",
            PrendaId = prenda.Id
        };
    }
}
