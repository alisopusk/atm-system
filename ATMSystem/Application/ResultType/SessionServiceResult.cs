using System;

namespace Application.ResultType;

public abstract record SessionServiceResult
{
    private SessionServiceResult() { }

    public sealed record Success(Guid SessionId) : SessionServiceResult;

    public sealed record IncorrectCredentials() : SessionServiceResult;
}