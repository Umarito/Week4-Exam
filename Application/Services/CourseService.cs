using System.Net;
using Microsoft.Extensions.Logging;
using AutoMapper;

public class CourseService(IMapper mapper,ICourseRepository CourseRepository) : ICourseService
{
    private readonly ICourseRepository _CourseRepository = CourseRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddCourseAsync(CourseInsertDto CourseInsertDto)
    {
        var Course = _mapper.Map<Course>(CourseInsertDto);
        return await _CourseRepository.AddCourseAsync(Course);
    }

    public async Task<Response<string>> PublishAsync(int CourseId)
    {
        return await _CourseRepository.PublishAsync(CourseId);
    }

    public async Task<Response<List<CourseGetDto>>> GetAllCoursesAsync()
    {
        var Courses = await _CourseRepository.GetAllCoursesAsync();
        return _mapper.Map<Response<List<CourseGetDto>>>(Courses);
    }

    public async Task<Response<CourseGetDto>> GetCourseByIdAsync(int CourseId)
    {
        var Course = await _CourseRepository.GetCourseByIdAsync(CourseId);
        return _mapper.Map<Response<CourseGetDto>>(Course);
    }

    public async Task<Response<string>> UpdateAsync(int CourseId,CourseUpdateDto CourseUpdateDto)
    {
        var Course = _mapper.Map<Course>(CourseUpdateDto); 
        return await _CourseRepository.UpdateAsync(CourseId,Course);
    }
}