namespace InvestmentPortfolioApp.Models
{
    public interface IUserService
    {
        bool RegisterUser(User user);
        User LoginUser(User user);
        User UpdateUserProfile(User updatedUser);
    }
}
