using Microsoft.EntityFrameworkCore.Storage;
using Repositories.Models;

namespace Tests.Repositories
{
    /// <summary>Runs each test in a transaction that is rolled back, so that tests do not affect each other.</summary>
    [Collection(DatabaseCollection.Name)]
    public abstract class RepositoryTestBase : IDisposable
    {
        private readonly IDbContextTransaction transaction;

        protected RepositoryTestBase(DatabaseFixture database)
        {
            Context = database.CreateContext();
            transaction = Context.Database.BeginTransaction();
        }

        protected ShopContext Context { get; }

        public void Dispose()
        {
            transaction.Dispose();
            Context.Dispose();
            GC.SuppressFinalize(this);
        }

        protected async Task Save(params object[] entities)
        {
            Context.AddRange(entities);
            await Context.SaveChangesAsync();
            ForgetLoadedEntities();
        }

        // Makes the next query read from the database instead of returning objects already in memory.
        protected void ForgetLoadedEntities()
        {
            Context.ChangeTracker.Clear();
        }
    }
}
