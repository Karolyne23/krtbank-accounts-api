namespace KrtBank.Accounts.Application.Events;

public interface IAccountEventPublisher
{
    Task PublishAccountCreated(Guid accountId);
    Task PublishAccountUpdated(Guid accountId);
    Task PublishAccountDeleted(Guid accountId);
}
