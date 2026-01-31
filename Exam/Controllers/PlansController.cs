using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PlansController(IPlanService PlanService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(PlanInsertDto Plan)
    {
        return await PlanService.AddPlanAsync(Plan);
    }
    [HttpPut("{PlanId}")]
    public async Task<Response<string>> UpdateAsync(int PlanId,PlanUpdateDto Plan)
    {
        return await PlanService.UpdateAsync(PlanId,Plan);
    }
    [HttpPatch("{PlanId}")]
    public async Task<Response<string>> SoftDeleteAsync(int PlanId)
    {
        return await PlanService.SoftDeleteAsync(PlanId);
    }
    [HttpGet]
    public async Task<Response<List<PlanGetDto>>> GetAllPlansAsync()
    {
        return await PlanService.GetAllPlansAsync();
    }
    [HttpGet("{PlanId}")]
    public async Task<Response<PlanGetDto>> GetPlanByIdAsync(int PlanId)
    {
        return await PlanService.GetPlanByIdAsync(PlanId);
    }
}