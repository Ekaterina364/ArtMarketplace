using Marketplace.Domain.Base;
using Marketplace.Domain.Exceptions;
using Marketplace.ValueObjects;

namespace Marketplace.Domain.Entities;

public class Category : Entity<Guid>
{
    public Category(Guid id, CategoryName name, CategoryDescription? description) : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Description = description;
    }

    protected Category() : base(Guid.Empty)
    {
        Name = null!;
    }

    public CategoryName Name { get; private set; }
    public CategoryDescription? Description { get; private set; }

    public bool UpdateName(CategoryName newName)
    {
        if (Name == newName) return false;
        Name = newName ?? throw new ArgumentNullValueException(nameof(newName));
        return true;
    }

    public bool UpdateDescription(CategoryDescription? newDescription)
    {
        if (Description == newDescription) return false;
        Description = newDescription;
        return true;
    }
}