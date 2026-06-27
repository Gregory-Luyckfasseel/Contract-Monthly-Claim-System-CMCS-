using CMCS.Models;
using Microsoft.EntityFrameworkCore;

namespace CMCS.Tests
{
    public abstract class TestBase
    {
        protected CMCSdbContext GetDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<CMCSdbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new CMCSdbContext(options);
        }
    }
}
