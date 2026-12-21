namespace Akvarijum_zadatak.Models;
public class Akvarijum
{                           
    [Key]
    public int ID{get;set;}

    public DateTime Datumdod {get;set;}
    public required int Brojvrste{get;set;}
    public  Rezervoar rezervoar {get;set;}
    public Riba riba{get;set;}

}