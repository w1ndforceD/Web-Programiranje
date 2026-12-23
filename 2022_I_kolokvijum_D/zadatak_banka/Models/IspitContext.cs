namespace zadatak_banka.Models;

public class IspitContext : DbContext
{
    public DbSet<Banka> BankeTB{get;set;}
    public DbSet<Klijent> KlijentTB{get;set;}
    public DbSet<Racun> RacunTB{get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
