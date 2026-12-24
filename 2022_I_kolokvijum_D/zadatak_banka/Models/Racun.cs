namespace zadatak_banka.Models;

public class Racun
{
    [Key]
    public int ID {get;set;}

    public required DateTime DatumOtvaranjaRacuna {get;set;}
    public required int brojRacuna {get;set;}
    public required decimal StanjeNaRacunu {get;set;}
    public required decimal KolicinaPodignutogNovca{get;set;}
    public Klijent? klijent {get;set;}
    public Banka? banka {get;set;}
}