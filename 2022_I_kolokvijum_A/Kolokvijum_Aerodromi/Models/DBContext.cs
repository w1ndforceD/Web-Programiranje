namespace Kolokvijum_Aerodromi.Models;

public class DBContext : DbContext
{
    DbSet<Aerodrom> Aerodromi {get;set;}
    DbSet<Let> Letovi {get;set;}
    DbSet<Letelica> Letelice {get;set;}

    public DBContext(DbContextOptions options) : base(options)
    {
        
    }
}