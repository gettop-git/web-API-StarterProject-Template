using Entities;
using Repositories;
using Zxcvbn;

namespace Services
{
    public class UserService : IUserService

    {
        private const int MaxFieldLength = 50;
        IUserRepository repo;
        public UserService(IUserRepository repository)
        {
            this.repo = repository;
        }
        public async Task<User> GetUserById(int id)
        {
            User user = await repo.GetUserById(id);
            return user;
        }
        public async Task<User> AddUser(User user)
        {
            if (!HasValidFieldLengths(user))
                return null!;
            User useri = await repo.AddUser(user);
            return useri;

        }
        public async Task<User> UserLogIn(Userin userin)
        {
            User user = await repo.FindUserByNameAndPassword(userin);
            return user;
        }
        public async Task<User> UpdateUserById(int id, User user)
        {
            if (!await repo.UserExists(id))
                return null!;
            User userI = await repo.UpdateUserById(id, user);
            return userI;
        }
        public int CheckPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return 0;
            var res = Zxcvbn.Core.EvaluatePassword(password);
            return res.Score;
        }

        private static bool HasValidFieldLengths(User user) =>
            new[] { user.Email, user.Password, user.FirstName, user.LastName }
                .All(field => field == null || field.Length <= MaxFieldLength);
    }
}
