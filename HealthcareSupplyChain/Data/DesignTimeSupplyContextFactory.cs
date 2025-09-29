using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HealthcareSupplyChain.Data
{
    public class DesignTimeSupplyContextFactory : IDesignTimeDbContextFactory<SupplyContext>
    {
        public SupplyContext CreateDbContext(string[] args)
        {
           
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)  
                .AddEnvironmentVariables()
                .Build();

            var cs = config.GetConnectionString("SupplyContext")
                     ?? "Server=(localdb)\\MSSQLLocalDB;Database=HealthcareSupplyChain;Trusted_Connection=True;MultipleActiveResultSets=true";

            var options = new DbContextOptionsBuilder<SupplyContext>()
                .UseSqlServer(cs)
                .Options;

            return new SupplyContext(options);
        }
    }
}
