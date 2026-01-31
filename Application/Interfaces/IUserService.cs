public interface IUserService
{
    Task<Response<string>> AddUserAsync(UserInsertDto UserInsertDto);
    Task<Response<UserGetDto>> GetUserByIdAsync(int UserId);
    Task<Response<List<UserGetDto>>> GetAllUsersAsync();
    Task<Response<string>> DeleteAsync(int UserId);
    Task<Response<string>> UpdateAsync(int UserId,UserUpdateDto UserUpdateDto);
}