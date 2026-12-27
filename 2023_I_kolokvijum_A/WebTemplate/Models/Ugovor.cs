namespace WebTemplate.Models;

public class Ugovor
{
    [Key]
    public int ID {get;set;}
    public required DateTime datumPotpisivanje{get;set;}
    public required int brojUgovora{get;set;}
    public Autor? autor{get;set;}
    public IzdavackaKuca? izdavackaKuca{get;set;}
    public Knjiga? knjiga{get;set;}
}