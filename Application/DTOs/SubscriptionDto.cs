public class SubscriptionInsertDto
{
    public int UserId{get;set;}
    public int PlanId{get;set;}
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime EndDate{get;set;}
    public SubStatus Status{get;set;}
}
public class SubscriptionUpdateDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int PlanId{get;set;}
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime EndDate{get;set;}
    public SubStatus Status{get;set;}
}
public class SubscriptionGetDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int PlanId{get;set;}
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime EndDate{get;set;}
    public SubStatus Status{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}
public class SubscriptionGetWithUsersDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public User? User{get;set;}
    public int PlanId{get;set;}
    public Plan? Plan{get;set;}
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime EndDate{get;set;}
    public SubStatus Status{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}