using KPZ_LAB4.Models;
using KPZ_LAB4.ViewModels;

namespace KPZ_LAB4.Mappers
{
    public static class RoomMapper
    {
        public static RoomViewModel ToViewModel(this Room room)
        {
            return new RoomViewModel
            {
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType
            };
        }

        public static Room ToEntity(this RoomViewModel roomViewModel)
        {
            return new Room
            {
                RoomNumber = roomViewModel.RoomNumber,
                RoomType = roomViewModel.RoomType
            };
        }
    }
}