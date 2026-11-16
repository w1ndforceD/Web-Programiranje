namespace Fakultet.Models;

public class FakultetContext : DbContext
{
    public DbSet<Predmet> predmet {get;set;}
    public FakultetContext(DbContextOptions options) : base(options)
    {
        
    }
}