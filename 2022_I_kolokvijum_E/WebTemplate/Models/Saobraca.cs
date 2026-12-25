namespace WebTemplate.Models;

public class Saobraca
{
    [Key]
    public int ID {get;set;}

    public required int brojPutnika{get;set;}
    public required decimal cenaKarte{get;set;}
    public required DateTime datumKadaJeSaobracao {get;set;}

    //upitno
    public Grad? PolazniGrad {get;set;}
    public Grad? OdredisniGrad{get;set;}
    public Voz? voz{get;set;}
}