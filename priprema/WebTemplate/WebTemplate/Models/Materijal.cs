namespace WebTemplate.Models;

public class Materijal
{
    [Key]
    public int ID{get;set;}
    [StringLength(6, MinimumLength =6, ErrorMessage ="premasen broj cifara")]
    public required string sifra{get;set;}
    public required string naziv{get;set;}
    public required double cena {get;set;}
    public required string Proizvodjac{get;set;}

    [JsonIgnore]
    public List<MaterijalNaStovaristu>? materijaliNaStovaristu{get;set;} = [];

}