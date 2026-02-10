using KrtBank.Accounts.Application.Interfaces;
using KrtBank.Accounts.Domain.Entities;

namespace KrtBank.Accounts.Tests.Fakes;

public class FakeAccountRepository : IAccountRepository
{
    private readonly List<Account> _accounts = new();

    public Task AddAsync(Account account)
    {
        _accounts.Add(account);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Account account)
    {
        _accounts.Remove(account);
        return Task.CompletedTask;
    }

    public Task<Account?> GetByCpfAsync(string cpf)
    {
        var account = _accounts.FirstOrDefault(x => x.Cpf == cpf);
        return Task.FromResult(account);
    }

    public Task<Account?> GetByIdAsync(Guid id)
    {
        var account = _accounts.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(account);
    }

    public Task UpdateAsync(Account account)
    {
        return Task.CompletedTask;
    }
}
