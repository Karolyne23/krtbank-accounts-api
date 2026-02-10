using KrtBank.Accounts.Application.DTOs;
using KrtBank.Accounts.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace KrtBank.Accounts.Application.UseCases;

public class GetAccountByIdUseCase
{
    private readonly IAccountRepository _repository;
    private readonly IMemoryCache _cache;

    public GetAccountByIdUseCase(
        IAccountRepository repository,
        IMemoryCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<AccountResponse?> ExecuteAsync(Guid id)
    {
        var cacheKey = $"account_{id}";

        if (_cache.TryGetValue(cacheKey, out AccountResponse cachedAccount))
        {
            return cachedAccount;
        }

        var account = await _repository.GetByIdAsync(id);

        if (account is null)
            return null;

        var response = new AccountResponse(
            account.Id,
            account.HolderName,
            account.Cpf,
            account.Status
        );

        _cache.Set(cacheKey, response, TimeSpan.FromHours(24));

        return response;
    }
}
