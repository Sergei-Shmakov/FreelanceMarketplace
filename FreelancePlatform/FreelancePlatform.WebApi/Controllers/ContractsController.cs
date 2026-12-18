using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreelancePlatform.WebApi.Controllers;

[ApiController]
[Route("api/contracts")]
[Authorize(Roles = nameof(UserRole.Client))]
public sealed class ContractsController(IContractService contractService) : ControllerBase
{
    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var contract = await contractService.CompleteAsync(
            id,
            User.GetUserId(),
            cancellationToken);

        return Ok(contract);
    }
}
