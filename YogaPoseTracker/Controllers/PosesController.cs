using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YogaPoseTracker.Data;
using YogaPoseTracker.Models;


namespace YogaPoseTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PosesController : ControllerBase
    {

        // A field to hold the database context, which allows the controller to interact with the database.
        // Reaonly means that the field can only be assigned a value during initialization or in the constructor,
        // ensuring that it cannot be changed later in the code.
        // _context is a common naming convention for private fields in C# that represent dependencies or services used by the class.
        // The underscore prefix indicates that it is a private field,
        // and context indicates that it holds the database context instance.
        private readonly YogaTrackerContext _context;


        // The constructor of the PosesController class takes a YogaTrackerContext parameter named context.
        // .Net injects YogaTrackerContext into the controller, allowing the controller to access the database.
        public PosesController(YogaTrackerContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllPoses()
        {
            var allPoses = await _context.Poses.ToListAsync();
            return Ok(allPoses);
        }

        [HttpGet("random")]
        public async Task<IActionResult> GetRandomPose()
        {
            var count = await _context.Poses.CountAsync();
            if (count == 0) return NotFound();

            var randomIndex = new Random().Next(count);

            var randomPose = await _context.Poses.Skip(randomIndex).FirstOrDefaultAsync();
            return Ok(randomPose);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPoseById(int id)
        {
            var onePose = await _context.Poses.FirstOrDefaultAsync(p => p.Id == id);
            if (onePose == null) return NotFound();
            return Ok(onePose);
        }

       
    }
}
