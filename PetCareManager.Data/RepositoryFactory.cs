using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PetCareManager.Core.Interfaces;
using PetCareManager.Data.Repositories;
//using PetCareManager.Data.SQLite;
//using PetCareManager.Data.SqlServer;
using System;

namespace PetCareManager.Data
{
    public class RepositoryFactory
    {

        private readonly DatabaseProvider _databaseProvider;
        private PetCareManagerDbContext? _context;

        private const string SqliteConnectionString = "Data Source=C:\\Users\\bojid\\Desktop\\petcare.db";
        private const string SqlServerConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=PetCareManagerDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public RepositoryFactory(DatabaseProvider databaseProvider)
        {
            _databaseProvider = databaseProvider;
        }

        //public void InitializeDatabase()
        //{
        //    using var context = CreateDbContext();
        //    DatabaseInitializer.Initialize(context);
        //}

        private PetCareManagerDbContext GetOrCreateDbContext()
        {
            if (_context != null) return _context;

            var optionsBuilder = new DbContextOptionsBuilder<PetCareManagerDbContext>();

            switch (_databaseProvider)
            {
                case DatabaseProvider.SQLite:
                    optionsBuilder.UseSqlite(SqliteConnectionString);
                    break;
                case DatabaseProvider.SqlServer:
                    optionsBuilder.UseSqlServer(SqlServerConnectionString);
                    break;
                default:
                    throw new NotSupportedException("Unsupported database provider.");
            }

            _context = new PetCareManagerDbContext(optionsBuilder.Options);
            _context.Database.EnsureCreated();
            return _context;
        }

        public IOwnerRepository CreateOwnerRepository()
        {
            var context = GetOrCreateDbContext();
            return new OwnerRepository(context);
            //return _databaseProvider switch
            //{
            //    DatabaseProvider.SQLite => new SQLiteOwnerRepository(context),
            //     DatabaseProvider.SqlServer => new SqlServerOwnerRepository(context),
            //    _ => throw new NotSupportedException()
            //};
        }

        public IPetRepository CreatePetRepository()
        {
            var context = GetOrCreateDbContext();
            return new PetRepository(context);
            //return _databaseProvider switch
            //{
            //    DatabaseProvider.SQLite => new SQLitePetRepository(context),
            //     DatabaseProvider.SqlServer => new SqlServerPetRepository(context),
            //    _ => throw new NotSupportedException()
            //};
        }

        public IAppointmentsRepository CreateAppointmentRepository()
        {
            var context = GetOrCreateDbContext();
            return new AppointmentRepository(context);
            //return _databaseProvider switch
            //{
            //    DatabaseProvider.SQLite => new SQLiteAppointmentRepository(context),
            //     DatabaseProvider.SqlServer => new SqlServerAppointmentRepository(context),
            //    _ => throw new NotSupportedException()
            //};
        }
    }
}