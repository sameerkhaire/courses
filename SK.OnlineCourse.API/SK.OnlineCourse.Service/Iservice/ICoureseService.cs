using SK.OnlineCourse.Core.Entities;
using SK.OnlineCourse.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK.OnlineCourse.Service.Iservice
{
    public interface ICoureseService
    {
        Task<List<CourseModel>> GetAllCourseAsync(int? categoryId = null);
        Task<CourseDetailModel> GetCourseByIdAsync(int courseId);
        Task<List<CourseModel>> GetAllCourses();
    }
}
