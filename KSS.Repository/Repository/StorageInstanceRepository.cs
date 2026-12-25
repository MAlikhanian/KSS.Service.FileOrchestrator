using KSS.Data.DbContexts;
using KSS.Entity;
using KSS.Repository.IRepository;

namespace KSS.Repository.Repository
{
    public class StorageInstanceRepository : BaseRepository<MainDbContext, StorageInstance>, IStorageInstanceRepository
    {
        public StorageInstanceRepository(MainDbContext dbContext) : base(dbContext) { }
    }
}
