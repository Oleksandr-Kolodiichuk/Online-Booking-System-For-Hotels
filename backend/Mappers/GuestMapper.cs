using KPZ_LAB4.Models;
using KPZ_LAB4.ViewModels;

namespace KPZ_LAB4.Mappers
{
    public static class GuestMapper
    {
        public static GuestViewModel ToViewModel(this Guest guest)
        {
            return new GuestViewModel
            {
                PassNumber = guest.PassNumber,
                Firstname = guest.Firstname,
                Lastname = guest.Lastname,
                PhoneNumber = guest.PhoneNumber,
                RoomNumber = guest.RoomNumber
            };
        }

        public static Guest ToEntity(this GuestViewModel guestViewModel)
        {
            return new Guest
            {
                PassNumber = guestViewModel.PassNumber,
                Firstname = guestViewModel.Firstname,
                Lastname = guestViewModel.Lastname,
                PhoneNumber = guestViewModel.PhoneNumber,
                RoomNumber = guestViewModel.RoomNumber
            };
        }
    }
}