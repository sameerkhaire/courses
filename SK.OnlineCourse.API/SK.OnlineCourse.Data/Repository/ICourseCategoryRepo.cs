using SK.OnlineCourse.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK.OnlineCourse.Data.Repository
{
    public interface ICourseCategoryRepo
    {
        Task<CourseCategory> GetById(int id);
        Task<List<CourseCategory>> GetAll();
    }
}
