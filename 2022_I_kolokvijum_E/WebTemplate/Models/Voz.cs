namespace WebTemplate.Models;

public class Voz
{
    [Key]
    public int ID{get;set;}
    public required int maxKapacitetPutnika{get;set;}
    public required DateTime datumProizvodnje{get;set;}
    public required int maxBrzinaU_kmh{get;set;}
    public required decimal tezinaUTonama{get;set;}

    [JsonIgnore]
    public List<Saobraca>? saobracaju {get;set;}

}