namespace MiApp.Application.Common.Exceptions;

/// <summary>
/// Login failed. It is not a domain rule: it is an authentication concern
/// of the application, mapped to HTTP 401 by the GlobalExceptionHandler.
/// </summary>
public class InvalidCredentialsException : Exception
{
    // Same message for unknown user and wrong password: do not reveal which one failed
    public InvalidCredentialsException() : base("Credenciales incorrectas") { }
}
