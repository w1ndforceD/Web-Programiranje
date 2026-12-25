namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Materijal> materijaliTB{get;set;}
    public DbSet<Stovariste> stovaristaTB{get;set;}
    public DbSet<MaterijalNaStovaristu> materijaliNaStovaristuTB {get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
