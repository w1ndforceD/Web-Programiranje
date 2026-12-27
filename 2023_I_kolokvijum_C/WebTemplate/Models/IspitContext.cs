namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    public DbSet<Ustanova> UstanovaTB {get;set;}
    public DbSet<Zaposleni> ZaposleniTB {get;set;}
    public DbSet<Angazovan> AngazovaniTB {get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
