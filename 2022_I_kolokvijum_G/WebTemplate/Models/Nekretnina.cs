namespace WebTemplate.Models;

public class Nekretnina
{
    [Key]
    public int ID {get;set;}   
    public required string tip {get;set;}
    public required string lokacija {get;set;}
    public int brojPredhodnihVlasnika{get;set;} =0;
    public required double vrednost{get;set;}

    [JsonIgnore]
    public List<Poseduje> uVlasnistvu{get;set;} = [];
}