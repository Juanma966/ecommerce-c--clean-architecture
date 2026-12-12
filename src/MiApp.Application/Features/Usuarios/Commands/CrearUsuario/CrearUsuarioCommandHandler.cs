using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Domain.Exceptions;

namespace MiApp.Application.Features.Usuarios.Commands.CrearUsuario;

public class CrearUsuarioCommandHandler : IRequestHandler<CrearUsuarioCommand, CrearUsuarioResponse>
{
    private readonly IUserRepository _usuarios;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CrearUsuarioCommandHandler(IUserRepository usuarios, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    {
        _usuarios = usuarios;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<CrearUsuarioResponse> Handle(CrearUsuarioCommand request, CancellationToken cancellationToken)
    {
        // User name is unique (it is the login credential)
        if (await _usuarios.ExistsByNombreUsuarioAsync(request.NombreUsuario, cancellationToken))
            throw new DomainRuleException($"El nombre de usuario '{request.NombreUsuario}' ya está en uso.");

        var usuario = Usuario.Create(
            request.NombreUsuario,
            request.Email,
            _passwordHasher.Hash(request.Password),
            request.Rol);

        await _usuarios.AddAsync(usuario, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CrearUsuarioResponse
        {
            Exito = true,
            Mensaje = $"Usuario '{usuario.NombreUsuario}' creado correctamente con el rol de {usuario.Rol}.",
            UsuarioId = usuario.Id
        };
    }
}
