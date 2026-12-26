namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Kuvar> KuvarTB {get;set;}
    public DbSet<Restoran> RestoranTB {get;set;}
    public DbSet<Zaposlenje> ZaposlenjeTB {get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
