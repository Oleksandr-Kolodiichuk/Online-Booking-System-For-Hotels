using System;
using System.ComponentModel.DataAnnotations;

namespace KPZ_LAB4.Models
{
    public partial class User
    {
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}