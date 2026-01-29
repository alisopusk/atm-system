using System;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.ResultType;
using Domain.Entities;
using Domain.ValueObject;

namespace Application.Services;

public class SessionService : ISessionService
{
    private readonly IUserSessionRepository _userSessionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IAdminSessionRepository _adminSessionRepository;
    private readonly AdminConfig _adminPassword;

    public SessionService(IUserSessionRepository userSessionRepository, IAccountRepository accountRepository, IAdminSessionRepository adminSessionRepository, AdminConfig adminPassword)
    {
        _userSessionRepository = userSessionRepository;
        _accountRepository = accountRepository;
        _adminSessionRepository = adminSessionRepository;
        _adminPassword = adminPassword;
    }

    public async Task<SessionServiceResult> CreateUserSession(long accountNumber, long pinCode)
    {
        Account? account = await _accountRepository.FindByAccountNumber(accountNumber);
        if ((account != null && !account.VerifyPin(new PinCode(pinCode))) || account == null)
        {
            return new SessionServiceResult.IncorrectCredentials();
        }

        var sessionId = Guid.NewGuid();
        await _userSessionRepository.AddSession(new UserSession(sessionId, account.AccountNumber));
        return new SessionServiceResult.Success(sessionId);
    }

    public async Task<SessionServiceResult> CreateAdminSession(long passWord)
    {
        if (passWord != _adminPassword.AdminPassword)
        {
            return new SessionServiceResult.IncorrectCredentials();
        }

        var sessionId = Guid.NewGuid();
        await _adminSessionRepository.AddSession(new AdminSession(sessionId));
        return new SessionServiceResult.Success(sessionId);
    }
}