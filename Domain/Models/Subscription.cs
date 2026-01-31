public class Subscription : BaseEntity
{
    public int UserId{get;set;}
    public User? User{get;set;}
    public int PlanId{get;set;}
    public Plan? Plan{get;set;}
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime EndDate{get;set;}
    public SubStatus Status{get;set;}
    public List<Payment> Payments{get;set;}=new();
}