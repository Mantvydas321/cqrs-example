using Microsoft.EntityFrameworkCore;
using NationalPopulationRegister.Model;

namespace NationalPopulationRegister.Database;

public class DatabaseContext : DbContext
{
    public DbSet<PersonEntity> People { get; set; }
    
    public DatabaseContext(DbContextOptions options) : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<Address>();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersonEntityTypeConfiguration).Assembly);
    }
}