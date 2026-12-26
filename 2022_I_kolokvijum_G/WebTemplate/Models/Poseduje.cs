namespace WebTemplate.Models;

public class Poseduje
{
    [Key]
    public int ID {get;set;}   
    public required DateTime datumKupovine {get;set;}
    public required int brojUgovora {get;set;}
    public required double isplacenaVrednost {get;set;} 
    public Vlasnik? vlasnik {get;set;}
    public Nekretnina? nekretnina {get;set;}
}