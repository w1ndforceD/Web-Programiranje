namespace WebTemplate.Models;

public class Zaposleni
{
    [Key]
    public int ID {get;set;}
    [StringLength(13, MinimumLength = 13, ErrorMessage ="Maticni broj mora da ima 13 cifara")] //nepotrebno vrv
    public required string maticniBR {get;set;}
    public required string ime {get;set;}
    public required string prezime {get;set;}
    public required DateTime datumRodjenja {get;set;}
    [Phone] // i ovo vrv nepotrebno
    public required string brojTelefona{get;set;}

    [JsonIgnore]
    public List<Angazovan>? angazovan {get;set;} =[];

}