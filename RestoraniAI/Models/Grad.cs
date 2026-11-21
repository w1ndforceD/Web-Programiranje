namespace RestoraniAI.models;

public class Grad
{
    [Key]
    public int ID {get; set;}
    public required string Naziv {get;set;}
    public int BrojStanovnika {get;set;}
    [JsonIgnore] // dodao sam pravio problem jer moze da bude NULL ako se nista ne napise
    public List<Restorani>? Restorani {get;set;}
}