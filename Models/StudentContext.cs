using vezbanje.Models;

public class StudentContext : DbContext
{
    public DbSet<Student> Studenti {get;set;}

    public StudentContext(DbContextOptions options) : base(options)
    {
        
    }
}
