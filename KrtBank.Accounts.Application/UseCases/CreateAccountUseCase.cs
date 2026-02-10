using KrtBank.Accounts.Application.DTOs;
using KrtBank.Accounts.Application.Interfaces;
using KrtBank.Accounts.Domain.Entities;
using KrtBank.Accounts.Application.Events;

namespace KrtBank.Accounts.Application.UseCases;

public class CreateAccountUseCase
{
    private readonly IAccountRepository _repository;
    private readonly IAccountEventPublisher _publisher;

    public CreateAccountUseCase(
        IAccountRepository repository,
        IAccountEventPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task<AccountResponse> ExecuteAsync(CreateAccountRequest request)
    {
        var existingAccount = await _repository.GetByCpfAsync(request.Cpf);

        if (existingAccount is not null)
            throw new InvalidOperationException("An account with this CPF already exists.");

        var account = new Account(request.HolderName, request.Cpf);

        await _repository.AddAsync(account);

        await _publisher.PublishAccountCreated(account.Id);

        return new AccountResponse(
            account.Id,
            account.HolderName,
            account.Cpf,
            account.Status
        );
    }
}
