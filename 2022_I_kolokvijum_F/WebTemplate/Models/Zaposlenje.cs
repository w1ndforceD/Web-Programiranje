namespace WebTemplate.Models;

public class Zaposlenje
{
    [Key]
    public int ID {get;set;}

    public DateTime datumZaposlenja{get;set;}
    public decimal plata {get;set;}
    public string pozicija{get;set;}
    public Kuvar? kuvar {get;set;}
    public Restoran? restoran {get;set;}
}