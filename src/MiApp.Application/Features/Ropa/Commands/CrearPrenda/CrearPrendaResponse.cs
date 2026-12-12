namespace MiApp.Application.Features.Ropa.Commands.CrearPrenda;

public class CrearPrendaResponse
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public Guid PrendaId { get; set; } // Devuelve el ID generado
}