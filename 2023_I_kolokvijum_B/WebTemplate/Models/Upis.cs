namespace WebTemplate.Models;

public class Upis
{
    [Key]
    public int ID {get;set;}
    public required string naziv{get;set;}
    public required DateTime datumUpisivanja{get;set;}
    public int ESPBkadaJeUpsao{get;set;}

    public Student? student { get; set; }
    public Fakultet? fakultet { get; set; }
}