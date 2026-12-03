using Entities;

namespace Services
{
    public interface IUserService
    {
        Task<User> AddUser(User user);
        //The password-strength check is the one place where a threshold (score) will be needed: where is the minimum score read from the config (IConfiguration) when a user is registered or updated?
        int CheckPassword(string password);
        Task<User> GetUserById(int id);
        Task<User> UpdateUserById(int id, User user);
        Task<User> UserLogIn(Userin userin);
    }
}