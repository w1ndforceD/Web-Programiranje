namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    public DbSet<Grad> GradoviTB{get;set;}
    public DbSet<Saobraca> SaobracaTB{get;set;}
    public DbSet<Voz> VozoviTB{get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
