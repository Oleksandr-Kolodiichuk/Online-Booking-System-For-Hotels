using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KPZ_LAB4.Models
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Guest> Guests { get; set; }

        public virtual DbSet<Room> Rooms { get; set; }

        public virtual DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            => optionsBuilder.UseNpgsql("Host=localhost;Database=kpz_db;Username=postgres;Password=123456789");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest>(entity =>
            {
                entity.HasKey(e => e.PassNumber).HasName("guests_pkey");

                entity.ToTable("guests");

                entity.HasIndex(e => e.RoomNumber, "idx_guests_room_non_unique");

                entity.Property(e => e.PassNumber)
                    .HasMaxLength(8)
                    .HasColumnName("pass_number");
                entity.Property(e => e.Firstname)
                    .HasMaxLength(50)
                    .HasColumnName("firstname");
                entity.Property(e => e.Lastname)
                    .HasMaxLength(50)
                    .HasColumnName("lastname");
                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(10)
                    .HasColumnName("phone_number");
                entity.Property(e => e.RoomNumber)
                    .HasMaxLength(10)
                    .HasColumnName("room_number");

                entity.HasOne(d => d.RoomNumberNavigation).WithMany(p => p.Guests)
                    .HasForeignKey(d => d.RoomNumber)
                    .HasConstraintName("fk_room_number");
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.RoomNumber).HasName("rooms_pkey");

                entity.ToTable("rooms");

                entity.Property(e => e.RoomNumber)
                    .HasMaxLength(10)
                    .HasColumnName("room_number");
                entity.Property(e => e.RoomType)
                    .HasMaxLength(50)
                    .HasColumnName("room_type");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Login).HasName("users_pkey");

                entity.ToTable("users");

                entity.Property(e => e.Login)
                    .HasMaxLength(50)
                    .HasColumnName("login");
                entity.Property(e => e.Password)
                    .HasMaxLength(50)
                    .HasColumnName("password");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}