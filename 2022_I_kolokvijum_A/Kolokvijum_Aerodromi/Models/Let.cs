namespace Kolokvijum_Aerodromi.Models;

public class Let
{
    [Key]
    public int ID {get; set;}
    public required string Naziv{get;set;}
    public int BrojPutnika{get;set;}
    public DateTime DatumPoletanja {get;set;}
    public DateTime DatumSletanja {get;set;}
    public Aerodrom? PolazniAerodrom{get;set;}
    public Aerodrom? OdredisniAerodrom{get;set;}
    public Letelica? Letelica{get;set;}
}