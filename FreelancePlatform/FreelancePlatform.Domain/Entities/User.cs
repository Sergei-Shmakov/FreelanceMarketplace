using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class User : Entity<Guid>
{
    private readonly List<Skill> _skills = [];
    private readonly List<PortfolioItem> _portfolio = [];
    private readonly List<Review> _reviews = [];

    public UserName Name { get; private set; }
    public Email Email { get; private set; }
    public PasswordHash PasswordHash { get; private set; }
    public UserRole Role { get; private set; }

    public IReadOnlyCollection<Skill> Skills => _skills.AsReadOnly();
    public IReadOnlyCollection<PortfolioItem> Portfolio => _portfolio.AsReadOnly();
    public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();

    public decimal Rating =>
        _reviews.Count == 0
            ? 0m
            : Math.Round(_reviews.Average(x => (decimal)x.Rating.Value), 2);

    private User() : base()
    {
        Name = null!;
        Email = null!;
        PasswordHash = null!;
    }

    public User(
        UserName name,
        Email email,
        PasswordHash passwordHash,
        UserRole role)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        PasswordHash = passwordHash ?? throw new ArgumentNullValueException(nameof(passwordHash));
        Role = role;
    }

    public void AddSkill(Skill skill)
    {
        if (skill is null)
            throw new ArgumentNullValueException(nameof(skill));

        EnsureFreelancerRole("добавление навыка");
        _skills.Add(skill);
    }

    public void AddPortfolioItem(PortfolioItem item)
    {
        if (item is null)
            throw new ArgumentNullValueException(nameof(item));

        EnsureFreelancerRole("добавление элемента портфолио");
        _portfolio.Add(item);
    }

    public void AddReview(Review review)
    {
        if (review is null)
            throw new ArgumentNullValueException(nameof(review));

        if (review.TargetUser.Id != Id)
        {
            throw new InvalidReviewException(
                $"Отзыв №{review.Id} адресован пользователю №{review.TargetUser.Id}, " +
                $"а не пользователю №{Id}.",
                review.Contract.Id,
                review.Reviewer.Id,
                review.TargetUser.Id);
        }

        if (_reviews.Any(existing =>
                existing.Contract.Id == review.Contract.Id &&
                existing.Reviewer.Id == review.Reviewer.Id))
        {
            throw new InvalidReviewException(
                $"Пользователь №{review.Reviewer.Id} уже оставил отзыв " +
                $"по контракту №{review.Contract.Id}.",
                review.Contract.Id,
                review.Reviewer.Id,
                review.TargetUser.Id);
        }

        _reviews.Add(review);
    }

    private void EnsureFreelancerRole(string operation)
    {
        if (Role != UserRole.Freelancer)
            throw new InvalidUserRoleException(Id, Role, UserRole.Freelancer, operation);
    }
}
