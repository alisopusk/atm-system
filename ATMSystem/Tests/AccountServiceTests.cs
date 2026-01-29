using System.Threading.Tasks;
using Application.Abstractions;
using Application.ResultType;
using Application.Services;
using Domain.Entities;
using Domain.ValueObject;
using NSubstitute;
using Xunit;

namespace Tests;

public class AccountServiceTests
{
    [Fact]
    public async Task Withdraw_WithSufficientBalance_ShouldUpdateBalance()
    {
        // Arrange
        var accountNumber = new AccountNumber(1001);
        var initBalance = new Money(1000);
        var pinCode = new PinCode(1234);
        var withdraw = new Money(500);
        var expectBalance = new Money(500);

        var account = new Account(accountNumber, pinCode, initBalance);

        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ITransactionRepository transactionRepo = Substitute.For<ITransactionRepository>();

        accountRepo.FindByAccountNumber(accountNumber.Value).Returns(account);

        var accountService = new AccountService(accountRepo, transactionRepo);

        // Act
        AccountServiceResult result = await accountService.Withdraw(accountNumber.Value, withdraw.Value);

        // Assert
        Assert.IsType<AccountServiceResult.SuccessWithdraw>(result);
        await accountRepo.Received(1).UpdateAccount(Arg.Is<Account>(a => a.Balance.Value == expectBalance.Value));
    }

    [Fact]
    public async Task Withdraw_WithInsufficientBalance_ShouldNotUpdateBalance()
    {
        // Arrange
        var accountNumber = new AccountNumber(1001);
        var initBalance = new Money(1000);
        var pinCode = new PinCode(1234);
        var withdraw = new Money(2000);

        var account = new Account(accountNumber, pinCode, initBalance);

        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ITransactionRepository transactionRepo = Substitute.For<ITransactionRepository>();

        accountRepo.FindByAccountNumber(accountNumber.Value).Returns(account);

        var accountService = new AccountService(accountRepo, transactionRepo);

        // Act
        AccountServiceResult result = await accountService.Withdraw(accountNumber.Value, withdraw.Value);

        // Assert
        Assert.IsType<AccountServiceResult.InsufficientFunds>(result);
        await accountRepo.DidNotReceive().UpdateAccount(Arg.Any<Account>());
    }

    [Fact]
    public async Task Deposit_ShouldUpdateBalance()
    {
        // Arrange
        var accountNumber = new AccountNumber(1001);
        var initBalance = new Money(1000);
        var pinCode = new PinCode(1234);
        var deposit = new Money(500);
        var expectBalance = new Money(1500);

        var account = new Account(accountNumber, pinCode, initBalance);

        IAccountRepository accountRepo = Substitute.For<IAccountRepository>();
        ITransactionRepository transactionRepo = Substitute.For<ITransactionRepository>();

        accountRepo.FindByAccountNumber(accountNumber.Value).Returns(account);

        var accountService = new AccountService(accountRepo, transactionRepo);

        // Act
        AccountServiceResult result = await accountService.Deposit(accountNumber.Value, deposit.Value);

        // Assert
        Assert.IsType<AccountServiceResult.SuccessDeposit>(result);
        await accountRepo.Received(1).UpdateAccount(Arg.Is<Account>(a => a.Balance.Value == expectBalance.Value));
    }
}