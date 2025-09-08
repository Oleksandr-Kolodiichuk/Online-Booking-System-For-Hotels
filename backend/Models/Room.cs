using System;
using System.ComponentModel.DataAnnotations;

namespace KPZ_LAB4.Models
{
    public partial class Room
    {
        public string RoomNumber { get; set; } = null!;
        public string RoomType { get; set; } = null!;
        public virtual ICollection<Guest> Guests { get; set; } = new List<Guest>();
    }
}