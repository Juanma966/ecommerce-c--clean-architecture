using MediatR;
using MiApp.Application.Common.Exceptions;
using MiApp.Application.Contracts.Persistence;
using MiApp.Application.Interfaces;

namespace MiApp.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _usuarios;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(IUserRepository usuarios, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _usuarios = usuarios;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarios.GetByNombreUsuarioAsync(request.User, cancellationToken);

        if (usuario is null || !usuario.Activo || !_passwordHasher.Verify(request.Password, usuario.PasswordHash))
            throw new InvalidCredentialsException();

        return new LoginResponse { Token = _tokenService.GenerateToken(usuario) };
    }
}
