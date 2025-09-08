using KPZ_LAB4.Models;
using KPZ_LAB4.ViewModels;
using KPZ_LAB4.Mappers;
using Microsoft.EntityFrameworkCore;

namespace KPZ_LAB4.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomViewModel>> GetAllRoomsAsync();
        Task<RoomViewModel?> GetRoomByNumberAsync(string roomNumber);
        Task CreateRoomAsync(RoomViewModel roomViewModel);
        Task UpdateRoomAsync(string roomNumber, RoomViewModel updatedRoomViewModel);
        Task DeleteRoomAsync(string roomNumber);
    }

    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;

        public RoomService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoomViewModel>> GetAllRoomsAsync()
        {
            var rooms = await _context.Set<Room>().ToListAsync();
            return rooms.Select(r => r.ToViewModel());
        }

        public async Task<RoomViewModel?> GetRoomByNumberAsync(string roomNumber)
        {
            var room = await _context.Set<Room>().FindAsync(roomNumber);
            return room?.ToViewModel();
        }

        public async Task CreateRoomAsync(RoomViewModel roomViewModel)
        {
            if (await _context.Set<Room>().AnyAsync(r => r.RoomNumber == roomViewModel.RoomNumber))
                throw new InvalidOperationException("Room already exists.");

            var room = roomViewModel.ToEntity();
            await _context.Set<Room>().AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRoomAsync(string roomNumber, RoomViewModel updatedRoomViewModel)
        {
            var room = await _context.Set<Room>().FindAsync(roomNumber);
            if (room == null)
                throw new KeyNotFoundException("Room not found.");

            // Перевірка, чи є гості, прописані на поточну кімнату
            var guestsInRoom = await _context.Set<Guest>()
                                              .AnyAsync(g => g.RoomNumber == roomNumber);

            if (guestsInRoom)
            {
                throw new InvalidOperationException("Cannot update room number because there are guests in the room.");
            }

            // Якщо номер кімнати змінюється
            if (!string.Equals(roomNumber, updatedRoomViewModel.RoomNumber, StringComparison.OrdinalIgnoreCase))
            {
                // Перевірка, чи новий номер кімнати вже існує
                if (await _context.Set<Room>().AnyAsync(r => r.RoomNumber == updatedRoomViewModel.RoomNumber))
                    throw new ArgumentException("A room with the new number already exists.");

                _context.Set<Room>().Remove(room);

                room = new Room
                {
                    RoomNumber = updatedRoomViewModel.RoomNumber,
                    RoomType = updatedRoomViewModel.RoomType
                };
                await _context.Set<Room>().AddAsync(room);
            }
            else
            {
                room.RoomType = updatedRoomViewModel.RoomType;
                _context.Set<Room>().Update(room);
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteRoomAsync(string roomNumber)
        {
            var room = await _context.Set<Room>()
                                      .Include(r => r.Guests)
                                      .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);

            if (room == null)
                throw new KeyNotFoundException("Room not found.");

            if (room.Guests.Any())
                throw new InvalidOperationException("Cannot delete room with active guests.");

            _context.Set<Room>().Remove(room);
            await _context.SaveChangesAsync();
        }
    }
}