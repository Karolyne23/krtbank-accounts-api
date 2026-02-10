using KrtBank.Accounts.Domain.Entities;

namespace KrtBank.Accounts.Application.Interfaces;

public interface IAccountRepository
{
    Task AddAsync(Account account);
    Task<Account?> GetByIdAsync(Guid id);
    Task<Account?> GetByCpfAsync(string cpf);
    Task UpdateAsync(Account account);
    Task DeleteAsync(Account account);
}
