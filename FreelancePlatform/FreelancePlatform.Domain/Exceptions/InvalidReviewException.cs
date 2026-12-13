using FreelancePlatform.Domain.Base;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Исключение, возникающее при нарушении правил создания или добавления отзыва.
/// </summary>
public class InvalidReviewException(string message) : DomainException(message)
{
}
