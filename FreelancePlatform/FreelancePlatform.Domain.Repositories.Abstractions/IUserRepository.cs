using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions.Base;

namespace FreelancePlatform.Domain.Repositories.Abstractions;

public interface IUserRepository : IRepository<User, int>
{
}
