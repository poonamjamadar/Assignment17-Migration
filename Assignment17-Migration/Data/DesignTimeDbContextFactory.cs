using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Assignment17_Migration.Data; // ensure AppDbContext namespace

namespace Assignment17_Migration.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // MySQL connection string
            var connectionString = "server=localhost;database=Assignment17DB;user=root;password=pooni;";
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 37));

            optionsBuilder.UseMySql(connectionString, serverVersion);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
