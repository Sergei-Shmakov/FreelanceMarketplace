using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;
namespace FreelancePlatform.ValueObjects.Objects;
public sealed class UserName : ValueObject<string>
{
    public UserName(string value) : base(new UserNameValidator(), value?.Trim()!) { }
}