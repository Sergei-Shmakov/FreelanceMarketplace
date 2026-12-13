using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class Skill : Entity<int>
{
    public Title Name { get; private set; }

    // Используется ORM при загрузке навыка из базы данных.
    private Skill() : base()
    {
        Name = null!;
    }

    public Skill(int id, Title name) : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
    }

    public override string ToString() => Name.Value;
}
