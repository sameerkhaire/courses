using SK.OnlineCourse.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK.OnlineCourse.Service.Iservice
{
    public interface ICourseCategoryService
    {
        Task<List<CourseCategoryModel>> GetAllCategories();
        Task<CourseCategoryModel> GetCategoryById(int id);
    }
}
