using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Pollyglot.Data.Data
{
    public class PollyglotContextFactory : IDesignTimeDbContextFactory<PollyglotContext>
    {
        public PollyglotContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Pollyglot.Intranet");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<PollyglotContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new PollyglotContext(optionsBuilder.Options);
        }
    }
}
