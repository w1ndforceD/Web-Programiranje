namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Nekretnina> NekretnineTB {get;set;}
    public DbSet<Vlasnik> VlasnikTB {get;set;}
    public DbSet<Poseduje> PosedujeTB {get;set;}


    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
