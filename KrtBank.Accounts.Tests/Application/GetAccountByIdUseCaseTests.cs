using KrtBank.Accounts.Application.UseCases;
using KrtBank.Accounts.Domain.Entities;
using KrtBank.Accounts.Tests.Fakes;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace KrtBank.Accounts.Tests.Application;

public class GetAccountByIdUseCaseTests
{
    [Fact]
    public async Task Should_Return_Account_When_Exists()
    {
        var repository = new FakeAccountRepository();
        var cache = new MemoryCache(new MemoryCacheOptions());

        var account = new Account("Maria", "12345678900");
        await repository.AddAsync(account);

        var useCase = new GetAccountByIdUseCase(repository, cache);

        var result = await useCase.ExecuteAsync(account.Id);

        Assert.NotNull(result);
        Assert.Equal("Maria", result!.HolderName);
    }

    [Fact]
    public async Task Should_Return_Null_When_Not_Exists()
    {
        var repository = new FakeAccountRepository();
        var cache = new MemoryCache(new MemoryCacheOptions());

        var useCase = new GetAccountByIdUseCase(repository, cache);

        var result = await useCase.ExecuteAsync(Guid.NewGuid());

        Assert.Null(result);
    }
}
