using KrtBank.Accounts.Domain.Enums;

namespace KrtBank.Accounts.Application.DTOs;

public record AccountResponse(
    Guid Id,
    string HolderName,
    string Cpf,
    AccountStatus Status
);
