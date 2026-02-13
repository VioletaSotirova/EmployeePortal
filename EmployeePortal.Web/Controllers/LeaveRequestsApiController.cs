using EmployeePortal.Data;
using EmployeePortal.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeePortal.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authenticated user; remove if you want it public
    public class LeaveRequestsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /api/LeaveRequestsApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetAll()
        {
            var leaveRequests = await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.Employee)
                .ToListAsync();

            return Ok(leaveRequests);
        }

        // GET: /api/LeaveRequestsApi/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LeaveRequest>> GetById(int id)
        {
            var leaveRequest = await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .Include(lr => lr.Employee)
                .FirstOrDefaultAsync(lr => lr.Id == id);

            if (leaveRequest == null)
            {
                return NotFound();
            }

            return Ok(leaveRequest);
        }
    }
}

