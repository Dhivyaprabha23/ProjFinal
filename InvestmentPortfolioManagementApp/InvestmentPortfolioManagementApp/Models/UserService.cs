using InvestmentPortfolioApp.Data;

namespace InvestmentPortfolioApp.Models
{
    public class UserService : IUserService
    {
        private readonly InvestmentDbContext context;

        public UserService(InvestmentDbContext context)
        {
            this.context = context;
        }

        public bool RegisterUser(User user)
        {
            var existingUser = context.Users.FirstOrDefault(u => u.UserName == user.UserName);
            if (existingUser != null)
            {
                return false;
            }
            context.Users.Add(user);
            context.SaveChanges();
            return true;
        }

        public User LoginUser(User user)
        {
            if (user == null ||
                string.IsNullOrWhiteSpace(user.UserName) ||
                string.IsNullOrWhiteSpace(user.Password) ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                return null;
            }

            var loginUser = context.Users.FirstOrDefault(
                u => u.UserName == user.UserName &&
                     u.Password == user.Password &&
                     u.Email == user.Email &&
                     u.Role == user.Role);

            return loginUser;
        }

        public User GetUserById(int userId)
        {
            return context.Users.Find(userId);
        }

        public User UpdateUserProfile(User updatedUser)
        {
            var user = context.Users.Find(updatedUser.UserId);

            if (user == null)
                return null;

            user.UserName = updatedUser.UserName;
            user.Password = updatedUser.Password;
            user.Email = updatedUser.Email;
            user.Role = updatedUser.Role;
            context.SaveChanges();

            return user;
        }
    }
}
