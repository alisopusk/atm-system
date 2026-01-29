using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Abstractions;

public interface IAdminSessionRepository
{
    Task AddSession(AdminSession session);

    Task DeleteSession(AdminSession session);
}