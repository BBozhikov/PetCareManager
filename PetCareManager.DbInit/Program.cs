using Microsoft.EntityFrameworkCore;
using PetCareManager.Data;

namespace PetCareManager.DbInit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<PetCareManagerDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PetCareManagerDb;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

            using var context = new PetCareManagerDbContext(options);

            DatabaseInitializer.Initialize(context);

            Console.WriteLine("Database created and seeded successfully.");
        }
    }
}
