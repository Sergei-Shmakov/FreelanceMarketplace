using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class Skill : Entity<Guid>
{
    public Title Name { get; private set; }

    private Skill() : base()
    {
        Name = null!;
    }

    public Skill(Title name)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
    }

    public override string ToString() => Name.Value;
}
