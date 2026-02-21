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
    public class CourseCategoryService : ICourseCategoryService
    {
        private readonly ICourseCategoryRepo _courseCategoryRepo;
        public CourseCategoryService(ICourseCategoryRepo courseCategoryRepo)
        {
            _courseCategoryRepo = courseCategoryRepo;
        }
        public async Task<List<CourseCategoryModel>> GetAllCategories()
        {
           var data= await _courseCategoryRepo.GetAll();
            return data.Select(c => new CourseCategoryModel
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description
            }).ToList();
        }

        public async Task<CourseCategoryModel> GetCategoryById(int id)
        {
            var data = await _courseCategoryRepo.GetById(id);
            if (data != null)
            {
                return new CourseCategoryModel
                {
                    CategoryId = data.CategoryId,
                    CategoryName = data.CategoryName,
                    Description = data.Description
                };
            }
            return null;
        }
    }
}
