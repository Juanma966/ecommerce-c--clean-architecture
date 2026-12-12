using MediatR;

namespace MiApp.Application.Features.Ropa.Queries.ObtenerPrendaPorId;

public class ObtenerPrendaPorIdQuery : IRequest<ObtenerPrendaPorIdResponse>
{
    public Guid Id { get; set; }
}