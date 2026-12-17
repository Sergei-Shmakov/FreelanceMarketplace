using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class PortfolioItem : Entity<Guid>
{
    public Title Title { get; private set; }
    public Description Description { get; private set; }
    public ImageUrl ImageUrl { get; private set; }

    private PortfolioItem() : base()
    {
        Title = null!;
        Description = null!;
        ImageUrl = null!;
    }

    public PortfolioItem(Title title, Description description, ImageUrl imageUrl)
    {
        Title = title ?? throw new ArgumentNullValueException(nameof(title));
        Description = description ?? throw new ArgumentNullValueException(nameof(description));
        ImageUrl = imageUrl ?? throw new ArgumentNullValueException(nameof(imageUrl));
    }
}
