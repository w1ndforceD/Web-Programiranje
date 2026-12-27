using System.Runtime.InteropServices;

namespace WebTemplate.Models;

public class Autor
{
    [Key]
    public int ID {get;set;}
    public required string ime{get;set;}
    public required string prezime{get;set;}
    public DateTime datumRodjenja {get;set;}

    [AllowedValues('Z', 'M', ErrorMessage ="Unesite pol Z ili M")]//verovatno ne treba
    public required char pol{get;set;}

    [JsonIgnore]
    public List<Ugovor>? ugovori{get;set;}=[];

    [JsonIgnore]
    public List<Knjiga>? knjige{get;set;}=[];
}