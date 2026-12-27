namespace WebTemplate.Models;

public class Korisnik
{
    [Key]
    public int ID {get;set;}
    public required string indetifikatorBib {get;set;}
    public required string ime {get;set;}
    public required string prezime {get;set;}
    public required DateTime datumRodjenja {get;set;}
    [AllowedValues('M', 'Z', ErrorMessage =("Unesite M ili Z"))]
    public required char pol {get;set;}
    [Range(0,5, ErrorMessage ="Korisnik ne moze da izjami vise od 5 ili manje od 0 knjiga")]
    public required int brojIznajmljenihKnjiga {get;set;}

    [JsonIgnore]
    public List<Iznajmljivanje>? iznajmljivanje {get;set;}=[];
}