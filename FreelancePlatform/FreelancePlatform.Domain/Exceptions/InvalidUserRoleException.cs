using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает, когда пользователь пытается выполнить операцию,
/// не соответствующую его доменной роли.
/// </summary>
public sealed class InvalidUserRoleException : DomainException
{
    public UserRole ActualRole { get; }
    public UserRole RequiredRole { get; }
    public string Operation { get; }

    public InvalidUserRoleException(
        UserRole actualRole,
        UserRole requiredRole,
        string operation)
        : base(
            $"Для операции «{operation}» требуется роль «{requiredRole}». " +
            $"Фактическая роль пользователя: «{actualRole}».")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operation);
        ActualRole = actualRole;
        RequiredRole = requiredRole;
        Operation = operation;
    }
}
