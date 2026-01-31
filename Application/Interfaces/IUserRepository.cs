public interface IUserRepository
{
    Task<Response<string>> AddUserAsync(User User);
    Task<Response<User>> GetUserByIdAsync(int UserId);
    Task<Response<List<User>>> GetAllUsersAsync();
    Task<Response<string>> DeleteAsync(int UserId);
    Task<Response<string>> UpdateAsync(int UserId,User User);
}