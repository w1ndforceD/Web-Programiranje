namespace Kolokvijum_Aerodromi.Models;

public class DBContext : DbContext
{
    public DbSet<Aerodrom> Aerodromi {get;set;}
    public DbSet<Let> Letovi {get;set;}
    public DbSet<Letelica> Letelice {get;set;}

    public DBContext(DbContextOptions options) : base(options)
    {
        
    }
}