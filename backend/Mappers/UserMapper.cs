using KPZ_LAB4.Models;
using KPZ_LAB4.ViewModels;

namespace KPZ_LAB4.Mappers
{
    public static class UserMapper
    {
        public static UserViewModel ToViewModel(this User user)
        {
            return new UserViewModel
            {
                Login = user.Login,
                Password = user.Password
            };
        }

        public static User ToEntity(this UserViewModel userViewModel)
        {
            return new User
            {
                Login = userViewModel.Login,
                Password = userViewModel.Password
            };
        }
    }
}