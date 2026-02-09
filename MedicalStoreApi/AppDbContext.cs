using System.Collections.Generic;
using MedicalStoreApi.Model;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<AdminUser> AdminUser { get; set; }
	public DbSet<Medicine> Medicines { get; set; }
	public DbSet<Category> Categories { get; set; }
	public DbSet<SubCategory> SubCategory { get; set; }
}
