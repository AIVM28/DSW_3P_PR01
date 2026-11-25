
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DSW_3P_PR01.Data
{
    public class PostgreSqlDbContextFactory :
        IDesignTimeDbContextFactory<PostgreSqlDbContext>
    {
        public PostgreSqlDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddJsonFile(
                    "appsettings.Development.json",
                    optional: true
                )
                .Build();

            var connectionString =
                configuration.GetConnectionString("PostgreSqlConnection");

            var optionsBuilder =
                new DbContextOptionsBuilder<PostgreSqlDbContext>();

            optionsBuilder.UseNpgsql(connectionString);

            return new PostgreSqlDbContext(optionsBuilder.Options);
        }
    }
}
