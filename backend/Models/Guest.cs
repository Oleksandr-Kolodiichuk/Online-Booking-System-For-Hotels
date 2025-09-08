using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KPZ_LAB4.Models
{
    public partial class Guest
    {
        public string PassNumber { get; set; } = null!;
        public string Firstname { get; set; } = null!;
        public string Lastname { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string RoomNumber { get; set; } = null!;
        public virtual Room RoomNumberNavigation { get; set; } = null!;
    }
}