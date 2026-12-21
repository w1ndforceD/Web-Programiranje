namespace kolokvijum_Bolnica.Models;

public class Lekar {
    
    [Key]
    public int indetifikacioni_broj {get;set;}

    public required string Ime{get;set;}
    public required string Prezime{get;set;}
    public required DateTime DatumRodjenja{get;set;}
    public required DateTime DatumDiplomiranja{get;set;}
    public DateTime? DatumDobijanjaLicence{get;set;}

}