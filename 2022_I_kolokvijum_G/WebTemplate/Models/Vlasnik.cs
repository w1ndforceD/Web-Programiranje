namespace WebTemplate.Models;

public class Vlasnik
{
    [Key]
    public int ID {get;set;}   
    public required string ime{get;set;}
    public required string prezime{get;set;}
    public required DateTime datumRodjenja{get;set;}
    public required string mestoRodjenja{get;set;}

    [JsonIgnore]
    public List<Poseduje>? poseduje {get;set;} = [];
}