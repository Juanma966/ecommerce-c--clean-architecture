using MediatR;

namespace MiApp.Application.Features.Usuarios.Queries.ObtenerUsuarioPorId;

public class ObtenerUsuarioPorIdQuery : IRequest<ObtenerUsuarioPorIdResponse>
{
    public Guid Id { get; set; }
}