using System.Globalization;

namespace WebTemplate.Models;

public class Student
{
    [Key]
    public int ID {get;set;}
    public required int brojIneksa {get;set;}
    public required string ime {get;set;}
    public required string prezime {get;set;}

    [Range(1900, 2026)]
    public required int godinaRodjenja {get;set;}

    public required string predhodnoZavrsenaSkola {get;set;}

    [JsonIgnore]
    public List<Upis>? Upisi { get; set; } = [];
}