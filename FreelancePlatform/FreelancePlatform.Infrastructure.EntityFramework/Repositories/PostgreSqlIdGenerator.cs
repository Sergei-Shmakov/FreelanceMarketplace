using FreelancePlatform.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class PostgreSqlIdGenerator(ApplicationDbContext context) : IIdGenerator
{
    public Task<int> NextIdAsync(CancellationToken cancellationToken)
    {
        return context.Database
            .SqlQueryRaw<int>(
                """SELECT nextval('"FreelancePlatform_Id_seq"')::integer AS "Value" """)
            .SingleAsync(cancellationToken);
    }
}
