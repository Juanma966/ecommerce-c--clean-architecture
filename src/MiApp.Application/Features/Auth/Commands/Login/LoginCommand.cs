using MediatR;

namespace MiApp.Application.Features.Auth.Commands.Login;

public class LoginCommand : IRequest<LoginResponse>
{
    public string User { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
