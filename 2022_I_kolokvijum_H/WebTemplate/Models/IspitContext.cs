namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    public DbSet<Alubum> AlbumiTB {get;set;}
    public DbSet<Numera> NumereTB {get;set;}
    public DbSet<Autor> AutoriTB {get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
