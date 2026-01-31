public interface ICourseService
{
    Task<Response<string>> AddCourseAsync(CourseInsertDto CourseInsertDto);
    Task<Response<CourseGetDto>> GetCourseByIdAsync(int CourseId);
    Task<Response<List<CourseGetDto>>> GetAllCoursesAsync();
    Task<Response<string>> PublishAsync(int CourseId);
    Task<Response<string>> UpdateAsync(int CourseId,CourseUpdateDto CourseUpdateDto);
}