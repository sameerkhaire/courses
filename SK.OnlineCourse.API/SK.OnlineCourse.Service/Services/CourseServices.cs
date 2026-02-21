using SK.OnlineCourse.Core.Models;
using SK.OnlineCourse.Data.Repository;
using SK.OnlineCourse.Service.Iservice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK.OnlineCourse.Service.Services
{
    public class CourseServices : ICoureseService
    {
        private readonly ICourseRepo _courseRepo;
        public CourseServices(ICourseRepo courseRepo)
        {
            _courseRepo = courseRepo;
        }
        public async Task<List<CourseModel>> GetAllCourseAsync(int? categoryId = null)
        {
            return await _courseRepo.GetAllCourseAsync(categoryId);
        }

        public async Task<List<CourseModel>> GetAllCourses()
        {
            var data= await _courseRepo.GetAllCourses();
            return data.Select(x=>new CourseModel {
                Title = x.Title,
                Description=x.Description,
                Price=x.Price,
                CourseType=x.CourseType,
                SeatsAvailable = x.SeatsAvailable,
                Duration = x.Duration,
                StartDate=x.StartDate,
                EndDate = x.EndDate,
                Thumbnail=x.Thumbnail,
                CategoryId=x.CategoryId,
                CourseId=x.CourseId
            }).ToList();
        }

        public async Task<CourseDetailModel> GetCourseByIdAsync(int courseId)
        {
            return await _courseRepo.GetCourseByIdAsync(courseId);
        }
    }
}
