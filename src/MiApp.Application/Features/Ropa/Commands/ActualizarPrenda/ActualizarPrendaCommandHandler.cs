using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Ropa.Commands.ActualizarPrenda;

public class ActualizarPrendaCommandHandler : IRequestHandler<ActualizarPrendaCommand, ActualizarPrendaResponse>
{
    private readonly IPrendaRepository _prendas;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarPrendaCommandHandler(IPrendaRepository prendas, ICategoryRepository categories, IUnitOfWork unitOfWork)
    {
        _prendas = prendas;
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public async Task<ActualizarPrendaResponse> Handle(ActualizarPrendaCommand request, CancellationToken cancellationToken)
    {
        var prenda = await _prendas.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Prenda), request.Id);

        if (!await _categories.ExistsAsync(request.CategoryId, cancellationToken))
            throw new NotFoundException(nameof(Category), request.CategoryId);

        prenda.Actualizar(
            request.Nombre, request.Descripcion, request.Talle, request.Color,
            request.CategoryId, request.Precio);
        prenda.AjustarStock(request.Stock);

        // Entity is tracked: saving is enough
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ActualizarPrendaResponse
        {
            Exito = true,
            Mensaje = $"Prenda '{prenda.Nombre}' actualizada correctamente.",
            PrendaId = prenda.Id
        };
    }
}
