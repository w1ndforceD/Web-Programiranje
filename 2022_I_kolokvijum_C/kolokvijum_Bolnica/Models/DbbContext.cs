namespace kolokvijum_Bolnica.Models;

public class DbbContext : DbContext
{
   public DbSet<Bolnica> Bolnice {get; set;} 

   public DbbContext(DbContextOptions options) : base(options)
    {
        
    }
}