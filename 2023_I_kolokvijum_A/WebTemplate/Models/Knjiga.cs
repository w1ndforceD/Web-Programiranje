namespace WebTemplate.Models;

public class Knjiga
{
    [Key]
    public int ID {get;set;}
    public required string naslov {get;set;}
    public required DateTime datumObjavljivanja {get;set;}
    public required int brojStranica{get;set;}
    public required string zanr {get;set;}
    [StringLength(13, MinimumLength =13, ErrorMessage = "ISBN broj mora biti 13 cifara!")]
    public required string ISBN {get;set;}
    public Autor? autor{get;set;}
    
}