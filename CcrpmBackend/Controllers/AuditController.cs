using Microsoft.AspNetCore.Mvc;
using CcrpmBackend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;

namespace CcrpmBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrator")] 
    public class AuditController : ControllerBase
    {
        private readonly CcrpmDbContext _context;

        public AuditController(CcrpmDbContext context)
        {
            _context = context;
        }

        // GET: api/Audit
        [HttpGet]
        public async Task<IActionResult> GetAuditLogs([FromQuery] string? search)
        {
            var query = _context.AuditLogs
                .Include(al => al.User)
                .OrderByDescending(al => al.Timestamp)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();
                query = query.Where(al => 
                    (al.User.FullName != null && al.User.FullName.ToLower().Contains(search)) ||
                    al.Action.ToLower().Contains(search) ||
                    al.EntityType.ToLower().Contains(search)
                );
            }
            
            var logs = await query
                .Take(50)
                .Select(al => new
                {
                    al.AuditLogID,
                    UserName = al.User.FullName ?? "Unknown",
                    al.EntityType,
                    al.Action,
                    al.Timestamp,
                    Details = al.Changes 
                })
                .ToListAsync();

            return Ok(logs);
        }
    }
}