namespace Kolokvijum_Aerodromi.Models;

public class Aerodrom
{
    [Key]
    public int ID {get;set;}
    public required string Naziv {get;set;}
    [StringLength(3)]
    public required string Kod {get;set;}
    public required string Lokacija {get;set;}
    public required int KapacitetMogucihLetelica{get;set;}
    public required int KapacitetPutnika {get;set;}

    //Nisam stavio na vreme
    [JsonIgnore]
    [InverseProperty("PolazniAerodrom")]
    public List<Let>? DolazniLetovi {get;set;}

    [JsonIgnore]
    [InverseProperty("OdredisniAerodrom")]
    public List<Let>? OdlazniLetovi {get;set;}
}