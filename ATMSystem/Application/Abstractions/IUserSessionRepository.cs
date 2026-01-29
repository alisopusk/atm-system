using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Abstractions;

public interface IUserSessionRepository
{
    Task AddSession(UserSession session);

    Task DeleteSession(UserSession session);
}