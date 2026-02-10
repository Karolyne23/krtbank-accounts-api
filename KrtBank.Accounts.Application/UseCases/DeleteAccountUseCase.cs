using KrtBank.Accounts.Application.Interfaces;
using KrtBank.Accounts.Application.Events;
using Microsoft.Extensions.Caching.Memory;

namespace KrtBank.Accounts.Application.UseCases;

public class DeleteAccountUseCase
{
    private readonly IAccountRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly IAccountEventPublisher _publisher;

    public DeleteAccountUseCase(
        IAccountRepository repository,
        IMemoryCache cache,
        IAccountEventPublisher publisher)
    {
        _repository = repository;
        _cache = cache;
        _publisher = publisher;
    }

    public async Task ExecuteAsync(Guid id)
    {
        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            throw new KeyNotFoundException("Account not found.");

        await _repository.DeleteAsync(account);

        _cache.Remove($"account:{id}");

        await _publisher.PublishAccountDeleted(id);
    }
}
