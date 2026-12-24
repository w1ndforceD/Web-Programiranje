namespace zadatak_banka.Models;

public class Banka
{
    [Key]
    public int ID {get;set;}
    public required string naziv {get;set;}
    public required string lokacija {get;set;}

    [Phone]
    public required string brojTelefona { get; set; }
    public int brojZaposlenih {get;set;}

    [JsonIgnore]
    public List<Racun>? Racuni {get;set;}

}