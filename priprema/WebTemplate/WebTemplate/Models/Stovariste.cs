namespace WebTemplate.Models;

public class Stovariste
{
    [Key]
    public int ID {get;set;}
    public required string Ime{get;set;}
    public required string AdresaS{get;set;}
    [Phone]
    public required string brojTelefona {get;set;}

    [JsonIgnore]
    public List<MaterijalNaStovaristu>? materijalNaStovaristu{get;set;}
}