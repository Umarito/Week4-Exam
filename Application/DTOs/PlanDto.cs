public class PlanInsertDto
{
    public PlanName Name{get;set;}
    public decimal Price{get;set;}
    public DateTime DurationDays{get;set;}
    public bool IsActive{get;set;}=true;
}
public class PlanUpdateDto
{
    public int Id{get;set;}
    public PlanName Name{get;set;}
    public decimal Price{get;set;}
    public DateTime DurationDays{get;set;}
    public bool IsActive{get;set;}=true;
}
public class PlanGetDto
{
    public int Id{get;set;}
    public PlanName Name{get;set;}
    public decimal Price{get;set;}
    public DateTime DurationDays{get;set;}
    public bool IsActive{get;set;}=true;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}