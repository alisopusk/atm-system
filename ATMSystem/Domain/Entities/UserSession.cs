using System;
using Domain.ValueObject;

namespace Domain.Entities;

public class UserSession
{
    public UserSession(Guid id, AccountNumber account)
    {
        Id = id;
        AccountNumber = account ?? throw new ArgumentNullException(nameof(account));
    }
    
    public Guid Id { get; private set; }

    public AccountNumber AccountNumber { get; private set; }
}