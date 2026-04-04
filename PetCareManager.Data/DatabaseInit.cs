using System;
using System.Linq;
using PetCareManager.Core.Enums;
using PetCareManager.Core.Models;

namespace PetCareManager.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize(PetCareManagerDbContext context)
        {

            context.Database.EnsureCreated();


            if (context.Owners.Any())
                return;

            var owners = new[]
            {
                new Owner { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", Phone = "0888000001", CreatedDate = new DateTime(2026, 4, 1) },
                new Owner { Id = 2, FirstName = "Maria", LastName = "Petrova", Email = "maria@example.com", Phone = "0888000002", CreatedDate = new DateTime(2026, 4, 1) },
                new Owner { Id = 3, FirstName = "Ivan", LastName = "Georgiev", Email = "ivan@example.com", Phone = "0888000003", CreatedDate = new DateTime(2026, 4, 2) },
                new Owner { Id = 4, FirstName = "Elena", LastName = "Dimitrova", Email = "elena@example.com", Phone = "0888000004", CreatedDate = new DateTime(2026, 4, 2) },
                new Owner { Id = 5, FirstName = "Petar", LastName = "Ivanov", Email = "petar@example.com", Phone = "0888000005", CreatedDate = new DateTime(2026, 4, 3) }
            };

            context.Owners.AddRange(owners);
            context.SaveChanges();

            var pets = new[]
            {
                new Pet { Id = 1, OwnerId = 1, Name = "Max", Species = Species.Dog, Gender = Gender.Male, Weight = 18.5m, DateOfBirth = new DateTime(2021, 5, 10), Notes = "Energetic" },
                new Pet { Id = 2, OwnerId = 2, Name = "Luna", Species = Species.Cat, Gender = Gender.Female, Weight = 4.2m, DateOfBirth = new DateTime(2022, 8, 15), Notes = "Indoor cat" },
                new Pet { Id = 3, OwnerId = 3, Name = "Rocky", Species = Species.Dog, Gender = Gender.Male, Weight = 25.0m, DateOfBirth = new DateTime(2020, 3, 3), Notes = "Very strong" },
                new Pet { Id = 4, OwnerId = 4, Name = "Bella", Species = Species.Dog, Gender = Gender.Female, Weight = 12.3m, DateOfBirth = new DateTime(2021, 11, 20), Notes = "Calm" },
                new Pet { Id = 5, OwnerId = 5, Name = "Milo", Species = Species.Cat, Gender = Gender.Male, Weight = 5.1m, DateOfBirth = new DateTime(2023, 1, 5), Notes = "Playful" },
                new Pet { Id = 6, OwnerId = 1, Name = "Charlie", Species = Species.Dog, Gender = Gender.Male, Weight = 9.7m, DateOfBirth = new DateTime(2022, 6, 18), Notes = "Young puppy" }
            };

            context.Pets.AddRange(pets);
            context.SaveChanges();

            var appointments = new[]
            {
                new Appointment { Id = 1, PetId = 1, AppointmentDate = new DateTime(2026, 4, 10, 10, 0, 0), Reason = "Vaccination", VetName = "Dr. Ivanov", Status = AppointmentStatus.Scheduled },
                new Appointment { Id = 2, PetId = 2, AppointmentDate = new DateTime(2026, 4, 12, 14, 30, 0), Reason = "Check-up", VetName = "Dr. Georgieva", Status = AppointmentStatus.Completed },
                new Appointment { Id = 3, PetId = 3, AppointmentDate = new DateTime(2026, 4, 15, 9, 0, 0), Reason = "Injury", VetName = "Dr. Petrov", Status = AppointmentStatus.Scheduled },
                new Appointment { Id = 4, PetId = 4, AppointmentDate = new DateTime(2026, 4, 18, 11, 0, 0), Reason = "Dental cleaning", VetName = "Dr. Ivanov", Status = AppointmentStatus.Scheduled },
                new Appointment { Id = 5, PetId = 5, AppointmentDate = new DateTime(2026, 4, 20, 16, 0, 0), Reason = "Vaccination", VetName = "Dr. Georgieva", Status = AppointmentStatus.Scheduled },
                new Appointment { Id = 6, PetId = 6, AppointmentDate = new DateTime(2026, 4, 22, 13, 30, 0), Reason = "General check", VetName = "Dr. Petrov", Status = AppointmentStatus.Cancelled }
            };

            context.Appointments.AddRange(appointments);
            context.SaveChanges();
        }
    }
}