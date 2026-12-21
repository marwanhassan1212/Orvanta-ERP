
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orvanta.Services.Interfaces;
using Orvanta.ViewModels.AuditLogs;

namespace Orvanta.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuditLogController : Controller
    {
        private readonly IAuditLogQueryService _auditLogQueryService;

        public AuditLogController(IAuditLogQueryService auditLogQueryService)
        {
            _auditLogQueryService = auditLogQueryService;
        }

        public async Task<IActionResult> Index(AuditLogIndexViewModel model)
        {
            var result = await _auditLogQueryService.GetAllAsync(model);
            return View(result);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest();

            var auditLog = await _auditLogQueryService.GetDetailsAsync(id);
            if (auditLog == null)
                return NotFound();

            return View(auditLog);
        }
    }
}
