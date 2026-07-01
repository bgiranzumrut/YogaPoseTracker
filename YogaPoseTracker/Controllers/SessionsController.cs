using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YogaPoseTracker.Data;
using YogaPoseTracker.Models;
using YogaPoseTracker.DTOs;

namespace YogaPoseTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionsController : ControllerBase
    {
        private readonly YogaTrackerContext _context;

        public SessionsController(YogaTrackerContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task <IActionResult> CreateSession(CreateSessionDto dto)
        {
            // Build a Session from the DTO
            var session = new Session
            {
                PoseId = dto.PoseId,
                Date = dto.Date,
                DurationSeconds = dto.DurationSeconds,
                Completed = dto.Completed,
                Notes = dto.Notes
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();
            return Ok(session);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSessions()
        {
            var sessions = await _context.Sessions
                .Include(s => s.Pose)
                .ToListAsync();
            return Ok(sessions);
        }
    }
}
