using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class Prenda : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string Descripcion { get; private set; } = string.Empty;
    public string Talle { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;
    public decimal Precio { get; private set; }
    public int Stock { get; private set; }

    // For EF Core
    private Prenda() { }

    // Factory method: the only way to create a valid garment
    public static Prenda Create(
        string nombre, string descripcion, string talle, string color,
        Guid categoryId, decimal precio, int stock)
    {
        if (stock < 0)
            throw new DomainRuleException("El stock no puede ser negativo.");

        var prenda = new Prenda { Stock = stock };
        prenda.Actualizar(nombre, descripcion, talle, color, categoryId, precio);
        return prenda;
    }

    public void Actualizar(
        string nombre, string descripcion, string talle, string color,
        Guid categoryId, decimal precio)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainRuleException("El nombre de la prenda es obligatorio.");
        if (string.IsNullOrWhiteSpace(talle))
            throw new DomainRuleException("El talle es obligatorio.");
        if (categoryId == Guid.Empty)
            throw new DomainRuleException("La categoría es obligatoria.");
        if (precio <= 0)
            throw new DomainRuleException("El precio debe ser mayor a cero.");

        Nombre = nombre.Trim();
        Descripcion = descripcion?.Trim() ?? string.Empty;
        Talle = talle.Trim();
        Color = color?.Trim() ?? string.Empty;
        CategoryId = categoryId;
        Precio = precio;
    }

    public void AjustarStock(int nuevoStock)
    {
        if (nuevoStock < 0)
            throw new DomainRuleException("El stock no puede ser negativo.");
        Stock = nuevoStock;
    }

    public void AgregarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainRuleException("La cantidad debe ser mayor a cero.");
        Stock += cantidad;
    }

    public void DescontarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainRuleException("La cantidad debe ser mayor a cero.");
        if (cantidad > Stock)
            throw new InsufficientStockException(cantidad, Stock);
        Stock -= cantidad;
    }
}
