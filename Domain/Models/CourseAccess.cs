public class CourseAccess : BaseEntity
{
    public int UserId{get;set;}
    public User? User{get;set;}
    public int CourseId{get;set;}
    public Course? Course{get;set;}
    public DateTime GrantedAt{get;set;}=DateTime.UtcNow;
    public DateTime? RevokedAt{get;set;}
    public bool IsActive{get;set;}
}