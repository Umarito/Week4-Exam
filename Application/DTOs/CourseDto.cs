public class CourseInsertDto
{
    public string Title{get;set;}=null!;
    public string Description{get;set;}
    public decimal Price{get;set;}
    public bool IsPublished{get;set;}=true;
}
public class CourseUpdateDto
{
    public int Id{get;set;}
    public string Title{get;set;}=null!;
    public string Description{get;set;}
    public decimal Price{get;set;}
    public bool IsPublished{get;set;}=true;
}
public class CourseGetDto
{
    public int Id{get;set;}
    public string Title{get;set;}=null!;
    public string Description{get;set;}
    public decimal Price{get;set;}
    public bool IsPublished{get;set;}=true;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}