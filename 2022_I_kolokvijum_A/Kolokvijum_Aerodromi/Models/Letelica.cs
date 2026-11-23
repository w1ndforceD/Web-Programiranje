namespace Kolokvijum_Aerodromi.Models;

public class Letelica
{
     [Key]
    public int ID {get; set;}
    public required string Naziv{get;set;}
    public required int BrojPutnika{get;set;}
    public required int BrojClanaPosade{get;set;}
    public required int BrojMotora{get;set;}
    [JsonIgnore]
    public List<Let>? Letovi{get;set;}
}