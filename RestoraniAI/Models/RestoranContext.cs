namespace RestoraniAI.models;

public class RestoranContext : DbContext
{
    //Pravimo tabele
    public DbSet<Restorani> Restorani {get;set;}
    public DbSet<Grad> Gradovi {get;set;}

    public RestoranContext(DbContextOptions options) : base(options)
    {
        
    }

}