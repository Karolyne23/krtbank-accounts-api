using KrtBank.Accounts.Application.Events;

namespace KrtBank.Accounts.Infrastructure.Events;

public class ConsoleAccountEventPublisher : IAccountEventPublisher
{
    public Task PublishAccountCreated(Guid accountId)
    {
        Console.WriteLine($"[EVENT] Account Created: {accountId}");
        return Task.CompletedTask;
    }

    public Task PublishAccountUpdated(Guid accountId)
    {
        Console.WriteLine($"[EVENT] Account Updated: {accountId}");
        return Task.CompletedTask;
    }

    public Task PublishAccountDeleted(Guid accountId)
    {
        Console.WriteLine($"[EVENT] Account Deleted: {accountId}");
        return Task.CompletedTask;
    }
}
