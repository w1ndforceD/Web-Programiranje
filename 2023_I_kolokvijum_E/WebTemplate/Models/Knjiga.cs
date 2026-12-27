namespace WebTemplate.Models;

public class Knjiga
{
    [Key]
    public int ID {get;set;}
    public required string naslov {get;set;}
    public DateTime datumIzdavanja {get;set;}
    public required string autor {get;set;}
    public required string zanr {get;set;}
    public int brojDostupnih {get;set;}
    [JsonIgnore]
    public List<Iznajmljivanje>? iznajmljivanje {get;set;}=[];
}