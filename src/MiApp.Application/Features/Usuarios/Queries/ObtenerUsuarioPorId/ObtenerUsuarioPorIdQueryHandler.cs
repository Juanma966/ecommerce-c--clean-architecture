using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Usuarios.Queries.ObtenerUsuarioPorId;

public class ObtenerUsuarioPorIdQueryHandler : IRequestHandler<ObtenerUsuarioPorIdQuery, ObtenerUsuarioPorIdResponse>
{
    private readonly IUserRepository _usuarios;

    public ObtenerUsuarioPorIdQueryHandler(IUserRepository usuarios)
    {
        _usuarios = usuarios;
    }

    public async Task<ObtenerUsuarioPorIdResponse> Handle(ObtenerUsuarioPorIdQuery request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarios.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Usuario), request.Id);

        return new ObtenerUsuarioPorIdResponse
        {
            Id = usuario.Id,
            NombreUsuario = usuario.NombreUsuario,
            Email = usuario.Email,
            Rol = usuario.Rol,
            Activo = usuario.Activo
        };
    }
}
