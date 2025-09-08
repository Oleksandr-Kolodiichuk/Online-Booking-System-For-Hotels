using KPZ_LAB4.Mappers;
using KPZ_LAB4.Models;
using KPZ_LAB4.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace KPZ_LAB4.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
        Task<UserViewModel?> GetUserByLoginAsync(string login);
        Task<UserViewModel> CreateUserAsync(UserViewModel userViewModel);
        Task UpdateUserAsync(string login, UserViewModel updatedUserViewModel);
        Task DeleteUserAsync(string login);
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
        {
            var users = await _context.Set<User>().ToListAsync();
            return users.Select(u => u.ToViewModel());
        }

        public async Task<UserViewModel?> GetUserByLoginAsync(string login)
        {
            var user = await _context.Set<User>().FindAsync(login);
            return user?.ToViewModel();
        }

        public async Task<UserViewModel> CreateUserAsync(UserViewModel userViewModel)
        {
            if (await _context.Set<User>().AnyAsync(u => u.Login == userViewModel.Login))
                throw new ArgumentException("User with this login already exists.");

            var user = userViewModel.ToEntity();
            await _context.Set<User>().AddAsync(user);
            await _context.SaveChangesAsync();

            return user.ToViewModel();
        }

        public async Task UpdateUserAsync(string login, UserViewModel updatedUserViewModel)
        {
            // Забороняємо змінювати логін 'admin'
            if (login.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.Equals(login, updatedUserViewModel.Login, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("The login 'admin' cannot be changed.");
                }

                // Забороняємо змінювати пароль 'admin'
                if (!string.Equals(updatedUserViewModel.Password, "admin", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("The password for 'admin' cannot be changed.");
                }
            }

            var user = await _context.Set<User>().FindAsync(login);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!string.Equals(login, updatedUserViewModel.Login, StringComparison.OrdinalIgnoreCase))
            {
                if (await _context.Set<User>().FindAsync(updatedUserViewModel.Login) != null)
                    throw new ArgumentException("A user with the new login already exists.");

                _context.Set<User>().Remove(user);

                user = new User
                {
                    Login = updatedUserViewModel.Login,
                    Password = updatedUserViewModel.Password
                };

                await _context.Set<User>().AddAsync(user);
            }
            else
            {
                user.Password = updatedUserViewModel.Password;
                _context.Set<User>().Update(user);
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(string login)
        {
            if (login.Equals("admin", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The login 'admin' cannot be deleted.");

            var user = await _context.Set<User>().FindAsync(login);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            _context.Set<User>().Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}