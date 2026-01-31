public interface ICourseAccessService
{
    Task<Response<string>> AddCourseAccessAsync(CourseAccessInsertDto CourseAccessInsertDto);
    Task<Response<CourseAccessGetDto>> GetCourseAccessByIdAsync(int CourseAccessId);
    Task<Response<List<CourseAccessGetDto>>> GetAllCourseAccessesAsync();
    Task<Response<string>> SoftDeleteAsync(int CourseAccessId);
    Task<Response<string>> UpdateAsync(int CourseAccessId,CourseAccessUpdateDto CourseAccessUpdateDto);
    Task<List<CourseAccessGetWithUsersDto>> GetCourseAccessByUserId(int userId);
}