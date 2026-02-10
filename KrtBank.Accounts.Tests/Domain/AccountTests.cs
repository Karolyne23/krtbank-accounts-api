using KrtBank.Accounts.Domain.Enums;
using KrtBank.Accounts.Domain.Entities;
using Xunit;

namespace KrtBank.Accounts.Tests.Domain;

public class AccountTests
{
    [Fact]
    public void CreateAccount_ShouldCreateWithActiveStatus()
    {
        var account = new Account("Maria", "12345678900");

        Assert.NotEqual(Guid.Empty, account.Id);
        Assert.Equal("Maria", account.HolderName);
        Assert.Equal("12345678900", account.Cpf);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void CreateAccount_WhenHolderNameIsEmpty_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new Account("", "12345678900"));
    }

    [Fact]
    public void CreateAccount_WhenCpfIsEmpty_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new Account("Maria", ""));
    }
}
