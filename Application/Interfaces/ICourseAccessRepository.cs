public interface ICourseAccessRepository
{
    Task<Response<string>> AddCourseAccessAsync(CourseAccess CourseAccess);
    Task<Response<CourseAccess>> GetCourseAccessByIdAsync(int CourseAccessId);
    Task<Response<List<CourseAccess>>> GetAllCourseAccessesAsync();
    Task<Response<string>> SoftDeleteAsync(int CourseAccessId);
    Task<Response<string>> UpdateAsync(int CourseAccessId,CourseAccess CourseAccess);
    Task<List<CourseAccess>> GetCourseAccessByUserIdAsync(int userId);
}