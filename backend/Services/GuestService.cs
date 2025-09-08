using KPZ_LAB4.Models;
using KPZ_LAB4.ViewModels;
using KPZ_LAB4.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KPZ_LAB4.Services
{
    public interface IGuestService
    {
        Task<IEnumerable<GuestViewModel>> GetAllGuestsAsync();
        Task<GuestViewModel?> GetGuestByPassNumberAsync(string passNumber);
        Task CreateGuestAsync(GuestViewModel guestViewModel);
        Task UpdateGuestAsync(string passNumber, GuestViewModel updatedGuestViewModel);
        Task DeleteGuestAsync(string passNumber);
    }

    public class GuestService : IGuestService
    {
        private readonly ApplicationDbContext _context;

        public GuestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GuestViewModel>> GetAllGuestsAsync()
        {
            var guests = await _context.Set<Guest>().ToListAsync();
            return guests.Select(g => g.ToViewModel());
        }

        public async Task<GuestViewModel?> GetGuestByPassNumberAsync(string passNumber)
        {
            var guest = await _context.Set<Guest>().FindAsync(passNumber);
            return guest?.ToViewModel();
        }

        public async Task CreateGuestAsync(GuestViewModel guestViewModel)
        {
            if (!await RoomExists(guestViewModel.RoomNumber))
                throw new ArgumentException("Invalid room number. This room doesn't exist!");

            var roomOccupied = await _context.Set<Guest>().AnyAsync(g => g.RoomNumber == guestViewModel.RoomNumber);
            if (roomOccupied)
                throw new InvalidOperationException("Room is already occupied by another guest.");

            // Перевірка, чи існує гість з таким самим номером паспорта
            var existingGuestByPassNumber = await _context.Set<Guest>().AnyAsync(g => g.PassNumber == guestViewModel.PassNumber);
            if (existingGuestByPassNumber)
                throw new InvalidOperationException("A guest with this passport number already exists.");

            // Перевірка, чи існує гість з таким самим номером телефону
            var existingGuestByPhoneNumber = await _context.Set<Guest>().AnyAsync(g => g.PhoneNumber == guestViewModel.PhoneNumber);
            if (existingGuestByPhoneNumber)
                throw new InvalidOperationException("A guest with this phone number already exists.");

            var guest = guestViewModel.ToEntity();
            await _context.Set<Guest>().AddAsync(guest);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateGuestAsync(string passNumber, GuestViewModel updatedGuestViewModel)
        {
            var guest = await _context.Set<Guest>().FindAsync(passNumber);
            if (guest == null)
                throw new KeyNotFoundException("Guest not found.");

            if (!await RoomExists(updatedGuestViewModel.RoomNumber))
                throw new ArgumentException("Invalid room number.");

            var roomOccupied = await _context.Set<Guest>().AnyAsync(g => g.RoomNumber == updatedGuestViewModel.RoomNumber && g.PassNumber != passNumber);
            if (roomOccupied)
                throw new InvalidOperationException("Room is already occupied by another guest.");

            // Перевірка наявності гостя за номером телефону, але виключення поточного гостя
            var existingGuestByPhoneNumber = await _context.Set<Guest>().AnyAsync(g => g.PhoneNumber == updatedGuestViewModel.PhoneNumber && g.PassNumber != passNumber);
            if (existingGuestByPhoneNumber)
                throw new InvalidOperationException("A guest with this phone number already exists.");

            if (!string.Equals(passNumber, updatedGuestViewModel.PassNumber, StringComparison.OrdinalIgnoreCase))
            {
                var existingGuest = await _context.Set<Guest>().FindAsync(updatedGuestViewModel.PassNumber);
                if (existingGuest != null)
                    throw new InvalidOperationException("A guest with the new passport number already exists.");

                _context.Set<Guest>().Remove(guest);

                guest = new Guest
                {
                    PassNumber = updatedGuestViewModel.PassNumber,
                    Firstname = updatedGuestViewModel.Firstname,
                    Lastname = updatedGuestViewModel.Lastname,
                    PhoneNumber = updatedGuestViewModel.PhoneNumber,
                    RoomNumber = updatedGuestViewModel.RoomNumber
                };
                await _context.Set<Guest>().AddAsync(guest);
            }
            else
            {
                guest.Firstname = updatedGuestViewModel.Firstname;
                guest.Lastname = updatedGuestViewModel.Lastname;
                guest.PhoneNumber = updatedGuestViewModel.PhoneNumber;
                guest.RoomNumber = updatedGuestViewModel.RoomNumber;

                _context.Set<Guest>().Update(guest);
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteGuestAsync(string passNumber)
        {
            var guest = await _context.Set<Guest>().FindAsync(passNumber);
            if (guest == null)
                throw new KeyNotFoundException("Guest not found.");

            _context.Set<Guest>().Remove(guest);
            await _context.SaveChangesAsync();
        }

        private async Task<bool> RoomExists(string roomNumber)
        {
            return await _context.Set<Room>().AnyAsync(r => r.RoomNumber == roomNumber);
        }
    }
}