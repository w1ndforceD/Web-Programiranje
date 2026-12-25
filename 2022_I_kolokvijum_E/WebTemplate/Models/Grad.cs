namespace WebTemplate.Models;

public class Grad
{
    [Key]
    public int ID {get;set;}
    public required string naziv{get;set;}
    public required string lokacija{get;set;}
    public int brojKoloseka{get;set;}
    public int brojStanovnika{get;set;}

    [JsonIgnore]
    [InverseProperty("PolazniGrad")]
    public List<Saobraca>? saobracajuOD {get;set;}
    
    [JsonIgnore]
    [InverseProperty("OdredisniGrad")]
    public List<Saobraca>? saobracaDO {get;set;}
}