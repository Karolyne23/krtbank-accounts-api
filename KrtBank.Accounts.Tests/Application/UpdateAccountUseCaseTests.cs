using KrtBank.Accounts.Application.DTOs;
using KrtBank.Accounts.Application.UseCases;
using KrtBank.Accounts.Domain.Entities;
using KrtBank.Accounts.Tests.Fakes;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace KrtBank.Accounts.Tests.Application;

public class UpdateAccountUseCaseTests
{
    [Fact]
    public async Task Should_Update_Account()
    {
        var repository = new FakeAccountRepository();
        var cache = new MemoryCache(new MemoryCacheOptions());
        var publisher = new FakeAccountEventPublisher();

        var account = new Account("Maria", "12345678900");
        await repository.AddAsync(account);

        var useCase = new UpdateAccountUseCase(repository, cache, publisher);

        var request = new UpdateAccountRequest("Maria Silva", "12345678900");

        var result = await useCase.ExecuteAsync(account.Id, request);

        Assert.Equal("Maria Silva", result.HolderName);
    }
}
