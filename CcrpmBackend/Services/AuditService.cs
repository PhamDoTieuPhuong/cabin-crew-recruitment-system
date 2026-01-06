using System.Threading.Tasks;
using CcrpmBackend.Models;
using CcrpmBackend.Data;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace CcrpmBackend.Services
{
    public class AuditService : IAuditService
    {
        private readonly CcrpmDbContext _context;
        private readonly ILogger<AuditService> _logger;

        public AuditService(CcrpmDbContext context, ILogger<AuditService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogActionAsync(ClaimsPrincipal user, string entityType, int entityId, string action, object changes)
        {
            try
            {
                var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdClaim, out int userId))
                {
                    _logger.LogWarning("Audit failed: User ID not found or invalid.");
                    return;
                }

                var log = new AuditLog
                {
                    UserID = userId,
                    EntityType = entityType,
                    EntityID = entityId,
                    Action = action,
                    Changes = JsonSerializer.Serialize(changes, new JsonSerializerOptions { WriteIndented = true }),
                    Timestamp = DateTime.UtcNow
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write audit log for {EntityType} {EntityID}", entityType, entityId);
            }
        }
    }
}