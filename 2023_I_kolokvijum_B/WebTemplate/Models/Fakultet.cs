namespace WebTemplate.Models;

public class Fakultet
{
    [Key]
    public int ID {get;set;}
    public required string naziv{get;set;}
    public required string adresa{get;set;}
    [Phone]
    public required string brojTelefona{get;set;}
    [EmailAddress]
    public required string Email{get;set;}

    [JsonIgnore]
    public List<Upis>? upisi{get;set;} =[];

}