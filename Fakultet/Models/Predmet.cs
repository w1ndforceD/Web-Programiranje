using System.ComponentModel.DataAnnotations;

namespace Fakultet.Models;

public class Predmet
{
    [Key]
    public int ID {get; set;}
    public required string Naziv {get;set;}
    public required string SifraPredmeta {get;set;}
    public required int ESPB {get;set;}
    public required int semestar {get;set;}
    
}