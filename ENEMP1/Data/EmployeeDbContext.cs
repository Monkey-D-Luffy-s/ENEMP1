using ENEMP1.Models;
using Microsoft.EntityFrameworkCore;
using ENEMP1.Models.Dto;

namespace ENEMP1.Data;

public class EmployeeDbContext : DbContext
{
	public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
	{

	}
	public DbSet<Employee> Employees { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.EmployeeId)
            .IsUnique();

        modelBuilder.Entity<Employee>()
			.Property(e => e.Id)
			.HasDefaultValueSql("NEWSEQUENTIALID()");

		modelBuilder.HasSequence<int>("EmployeeIdSequence")
			.StartsAt(302123)
			.IncrementsBy(1);

		modelBuilder.Entity<Employee>()
			.Property(e => e.EmployeeId)
			.HasDefaultValueSql("'APT'+Cast(Next Value For EmployeeIdSequence as Varchar)");

		

        base.OnModelCreating(modelBuilder);
    }

}
