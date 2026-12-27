namespace WebTemplate.Models;

public class Iznajmljivanje
{
    [Key]
    public int ID {get;set;}
    public required DateTime datumIznajmljivanja {get;set;}
    public required int rokVracanja{get;set;}
    public Korisnik? korisnik{get;set;}
    public Knjiga? knjiga {get;set;}
}