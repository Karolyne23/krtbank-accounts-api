using KrtBank.Accounts.Application.DTOs;
using KrtBank.Accounts.Application.Interfaces;
using KrtBank.Accounts.Application.Events;
using Microsoft.Extensions.Caching.Memory;

namespace KrtBank.Accounts.Application.UseCases;

public class UpdateAccountUseCase
{
    private readonly IAccountRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly IAccountEventPublisher _publisher;

    public UpdateAccountUseCase(
        IAccountRepository repository,
        IMemoryCache cache,
        IAccountEventPublisher publisher)
    {
        _repository = repository;
        _cache = cache;
        _publisher = publisher;
    }

    public async Task<AccountResponse> ExecuteAsync(Guid id, UpdateAccountRequest request)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new KeyNotFoundException("Account not found.");

        var existingCpf = await _repository.GetByCpfAsync(request.Cpf);

        if (existingCpf is not null && existingCpf.Id != id)
            throw new InvalidOperationException("An account with this CPF already exists.");

        account.UpdateHolderName(request.HolderName);
        account.UpdateCpf(request.Cpf);

        await _repository.UpdateAsync(account);

        _cache.Remove($"account:{id}");

        await _publisher.PublishAccountUpdated(id);

        return new AccountResponse(
            account.Id,
            account.HolderName,
            account.Cpf,
            account.Status
        );
    }
}
