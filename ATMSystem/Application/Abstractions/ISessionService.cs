using System.Threading.Tasks;
using Application.ResultType;

namespace Application.Abstractions;

public interface ISessionService
{
    Task<SessionServiceResult> CreateUserSession(long accountNumber, long pinCode);

    Task<SessionServiceResult> CreateAdminSession(long passWord);
}