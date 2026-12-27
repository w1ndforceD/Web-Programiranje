namespace WebTemplate.Models;

public class Angazovan
{
    [Key]
    public int ID {get;set;}
    public required int brojUgovora{get;set;}
    public required DateTime datumPotpisivanjeUgovora{get;set;}
    public Zaposleni? zaposleni {get;set;}
    public Ustanova? ustanova {get;set;}
}