public interface IPlanService
{
    Task<Response<string>> AddPlanAsync(PlanInsertDto PlanInsertDto);
    Task<Response<PlanGetDto>> GetPlanByIdAsync(int PlanId);
    Task<Response<List<PlanGetDto>>> GetAllPlansAsync();
    Task<Response<string>> SoftDeleteAsync(int PlanId);
    Task<Response<string>> UpdateAsync(int PlanId,PlanUpdateDto PlanUpdateDto);
}