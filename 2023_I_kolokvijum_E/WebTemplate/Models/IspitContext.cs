namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Iznajmljivanje> IznajmljivanjeTB {get;set;}
    public DbSet<Knjiga> KnjigaTB {get;set;}
    public DbSet<Korisnik> KorisnikTB {get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
