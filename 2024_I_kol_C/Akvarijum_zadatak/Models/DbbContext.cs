namespace Akvarijum_zadatak.Models;

public class DbbContext : DbContext
{
    public DbSet<Riba> Ribe {get;set;}
    public DbSet<Rezervoar> Rezervoari {get;set;}
    public DbSet<Akvarijum> Akvarijumi {get;set;}

    public DbbContext(DbContextOptions options) : base(options)
    {
        
    }
}