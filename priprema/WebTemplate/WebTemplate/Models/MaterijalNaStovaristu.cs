namespace WebTemplate.Models;

public class MaterijalNaStovaristu
{
    [Key] 
    public int ID {get;set;}

    public required DateTime datum{get;set;}
    public int kolicina{get;set;}


    public Materijal? materijal{get;set;}
    public Stovariste? stovariste {get;set;}
}