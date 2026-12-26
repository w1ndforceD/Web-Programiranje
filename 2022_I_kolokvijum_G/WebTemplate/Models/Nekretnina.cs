namespace WebTemplate.Models;

public class Nekretnina
{
    [Key]
    public int ID {get;set;}   
    public required string tip {get;set;}
    public required string lokacija {get;set;}
    public required int brojPredhodnihVlasnika{get;set;}
    public required double vrednost{get;set;}

    [JsonIgnore]
    public List<Poseduje> uVlasnistvu{get;set;} = [];
}