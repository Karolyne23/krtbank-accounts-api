using KrtBank.Accounts.Application.Interfaces;
using KrtBank.Accounts.Domain.Entities;
using KrtBank.Accounts.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KrtBank.Accounts.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AccountsDbContext _context;

    public AccountRepository(AccountsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Account account)
    {
        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();
    }

    public async Task<Account?> GetByIdAsync(Guid id)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Account?> GetByCpfAsync(string cpf)
    {
        return await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Cpf == cpf);
    }

    public async Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Account account)
    {
        _context.Accounts.Remove(account);
        await _context.SaveChangesAsync();
    }
}
