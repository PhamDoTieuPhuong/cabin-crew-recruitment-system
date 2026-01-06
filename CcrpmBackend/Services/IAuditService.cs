using System.Threading.Tasks;
using CcrpmBackend.Models;
using System.Security.Claims;

namespace CcrpmBackend.Services
{
    public interface IAuditService
    {
        Task LogActionAsync(ClaimsPrincipal user, string entityType, int entityId, string action, object changes);
    }
}