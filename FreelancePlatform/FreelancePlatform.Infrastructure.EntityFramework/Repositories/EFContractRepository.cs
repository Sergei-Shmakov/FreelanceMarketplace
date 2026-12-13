using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class EFContractRepository(ApplicationDbContext context)
    : EFRepository<Contract, int>(context), IContractRepository
{
    private readonly DbSet<Contract> _contracts = context.Set<Contract>();

    public override Task<Contract?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _contracts
            .Include(contract => contract.Order)
            .Include(contract => contract.Client)
            .Include(contract => contract.Freelancer)
            .FirstOrDefaultAsync(contract => contract.Id == id, cancellationToken);
    }

    public override async Task<bool> UpdateAsync(
        Contract contract,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);

        if (context.Entry(contract).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Нельзя обновить контракт, который не отслеживается текущим DbContext. " +
                "Сначала получите контракт через GetByIdAsync этого репозитория, " +
                "измените его и вызовите UpdateAsync.");
        }

        return await context.SaveChangesAsync(cancellationToken) > 0;
    }
}
