public class CourseAccessInsertDto
{
    public int UserId{get;set;}
    public int CourseId{get;set;}
    public DateTime GrantedAt{get;set;}=DateTime.UtcNow;
    public DateTime? RevokedAt{get;set;}
    public bool IsActive{get;set;}
}
public class CourseAccessUpdateDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int CourseId{get;set;}
    public DateTime GrantedAt{get;set;}=DateTime.UtcNow;
    public DateTime? RevokedAt{get;set;}
    public bool IsActive{get;set;}
}
public class CourseAccessGetDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int CourseId{get;set;}
    public DateTime GrantedAt{get;set;}=DateTime.UtcNow;
    public DateTime? RevokedAt{get;set;}
    public bool IsActive{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}
public class CourseAccessGetWithUsersDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public User? User{get;set;}
    public int CourseId{get;set;}
    public Course? Course{get;set;}
    public DateTime GrantedAt{get;set;}=DateTime.UtcNow;
    public DateTime? RevokedAt{get;set;}
    public bool IsActive{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}