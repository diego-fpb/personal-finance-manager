using personalFinanceManager.Context;
using personalFinanceManager.Entities;
using personalFinanceManager.Models;
using personalFinanceManager.Utilities;

namespace personalFinanceManager.Managers

{
    public class UserManager(AppDbContext _dbContext)
    {
        public UserVM Login(LoginVM viewModel)
        {
            var found = _dbContext.User.Where(item =>
                item.Email == viewModel.Email && 
                item.Password == Sha256Hasher.ComputeHash(viewModel.Password)
                ).FirstOrDefault();

            var user = new UserVM();

            if (found != null)
            {
                user.UserId = found.UserId;
                user.Username = found.Username;
                user.Email = found.Email;
            }
            return user;
        }

        public int Register(UserVM viewModel)
        {
            if(viewModel.Password != viewModel.RepeatPassword)
                throw new InvalidOperationException("Passwords do not match.");
            
            var foundEmail = _dbContext.User.Any(i => i.Email == viewModel.Email);

            if (foundEmail)
                throw new InvalidOperationException("Email is already registered.");

            var entity = new User
            {
                Username = viewModel.Username,
                Email = viewModel.Email,
                Password = Sha256Hasher.ComputeHash(viewModel.Password)
            };

            _dbContext.User.Add(entity);
            var affected_rows = _dbContext.SaveChanges();
            return affected_rows;
        }
    }
}
