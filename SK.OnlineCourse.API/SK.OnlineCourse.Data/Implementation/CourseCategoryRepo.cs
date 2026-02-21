using Microsoft.EntityFrameworkCore;
using SK.OnlineCourse.Core.Entities;
using SK.OnlineCourse.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK.OnlineCourse.Data.Implementation
{
    public class CourseCategoryRepo : ICourseCategoryRepo
    {
        private readonly OnlineCourseDbContext _context;
        public CourseCategoryRepo(OnlineCourseDbContext context)
        {
            _context = context;
        }
        public async Task<List<CourseCategory>> GetAll()
        {
            return await _context.CourseCategories.ToListAsync();
        }

        public async Task<CourseCategory> GetById(int id)
        {
            return await _context.CourseCategories.FindAsync(id);
        }
    }
}
