namespace WebTemplate.Models;

public class Ustanova
{
    [Key]
    public int ID {get;set;}
    public required string naziv {get;set;}
    public required string adresa {get;set;}
    [Phone] //vrv nepotrebno
    public required string brojTelefona{get;set;}
    [EmailAddress]// isto
    public required string Email{get;set;}

    [JsonIgnore]
    public List<Angazovan>? angazmani {get;set;} =[];
    
}