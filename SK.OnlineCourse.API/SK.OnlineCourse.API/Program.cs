
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using SK.OnlineCourse.Core.Entities;
using SK.OnlineCourse.Data.Implementation;
using SK.OnlineCourse.Data.Repository;
using SK.OnlineCourse.Service.Iservice;
using SK.OnlineCourse.Service.Services;

namespace SK.OnlineCourse.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContextPool<OnlineCourseDbContext>(o =>
            {
                o.UseSqlServer(builder.Configuration.GetConnectionString("DbContext"),
                    pro=>pro.EnableRetryOnFailure());
            });
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<ICourseCategoryRepo, CourseCategoryRepo>();
            builder.Services.AddScoped<ICourseCategoryService, CourseCategoryService>();
            builder.Services.AddScoped<ICourseRepo, CourseRepo>();
            builder.Services.AddScoped<ICoureseService, CourseServices>();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
            builder.Services.AddAuthorization(o =>
            {
                o.AddPolicy("Api.Read", policy =>
                {
                  
                    policy.RequireScope("Api.Read");
                });
            });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Sam",
                  policy => policy.WithOrigins(
                      "http://localhost:4200"
                  )
                  .AllowAnyHeader()
                  .AllowAnyMethod().AllowCredentials());
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
                app.UseSwagger();
                app.UseSwaggerUI();
            //}
            app.UseCors("Sam");

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
