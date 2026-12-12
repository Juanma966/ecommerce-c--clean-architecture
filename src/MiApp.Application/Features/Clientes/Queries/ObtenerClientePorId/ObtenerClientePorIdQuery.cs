using MediatR;

namespace MiApp.Application.Features.Clientes.Queries.ObtenerClientePorId;

public class ObtenerClientePorIdQuery : IRequest<ObtenerClientePorIdResponse>
{
    public Guid Id { get; set; }
}