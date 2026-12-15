using Microsoft.EntityFrameworkCore;
using Repositories.Models;

namespace Tests.Repositories
{
    /// <summary>Creates an empty database for the tests from Database/create.sql, and deletes it afterwards.</summary>
    public class DatabaseFixture : IDisposable
    {
        // Deleted on every run, so it must never be the name of the real database.
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=API_project359_Tests;Trusted_Connection=True;TrustServerCertificate=True";

        public DatabaseFixture()
        {
            using ShopContext context = CreateContext();
            context.Database.EnsureDeleted();
            CreateEmptyDatabase();
            context.Database.ExecuteSqlRaw(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "create.sql")));
        }

        public ShopContext CreateContext()
        {
            return new ShopContext(new DbContextOptionsBuilder<ShopContext>().UseSqlServer(ConnectionString).Options);
        }

        public void Dispose()
        {
            using ShopContext context = CreateContext();
            context.Database.EnsureDeleted();
        }

        // A context without entities creates the database without tables, so that they come from create.sql.
        private static void CreateEmptyDatabase()
        {
            using DbContext context = new DbContext(new DbContextOptionsBuilder().UseSqlServer(ConnectionString).Options);
            context.Database.EnsureCreated();
        }
    }
}
