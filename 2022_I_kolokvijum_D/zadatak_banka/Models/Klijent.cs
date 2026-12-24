namespace zadatak_banka.Models;

public class Klijent
{
    [Key]
    public int ID {get;set;}
    
    public required string Ime {get;set;}
    public required string Prezime {get;set;}
    public required DateTime DatumRodjenja{get;set;}
    [Phone]
    public required string brojTelefona {get;set;}

    [JsonIgnore]
    public List<Racun>? Racuni {get;set;}
}