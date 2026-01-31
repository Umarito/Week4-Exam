using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService UserService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(UserInsertDto User)
    {
        return await UserService.AddUserAsync(User);
    }
    [HttpPut("{UserId}")]
    public async Task<Response<string>> UpdateAsync(int UserId,UserUpdateDto User)
    {
        return await UserService.UpdateAsync(UserId,User);
    }
    [HttpDelete("{UserId}")]
    public async Task<Response<string>> DeleteAsync(int UserId)
    {
        return await UserService.DeleteAsync(UserId);
    }
    [HttpGet]
    public async Task<Response<List<UserGetDto>>> GetAllUsersAsync()
    {
        return await UserService.GetAllUsersAsync();
    }
    [HttpGet("{userId}")]
    public async Task<Response<UserGetDto>> GetUserByIdAsync(int userId)
    {
        return await UserService.GetUserByIdAsync(userId);
    }
}