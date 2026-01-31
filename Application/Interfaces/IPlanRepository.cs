public interface IPlanRepository
{
    Task<Response<string>> AddPlanAsync(Plan Plan);
    Task<Response<Plan>> GetPlanByIdAsync(int PlanId);
    Task<Response<List<Plan>>> GetAllPlansAsync();
    Task<Response<string>> SoftDeleteAsync(int PlanId);
    Task<Response<string>> UpdateAsync(int PlanId,Plan Plan);
}