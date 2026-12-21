namespace Akvarijum_zadatak.Models;
public class Riba
{
    [Key]
    public int ID{get;set;}
    public required string Naziv {get;set;}
    public required double masa {get;set;}
    public int? godine{get;set;}

}