using System.Runtime.Serialization;

namespace Akvarijum_zadatak.Models;

public class Rezervoar{
    [Key]
    public int ID {get;set;}

    [StringLength(6, MinimumLength = 6, ErrorMessage ="Mora 6 :(")]
    public required string JedinstvenaSifra {get;set;}
    public required double Zapremina  {get;set;}
    public required double Temperatura  {get;set;}
    public DateTime DatumPoslednjegCiscenja {get;set;}
    public int? FrekvencijaCiscenja {get;set;}
    public int Kapacitet{get;set;}
    public int Brojtrenriba{get;set;}=0;
}