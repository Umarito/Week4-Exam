public class User : BaseEntity
{
    public string FullName{get;set;}=null!;
    public string Email{get;set;}=null!;
    public List<CourseAccess> CourseAccesses{get;set;}=new();
    public List<Subscription> Subscriptions{get;set;}=new();
    public List<Payment> Payments{get;set;}=new();
}