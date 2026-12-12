using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class Usuario : BaseEntity
{
    public const string RolAdmin = "Admin";
    public const string RolUser = "User";

    public string NombreUsuario { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty; // never exposed in DTOs
    public string Rol { get; private set; } = RolUser;
    public bool Activo { get; private set; }

    // For EF Core
    private Usuario() { }

    // Receives the hash, never the plain password: hashing is an infrastructure concern
    public static Usuario Create(string nombreUsuario, string email, string passwordHash, string rol)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new DomainRuleException("El nombre de usuario es obligatorio.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainRuleException("El formato del email es inválido.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainRuleException("La contraseña es obligatoria.");
        if (rol != RolAdmin && rol != RolUser)
            throw new DomainRuleException($"El rol debe ser '{RolAdmin}' o '{RolUser}'.");

        return new Usuario
        {
            NombreUsuario = nombreUsuario.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Rol = rol,
            Activo = true
        };
    }

    public void Desactivar() => Activo = false;
}
