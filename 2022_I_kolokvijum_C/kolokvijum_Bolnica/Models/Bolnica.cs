namespace kolokvijum_Bolnica.Models;

public class Bolnica
{
    [Key]
    
    public int ID {get;set;}
    public required string Naziv { get; set; }
    public required string Lokacija {get;set;}
    public required int broj_Odeljenje {get;set;}
    public required int broj_Osoblja {get;set;}
    public int? broj_Telefona{get;set;}
}