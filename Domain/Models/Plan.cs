public class Plan : BaseEntity
{
    public PlanName Name{get;set;}
    public decimal Price{get;set;}
    public DateTime DurationDays{get;set;}
    public bool IsActive{get;set;}=true;
    public List<Subscription> Subscriptions{get;set;}=new();
}