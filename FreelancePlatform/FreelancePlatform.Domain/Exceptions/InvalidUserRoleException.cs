using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает, когда пользователь пытается выполнить операцию,
/// не соответствующую его доменной роли.
/// </summary>
public sealed class InvalidUserRoleException : DomainException
{
    public Guid UserId { get; }
    public UserRole ActualRole { get; }
    public UserRole RequiredRole { get; }
    public string Operation { get; }

    public InvalidUserRoleException(
        Guid userId,
        UserRole actualRole,
        UserRole requiredRole,
        string operation)
        : base(
            $"Пользователь №{userId} не может выполнить операцию «{operation}». " +
            $"Требуемая роль: «{requiredRole}». Фактическая роль: «{actualRole}».")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operation);
        UserId = userId;
        ActualRole = actualRole;
        RequiredRole = requiredRole;
        Operation = operation;
    }
}
