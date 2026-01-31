public class PaymentInsertDto
{
    public int UserId{get;set;}
    public int SubscriptionId{get;set;}
    public decimal Amount{get;set;}
    public DateTime PaidAt{get;set;}=DateTime.UtcNow;
    public PaymentStatus Status{get;set;}
    public string? Provider{get;set;}
    public string? ExternalReference{get;set;}
}
public class PaymentUpdateDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int SubscriptionId{get;set;}
    public decimal Amount{get;set;}
    public DateTime PaidAt{get;set;}=DateTime.UtcNow;
    public PaymentStatus Status{get;set;}
    public string? Provider{get;set;}
    public string? ExternalReference{get;set;}
}
public class PaymentGetDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public int SubscriptionId{get;set;}
    public decimal Amount{get;set;}
    public DateTime PaidAt{get;set;}=DateTime.UtcNow;
    public PaymentStatus Status{get;set;}
    public string? Provider{get;set;}
    public string? ExternalReference{get;set;}
}
public class PaymentGetWithUsersDto
{
    public int Id{get;set;}
    public int UserId{get;set;}
    public User? User{get;set;}
    public int SubscriptionId{get;set;}
    public Subscription? Subscription{get;set;}
    public decimal Amount{get;set;}
    public DateTime PaidAt{get;set;}=DateTime.UtcNow;
    public PaymentStatus Status{get;set;}
    public string? Provider{get;set;}
    public string? ExternalReference{get;set;}
}