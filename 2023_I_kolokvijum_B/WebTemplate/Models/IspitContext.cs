namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    public DbSet<Fakultet> FakultetiTB{get;set;}
    public DbSet<Student> StudentiTB{get;set;}
    public DbSet<Upis> UpisiTB{get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
