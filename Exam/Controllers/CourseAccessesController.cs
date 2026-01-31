using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CourseAccessesController(ICourseAccessService CourseAccessService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CourseAccessInsertDto CourseAccess)
    {
        return await CourseAccessService.AddCourseAccessAsync(CourseAccess);
    }
    [HttpPut("{CourseAccessId}")]
    public async Task<Response<string>> UpdateAsync(int CourseAccessId,CourseAccessUpdateDto CourseAccess)
    {
        return await CourseAccessService.UpdateAsync(CourseAccessId,CourseAccess);
    }
    [HttpPatch("{CourseAccessId}")]
    public async Task<Response<string>> SoftDeleteAsync(int CourseAccessId)
    {
        return await CourseAccessService.SoftDeleteAsync(CourseAccessId);
    }
    [HttpGet]
    public async Task<Response<List<CourseAccessGetDto>>> GetAllCourseAccesssAsync()
    {
        return await CourseAccessService.GetAllCourseAccessesAsync();
    }
    [HttpGet("{CourseAccessId}")]
    public async Task<Response<CourseAccessGetDto>> GetCourseAccessByIdAsync(int CourseAccessId)
    {
        return await CourseAccessService.GetCourseAccessByIdAsync(CourseAccessId);
    }
    // [HttpGet("{UserId}")]
    // public async Task<List<CourseAccessGetWithUsersDto>> GetCourseAccessByUserId(int UserId)
    // {
    //     return await CourseAccessService.GetCourseAccessByUserId(UserId);
    // }
}