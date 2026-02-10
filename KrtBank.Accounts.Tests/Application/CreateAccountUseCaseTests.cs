using KrtBank.Accounts.Application.DTOs;
using KrtBank.Accounts.Application.UseCases;
using KrtBank.Accounts.Tests.Fakes;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace KrtBank.Accounts.Tests.Application;

public class CreateAccountUseCaseTests
{
    [Fact]
    public async Task Should_Create_Account()
    {
        var repository = new FakeAccountRepository();
        var publisher = new FakeAccountEventPublisher();

        var useCase = new CreateAccountUseCase(repository, publisher);

        var request = new CreateAccountRequest("Maria", "12345678900");

        var result = await useCase.ExecuteAsync(request);

        Assert.NotNull(result);
        Assert.Equal("Maria", result.HolderName);
    }
}
