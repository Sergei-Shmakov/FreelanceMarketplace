using System.Text.RegularExpressions;
using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class EmailValidator : IValidator<string>
{
    public const int MAX_LENGTH = 320;
    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new EmptyValueException(nameof(EmailValidator));
        if (value.Length > MAX_LENGTH) throw new ValueTooLongException(nameof(EmailValidator), MAX_LENGTH);
        if (!EmailPattern.IsMatch(value)) throw new InvalidEmailException();
    }
}