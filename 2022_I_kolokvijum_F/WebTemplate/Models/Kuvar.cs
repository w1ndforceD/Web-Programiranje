using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace WebTemplate.Models;

public class Kuvar
{
    [Key]
    public int ID {get;set;}
    public required string ime{get;set;}
    public required string prezime{get;set;}
    public DateTime datumRodjenja{get;set;}
    public string strucnaSprema{get;set;}


    [JsonIgnore]
    public List<Zaposlenje>? zaposlenje {get;set;}=[];
}