using AutoMapper;

public class InfrastructureProfile : Profile
{
    public InfrastructureProfile()
    {
        CreateMap<User,UserGetDto>();
        CreateMap<UserInsertDto,User>();
        CreateMap<UserUpdateDto,User>();    
        CreateMap<Course,CourseGetDto>();
        CreateMap<CourseInsertDto,Course>();
        CreateMap<CourseUpdateDto,Course>();    
        CreateMap<CourseAccess,CourseAccessGetDto>();
        CreateMap<CourseAccess,CourseAccessGetWithUsersDto>();
        CreateMap<CourseAccessInsertDto,CourseAccess>();
        CreateMap<CourseAccessUpdateDto,CourseAccess>();    
        CreateMap<Subscription,SubscriptionGetDto>();
        CreateMap<Subscription,SubscriptionGetWithUsersDto>();
        CreateMap<SubscriptionInsertDto,Subscription>();
        CreateMap<SubscriptionUpdateDto,Subscription>();    
        CreateMap<Plan,PlanGetDto>();
        CreateMap<PlanInsertDto,Plan>();
        CreateMap<PlanUpdateDto,Plan>();    
        CreateMap<Payment,PaymentGetDto>();
        CreateMap<Payment,PaymentGetWithUsersDto>();
        CreateMap<PaymentInsertDto,Payment>();
        CreateMap<PaymentUpdateDto,Payment>();    
    }
}