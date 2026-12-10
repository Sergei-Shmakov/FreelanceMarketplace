using FreelancePlatform.Domain.Base;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class PortfolioItem : Entity<int>
{
    public Title Title { get; private set; }
    public Description Description { get; private set; }
    public ImageUrl ImageUrl { get; private set; }

    // Используется ORM при загрузке элемента портфолио из базы данных.
    private PortfolioItem() : base()
    {
        Title = null!;
        Description = null!;
        ImageUrl = null!;
    }

    public PortfolioItem(
        int id,
        Title title,
        Description description,
        ImageUrl imageUrl) : base(id)
    {
        Title = title;
        Description = description;
        ImageUrl = imageUrl;
    }
}
