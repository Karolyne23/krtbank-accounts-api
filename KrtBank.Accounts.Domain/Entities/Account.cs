using KrtBank.Accounts.Domain.Enums;

namespace KrtBank.Accounts.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public string HolderName { get; private set; } = string.Empty;
    public string Cpf { get; private set; } = string.Empty;
    public AccountStatus Status { get; private set; }

    protected Account() { } 

    public Account(string holderName, string cpf)
    {
        if (string.IsNullOrWhiteSpace(holderName))
            throw new ArgumentException("Holder name is required.");

        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("CPF is required.");

        Id = Guid.NewGuid();
        HolderName = holderName.Trim();
        Cpf = cpf.Trim();
        Status = AccountStatus.Active;
    }

    public void UpdateHolderName(string holderName)
    {
        if (string.IsNullOrWhiteSpace(holderName))
            throw new ArgumentException("Holder name is required.");

        HolderName = holderName.Trim();
    }

    public void UpdateCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("CPF is required.");

        Cpf = cpf.Trim();
    }

    public void Activate() => Status = AccountStatus.Active;

    public void Inactivate() => Status = AccountStatus.Inactive;
}
