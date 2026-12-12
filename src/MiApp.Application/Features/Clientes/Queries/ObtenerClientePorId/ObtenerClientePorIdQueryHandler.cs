using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Clientes.Queries.ObtenerClientePorId;

public class ObtenerClientePorIdQueryHandler : IRequestHandler<ObtenerClientePorIdQuery, ObtenerClientePorIdResponse>
{
    private readonly IClienteRepository _clientes;

    public ObtenerClientePorIdQueryHandler(IClienteRepository clientes)
    {
        _clientes = clientes;
    }

    public async Task<ObtenerClientePorIdResponse> Handle(ObtenerClientePorIdQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _clientes.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Cliente), request.Id);

        return new ObtenerClientePorIdResponse
        {
            Id = cliente.Id,
            NombreCompleto = $"{cliente.Nombre} {cliente.Apellido}",
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            Activo = cliente.Activo
        };
    }
}
