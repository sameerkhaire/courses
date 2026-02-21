using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SK.OnlineCourse.Core.Models;
using SK.OnlineCourse.Service.Iservice;

namespace SK.OnlineCourse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseController : ControllerBase
    {
        private readonly ICoureseService _coureseService;
        public CourseController(ICoureseService coureseService)
        {
            _coureseService = coureseService;
        }
        [HttpGet("GetAllCourses")]
        //[Authorize(Policy = "Api.Read")]
        public async Task<IActionResult> GetAllCourses()
        {
            return Ok(await _coureseService.GetAllCourses());
        }
        [HttpGet("GetCourseById/{categoryId:int}")]
        public async Task<List<CourseModel>> GetAllCourseAsync(int? categoryId = null)
        {
            return await _coureseService.GetAllCourseAsync(categoryId);
        }
        [HttpGet("GetCourseDetailById/{courseId:int}")]
        public async Task<IActionResult> GetCourseByIdAsync(int courseId)
        {
            var course = await _coureseService.GetCourseByIdAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);

        }
    }
}
