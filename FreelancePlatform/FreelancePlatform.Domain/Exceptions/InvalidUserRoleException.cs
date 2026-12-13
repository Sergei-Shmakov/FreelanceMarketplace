using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает, когда пользователь пытается выполнить операцию,
/// не соответствующую его доменной роли.
/// </summary>
public sealed class InvalidUserRoleException(
    UserRole actualRole,
    UserRole requiredRole,
    string operation)
    : DomainException(
        $"Для операции «{operation}» требуется роль «{requiredRole}». " +
        $"Фактическая роль пользователя: «{actualRole}».")
{
}
