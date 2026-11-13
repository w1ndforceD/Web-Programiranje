namespace vezbanje.Models;

public class Student
{
    [Key]
    public required int ID { get; set;}
    public required int brojIndeksa {get;set;}
    public required string ime {get;set;}
    public required string prezime {get;set;}
    public double prosek {get;set;}

}