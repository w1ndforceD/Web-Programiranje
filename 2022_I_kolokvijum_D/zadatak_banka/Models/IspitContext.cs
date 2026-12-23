namespace zadatak_banka.Models;

public class IspitContext : DbContext
{
    public DbSet<Banka> BankeTB{get;set;}
    

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
