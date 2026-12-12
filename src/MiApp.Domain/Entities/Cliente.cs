using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class Cliente : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string Apellido { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public bool Activo { get; private set; }

    // For EF Core
    private Cliente() { }

    public static Cliente Create(string nombre, string apellido, string email, string telefono)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainRuleException("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(apellido))
            throw new DomainRuleException("El apellido es obligatorio.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainRuleException("El formato del email es inválido.");

        return new Cliente
        {
            Nombre = nombre.Trim(),
            Apellido = apellido.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Telefono = telefono?.Trim() ?? string.Empty,
            Activo = true
        };
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}
