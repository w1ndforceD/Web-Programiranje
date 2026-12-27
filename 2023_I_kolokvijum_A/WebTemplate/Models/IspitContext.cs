namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    public DbSet<Autor> AutoriTB{get;set;}
    public DbSet<IzdavackaKuca> IzdavackeKuceTB{get;set;}
    public DbSet<Knjiga> KnjigeTB{get;set;}
    public DbSet<Ugovor> UgovoriTB{get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
