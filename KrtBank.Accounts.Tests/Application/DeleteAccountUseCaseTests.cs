using KrtBank.Accounts.Application.UseCases;
using KrtBank.Accounts.Domain.Entities;
using KrtBank.Accounts.Tests.Fakes;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace KrtBank.Accounts.Tests.Application;

public class DeleteAccountUseCaseTests
{
    [Fact]
    public async Task Should_Delete_Account()
    {
        var repository = new FakeAccountRepository();
        var cache = new MemoryCache(new MemoryCacheOptions());
        var publisher = new FakeAccountEventPublisher();

        var account = new Account("Maria", "12345678900");
        await repository.AddAsync(account);

        var useCase = new DeleteAccountUseCase(repository, cache, publisher);

        await useCase.ExecuteAsync(account.Id);

        var deleted = await repository.GetByIdAsync(account.Id);

        Assert.Null(deleted);
    }
}
