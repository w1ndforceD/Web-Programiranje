using System.Globalization;

namespace RestoraniAI.models;

public class Restorani
{
    [Key]
    public int ID {get;set;}
    public required string Naziv {get;set;}
    public required string TipHrane {get;set;}
    public double ZbirOcena {get;set;}
    public int BrojOcena {get;set;}

    [NotMapped]
    public double ProsecnaOcena
    {
        get
        {
            if (BrojOcena == 0) return 0;
            return ZbirOcena / BrojOcena;
        }
    }   

    [JsonIgnore]
    public Grad? grad{get;set;}
}