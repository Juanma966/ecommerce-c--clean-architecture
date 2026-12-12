using MediatR;
using MiApp.Application.Contracts.Persistence;
using MiApp.Domain.Entities;

namespace MiApp.Application.Features.Clientes.Commands.RegistrarCliente;

public class RegistrarClienteCommandHandler : IRequestHandler<RegistrarClienteCommand, RegistrarClienteResponse>
{
    private readonly IClienteRepository _clientes;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarClienteCommandHandler(IClienteRepository clientes, IUnitOfWork unitOfWork)
    {
        _clientes = clientes;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegistrarClienteResponse> Handle(RegistrarClienteCommand request, CancellationToken cancellationToken)
    {
        var cliente = Cliente.Create(request.Nombre, request.Apellido, request.Email, request.Telefono);

        await _clientes.AddAsync(cliente, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegistrarClienteResponse
        {
            Exito = true,
            Mensaje = $"Cliente {cliente.Nombre} {cliente.Apellido} registrado correctamente.",
            ClienteId = cliente.Id
        };
    }
}
