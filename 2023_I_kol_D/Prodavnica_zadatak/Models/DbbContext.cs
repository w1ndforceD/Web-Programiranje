namespace Prodavnica_zadatak.Models;

public class DbbContext : DbContext
{
    //ovde idu tabele
    public DbSet<Proizvod> Proizvodi {get;set;}
    public DbSet<Prodavnica> Prodavnica {get;set;}
    public DbSet<Magacin> Magacin {get;set;}

    public DbbContext(DbContextOptions options) : base(options)
    {
        
    }
}