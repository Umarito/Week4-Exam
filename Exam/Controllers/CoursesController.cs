using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(ICourseService CourseService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CourseInsertDto Course)
    {
        return await CourseService.AddCourseAsync(Course);
    }
    [HttpPut("{CourseId}")]
    public async Task<Response<string>> UpdateAsync(int CourseId,CourseUpdateDto Course)
    {
        return await CourseService.UpdateAsync(CourseId,Course);
    }
    [HttpPatch("{CourseId}")]
    public async Task<Response<string>> PublishAsync(int CourseId)
    {
        return await CourseService.PublishAsync(CourseId);
    }
    [HttpGet]
    public async Task<Response<List<CourseGetDto>>> GetAllCoursesAsync()
    {
        return await CourseService.GetAllCoursesAsync();
    }
    [HttpGet("{CourseId}")]
    public async Task<Response<CourseGetDto>> GetCourseByIdAsync(int CourseId)
    {
        return await CourseService.GetCourseByIdAsync(CourseId);
    }
}