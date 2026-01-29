using Domain.ResultType;
using Domain.ValueObject;

namespace Domain.Entities;

public class Account
{
    public Account(AccountNumber accountNumber, PinCode code, Money balance)
    {
        AccountNumber = accountNumber;
        Code = code;
        Balance = balance;
    }
    
    public AccountNumber AccountNumber { get; }

    public PinCode Code { get; }

    public Money Balance { get; private set; }

    public bool VerifyPin(PinCode pinCode)
    {
        return pinCode.Value == Code.Value;
    }

    public AccountResult Deposit(Money amount)
    {
        if (amount.Value < 0)
        {
            return new AccountResult.InvalidAmount();
        }

        Balance = new Money(Balance.Value + amount.Value);
        return new AccountResult.Success();
    }

    public AccountResult Withdraw(Money amount)
    {
        if (amount.Value < 0)
        {
            return new AccountResult.InvalidAmount();
        }

        if (Balance.Value < amount.Value)
        {
            return new AccountResult.InsufficientFunds();
        }

        Balance = new Money(Balance.Value - amount.Value);
        return new AccountResult.Success();
    }

    public void ApplyChanges(Money balance)
    {
        Balance = balance;
    }
}