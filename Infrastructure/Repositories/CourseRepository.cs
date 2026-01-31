using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class CourseRepository(ApplicationDBContext applicationDBContext,ILogger<CourseRepository> logger) : ICourseRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<CourseRepository> _logger = logger;

    public async Task<Response<string>> AddCourseAsync(Course Course)
    {
        try
        {
            _context.Courses.Add(Course);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Course was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> PublishAsync(int CourseId)
    {
        try
        {
            var delete = await _context.Courses.FindAsync(CourseId);
            delete.IsPublished = true;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Course was soft deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<Course>>> GetAllCoursesAsync()
    {
        var result = await _context.Courses.ToListAsync();
        return new Response<List<Course>>(HttpStatusCode.OK,"ok",result);
    }

    public async Task<Response<Course>> GetCourseByIdAsync(int CourseId)
    {
        try
        {
            var res = await _context.Courses.FindAsync(CourseId);
            return new Response<Course>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Course>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int CourseId,Course Course)
    {
        try
        {
            await _context.Courses.FindAsync(CourseId);
            _context.Update(Course);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Course was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}