namespace WebTemplate.Models;

public class Numera
{
    [Key]
    public int ID {get;set;}
    public required string naziv {get;set;}
    public decimal trajanjeUMinutima {get;set;}
    public required string zanr{get;set;}
    public int brojUcesnikaUIzvodjenju {get;set;}
    public Alubum? album {get;set;}
}