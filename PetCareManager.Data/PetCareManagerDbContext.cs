using Microsoft.EntityFrameworkCore;
using PetCareManager.Core.Enums;
using PetCareManager.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Data
{
    public class PetCareManagerDbContext : DbContext
    {
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public PetCareManagerDbContext(DbContextOptions<PetCareManagerDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Owner>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.Email)
                    .HasMaxLength(200);

                entity.Property(x => x.Phone)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(x => x.CreatedDate);
            });

            modelBuilder.Entity<Pet>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(x => x.Weight)
                    .HasColumnType("decimal(18,2)");

                entity.Property(x => x.DateOfBirth);

                entity.Property(x => x.Notes)
                    .HasMaxLength(1000);

                entity.Property(x => x.Gender)
                    .HasConversion<string>();

                entity.Property(x => x.Species)
                    .HasConversion<string>();

                entity.HasOne<Owner>()
                    .WithMany()
                    .HasForeignKey(x => x.OwnerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Reason)
                    .HasMaxLength(500);

                entity.Property(x => x.AppointmentDate);

                entity.Property(x => x.VetName)
                    .HasMaxLength(200);

                entity.Property(x => x.Status)
                    .HasConversion<string>();

                entity.HasOne<Pet>()
                    .WithMany()
                    .HasForeignKey(x => x.PetId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
