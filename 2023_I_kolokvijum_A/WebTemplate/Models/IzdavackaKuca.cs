namespace WebTemplate.Models;

public class IzdavackaKuca
{
    [Key]
    public int ID {get;set;}
    public required string nazivKuce{get;set;}
    public required string drzava{get;set;}
    
    [JsonIgnore]
    public List<Ugovor>? ugovori{get;set;}=[];
}