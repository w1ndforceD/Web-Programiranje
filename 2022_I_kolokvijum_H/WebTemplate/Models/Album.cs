namespace WebTemplate.Models;

public class Alubum
{
    [Key]
    public int ID {get;set;}
    public required string naziv{get;set;}
    public required int godinaIzavanja {get;set;}
    public required string nazivKuceIzdavanja {get;set;}
    public Autor? autor {get;set;}
    [JsonIgnore]
    public List<Numera>? numere {get;set;} = [];
}