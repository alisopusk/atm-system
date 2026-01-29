using System;

namespace Domain.Entities;

public class AdminSession
{
    public AdminSession(Guid id)
    {
        Id = id;
    }
    
    public Guid Id { get; private set; }
}