namespace WebTemplate.Models;

public class Restoran
{
    [Key]
    public int ID {get;set;}
    public required string nazivRestorana {get;set;}
    public required int maksimalanBrojGostiju {get;set;}
    public int maksimalanBrKuvara {get;set;}
    
    [Phone]
    public required string brojTelefona{get;set;}

    [JsonIgnore]
    public List<Zaposlenje>? zaposlenje {get;set;}=[];
}