using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KrtBank.Accounts.Infrastructure.Persistence;

public class AccountsDbContextFactory : IDesignTimeDbContextFactory<AccountsDbContext>
{
    public AccountsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AccountsDbContext>();

        optionsBuilder.UseSqlite("Data Source=accounts.db");

        return new AccountsDbContext(optionsBuilder.Options);
    }
}
