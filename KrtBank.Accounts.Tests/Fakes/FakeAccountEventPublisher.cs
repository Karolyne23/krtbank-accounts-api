using KrtBank.Accounts.Application.Events;

namespace KrtBank.Accounts.Tests.Fakes;

public class FakeAccountEventPublisher : IAccountEventPublisher
{
    public Task PublishAccountCreated(Guid accountId)
        => Task.CompletedTask;

    public Task PublishAccountUpdated(Guid accountId)
        => Task.CompletedTask;

    public Task PublishAccountDeleted(Guid accountId)
        => Task.CompletedTask;
}
