public interface ICourseRepository
{
    Task<Response<string>> AddCourseAsync(Course Course);
    Task<Response<Course>> GetCourseByIdAsync(int CourseId);
    Task<Response<List<Course>>> GetAllCoursesAsync();
    Task<Response<string>> PublishAsync(int CourseId);
    Task<Response<string>> UpdateAsync(int CourseId,Course Course);
}