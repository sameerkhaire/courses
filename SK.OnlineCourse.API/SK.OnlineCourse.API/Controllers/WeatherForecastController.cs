using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SK.OnlineCourse.Core.Entities;

namespace SK.OnlineCourse.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly OnlineCourseDbContext _context;
        public WeatherForecastController(ILogger<WeatherForecastController> logger,OnlineCourseDbContext onlineCourseDb)
        {
            _logger = logger;
            _context = onlineCourseDb;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IActionResult> Get()
        {
           return Ok(await _context.Courses.ToListAsync());
        }
    }
}
