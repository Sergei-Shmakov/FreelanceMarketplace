namespace FreelancePlatform.ValueObjects.Base;
/// <summary>Определяет проверку значения объекта.</summary>
public interface IValidator<in T>
{
    void Validate(T value);
}