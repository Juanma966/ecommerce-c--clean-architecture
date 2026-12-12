using MiApp.Domain.Exceptions;

namespace MiApp.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    // One category has many garments
    public ICollection<Prenda> Prendas { get; private set; } = new List<Prenda>();

    // For EF Core
    private Category() { }

    // Fixed id: used by the seed (HasData needs constant GUIDs)
    public Category(Guid id, string name) : base(id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("El nombre de la categoría es obligatorio.");

        Name = name.Trim();
    }
}
