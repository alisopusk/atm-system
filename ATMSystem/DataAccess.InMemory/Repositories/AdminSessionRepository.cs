using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities;

namespace DataAccess.InMemory.Repositories;

public class AdminSessionRepository : IAdminSessionRepository
{
    private readonly List<AdminSession> _adminSessions = new();

    public Task AddSession(AdminSession? session)
    {
        ArgumentNullException.ThrowIfNull(session);

        _adminSessions.Add(session);
        return Task.CompletedTask;
    }

    public Task DeleteSession(AdminSession session)
    {
        _adminSessions.Remove(session);
        return Task.CompletedTask;
    }
}