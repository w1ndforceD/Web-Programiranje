namespace Prodavnica_zadatak.Models;

public class Proizvod
{
    [Key]
    public int ID {get;set;}

    public required string Naziv {get;set;}

    [StringLength(13, MinimumLength = 13, ErrorMessage ="Mora 13 baki")]
    public required string Indetifikator{get;set;}

    public required DateTime DatumProizvodnje {get;set;}
    public required DateTime RokTrajanja {get;set;}

    public List<Magacin>? Magacin { get; set; }
    //nedovrseno
}