namespace RestoraniAI.models;

public class Grad
{
    [Key]
    public int ID {get; set;}
    public required string Naziv {get;set;}
    public int BrojStanovnika {get;set;}
    public List<Restorani> Restorani {get;set;}
}