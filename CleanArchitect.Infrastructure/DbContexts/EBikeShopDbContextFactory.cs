using CleanArchitect.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class EBikeShopDbContextFactory : IDesignTimeDbContextFactory<EBikeShopDbContext>
{
	public EBikeShopDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<EBikeShopDbContext>();

		// Use your real local server connection details:
		optionsBuilder.UseSqlServer("Server=.; Database=EBikeShopDbContext2; User Id=sa; password=123; TrustServerCertificate=True; Trusted_Connection=False; MultipleActiveResultSets=true;");

		return new EBikeShopDbContext(optionsBuilder.Options);
	}
}
