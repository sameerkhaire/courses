using SK.OnlineCourse.Core.Entities;
using SK.OnlineCourse.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK.OnlineCourse.Data.Repository
{
    public interface ICourseRepo
    {
        Task<List<CourseModel>> GetAllCourseAsync(int? categoryId=null);
        Task<CourseDetailModel> GetCourseByIdAsync(int courseId);
        Task<List<Course>> GetAllCourses();
    }
}
