using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities;

namespace DataAccess.InMemory.Repositories;

public class UserSessionRepository : IUserSessionRepository
{
    private readonly List<UserSession> _userSessions = new();

    public Task AddSession(UserSession? session)
    {
        ArgumentNullException.ThrowIfNull(session);

        _userSessions.Add(session);

        return Task.CompletedTask;
    }

    public Task DeleteSession(UserSession session)
    {
        _userSessions.Remove(session);
        return Task.CompletedTask;
    }
}