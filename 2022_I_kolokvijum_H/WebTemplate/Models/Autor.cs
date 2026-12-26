namespace WebTemplate.Models;

public class Autor
{
    [Key]
    public int ID {get;set;}
    public required string ime {get;set;}
    public required string prezime {get;set;}
    public required DateTime datumRodjenja {get;set;}
    public required int godinaIzavanjaPrvogAlbuma {get;set;}
    [JsonIgnore]
    public List<Alubum>? Albumi{get;set;} = [];
}