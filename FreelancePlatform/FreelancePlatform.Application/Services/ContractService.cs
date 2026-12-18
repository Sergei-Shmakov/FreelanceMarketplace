using AutoMapper;
using FreelancePlatform.Application.DTOs.Contracts;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Repositories.Abstractions;

namespace FreelancePlatform.Application.Services;

public sealed class ContractService(
    IContractRepository contractRepository,
    IMapper mapper) : IContractService
{
    public async Task<ContractDto> CompleteAsync(
        Guid contractId,
        Guid clientId,
        CancellationToken cancellationToken)
    {
        var contract = await contractRepository.GetByIdAsync(contractId, cancellationToken)
            ?? throw new KeyNotFoundException($"Контракт с ID={contractId} не найден.");

        if (contract.Client.Id != clientId)
            throw new UnauthorizedAccessException("Завершить контракт может только заказчик этого контракта.");

        contract.Complete();

        if (!await contractRepository.UpdateAsync(contract, cancellationToken))
            throw new InvalidOperationException("Не удалось сохранить завершение контракта.");

        return mapper.Map<ContractDto>(contract);
    }
}
