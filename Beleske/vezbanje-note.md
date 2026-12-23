e# vezbanje-note
# Da bismo napravili projekat trebamo da otkucamo:

1. "dotnet create webapi/app" - (Mozemo da stavimo -o pa posle o cemo da imenujemo folder)
2. "dotnet watch run" - (Da upalimo)
3. [?] dotnet dev-certs https --trust– instaliranje lokalnog sertifikata za https protokol (za korišćenje SSL) , ovo nisam nikad probar

# Neke druge komande
1) dotnet publish, ovo kreira publish folder gde su izvrsne dadoteke 
  - > dotnet clean


- Instalirao sam swagger video sam na net

# Mini git komande za konzolu:
1. git init
2. git add .
3. git commit -m "blabla"
4. git branch -M main
5. git remote add origin https://github.com/w1ndforceD/Web-Programiranje.git
6. git push -u origin main

- Za skidanje
1. git clone https://github.com/w1ndforceD/Web-Programiranje.git
2. cd repozitorijum
3) opciono: code .

- Za everyday work
1. git pull
2. git status


# Zadaci

1) „Evidencija Studenata” [AI] 

Opis zadatka:

Napraviti Web API koji omogućava pamćenje i pretragu studenata u SQLite bazi podataka.

Svaki student ima sledeće podatke:

- Id (jedinstveni broj studenta u bazi)
- BrojIndeksa (tekst, npr. "18520")
- Ime (tekst)
- Prezime (tekst)
- Prosek (decimalni broj, npr. 8.75)


### MINI template koristan kinda ###
1. Korak dodamo pakete
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.14
(Nekad ne mora ova verzija pored ako sve radi moze samo bez al posto je ovde .NET 10.0 mora tako)

2. Korak napravimo Implicit.cs i dodamo globalne 
```C#
global using Microsoft.EntityFrameworkCore; // ovo je za bazu podataka (DbContext, DbSet, ToListAsync() itd)
global using Microsoft.AspNetCore.Mvc; // ovo je za kontrolere ([HttpGet], [HttpPost], ControllerBase)
global using vezbanje.Models; // ovo je da kontroleri automatski vide nase klase
global using System.ComponentModel.DataAnnotations; // ovo je da mozemo da koristimo oznaku [Key] pk
global using System.ComponentModel.DataAnnotations.Schema;// ovo je za [NotMapped] (racunamo neke vrednosti koje ne idu u bazu ostaju lokalno npr prosecna ocena)
global using System.Text.Json.Serialization;// ovo je za [JsonIgnore] (da JSON ne upadne u beskonacnu petlju)
```

3. Korak napravimo Folder Models i klasu Student.cs
- dodamo potrebne atribute, i koristimo [Key] za kljuc tabele ID u ovom slucaju i prefix required za atribute koje korisnik mora da unese
- Bitno za using 
```C++ 
  namespace vezbanje.Models; // vezbanje je ime projekta!!! .Models folder tako isto i za Controlers
```
- dosta bitna stvar jesu i [NotMapped] za stvari koje ne cuvamo u bazi nego racunamo lokalno i [JsonIgnore] da kad nebih pokrenuo aplikaciju iz zatrazio podatke da nebi upao u beskonacnu petlju
- Primeri za [NotMapped] i [JsonIgnore]
```C#
    [NotMapped]
        public double ProsecnaOcena
        {
            get
            {
                if (BrojOcena == 0) return 0;
                return ZbirOcena / BrojOcena;
            }
        }   
        
        [JsonIgnore]
        public Grad grad{get;set;}

        //U Grad.cs se dodaje ? pored liste da označiš da je to polje opciono (može biti null pri unosu):
        public List<Restorani>? Restorani { get; set; } 

        //Kada recimo zadatak kaze da moze npr neki string da ima najvise 3 karaktera koritimo ovako nesto
        [StringLenght(3)]
        public required string Kod {get; set;}

        //Fazon vrv ne mora ali lepo (dozvoljava + za npr +381)
        [Phone]
        public int brojTelefona {get;set;}

        //da provreva da su samo stringovi isto nepotrebno 
        [RegularExpression(@"^\D+$", ErrorMessage = "Cifre nisu dozvoljene.")]
public string Ime { get; set; }
```


4. Korak pravimo StudentContext.cs (DbContext.cs) u Models folderu (Povezivanje sa bazom)
- Pravimo samu klasu i da nasa klasa nasledjuje [: DbContext], da bi povuko odatke
- pravimo DbSet, da bi napravili tabelu u bazi ( u bazi napravi tabelu koja se zove studenti, gde je svaki red jedan Student).
     **kolone**
*red* [ ][ ][ ]

```C#
  DbSet<Student> Studenti { get; set; }

  public StudentContext(DbContextOptions options) : base(options)
```

5. Korak povezivanje baze u appsettings.json i Program.cs
- Sad prebacimo se na appsettigns.json i dodamo connection string evo sta treba da dopisemo ispod AllowedHosts (mora se doda zarez btw):
```JSON
  ,
  "ConnectionStrings": {
    "StudentCS": "Data Soucre=Student.db" // ovo znaci "Sve podatke cuvaj u lokalnom fajlu Student.db"
  }
```
- Sad se prebacujemo u Program.cs, i brisemo onaj weather template, ostavljamo AddOpenApi();, i dodajemo:
```C#
  // ovo govori .NETu da on treba da aktivira podrsku za kontrolne fajlove u Controllers folderu
  builder.Services.AddControllers().AddXmlDataContractSerializerFormatters();

  //povezujemo StudentContext.cs sa SqLite bazom preko connection stringa 
  builder.Services.AddDbContext<StudentContext> 
  (options =>{
      options.UseSqlite(builder.Configuration.GetConnectionString("StudentCS"));
      //Povezuje se na SQLite koristeci connection string iz appsettings.json-a "StudentiCS"
  });


  var app = builder.Build();

  //Pipline podasavanja da se promeni okruzenje 
  if (app.Environment.IsDevelopment()) //dok sam u development mogu da vidim dokumentaciju u suprotno kada je u production modu onda se ono iskljucuje iz bezbednosnih razloga (na net necu da mi vide recimo spisak svih ruta)
  {
      app.MapOpenApi();// generise specifikaciju za API to mi omogucava da vidim listu svih ruta, modale i da ih testiram
  }

  app.UseHttpsRedirection();// da mi koristio preusmeravananje na sifrovan i sertifikovan protokol https jer necu http

  // mapiramo rude iz nasih kontrolera
  app.MapControllers();
```

6. Korak kreiranje SQLite baze preko migracije, EF Core vidi Student.cs i StudentContext.cs i kreira sta treba

- Pravimo migraiju (Nacrt tabele) 
**"dotnet ef migrations add V1"**, ovo pravi folder Migrations i u njemu C# fajl koji opisuje tabelu Studenti, a V1 je samo naziv. 
# Ako zelimo da izbrisemo ef migrations remove , ili dotnet ef migrations remove isk nisam probao il jedno il drugo radi

- Primenimo migraciju (pravi bazu na disku)
**"dotnet ef database update"** , ovo radi da EF stavara fajl Studenti.db a unutar njega tabelu Studenti.

7. Korak da napunimo StudentController.cs (ovde pisemo metode akcije kotrolera, obradjuju Http zahteve)

- Na vrh treba dodamo 
[Route("[controller]")] ili [Route("Predmet")]
[ApiController]

[Route("[controller]")], ako ipak izaberemo ovo onda na vrhu http upita upisujemo ako se zove AutoController /Auto/ImeMetode
[Route("Predmet")], ako ovo samo ime kaze da ce biti /Predmet/ImeMetode

[InverseProperty("OdredisniAerodrom")], dve klase imaju više od jedne veze između sebe, pa EF ne zna koje navigation propertije da upari.

- Trebaju nam [HttpPost] i 2 [HttpGet] metode
```C#
    public StudentContext Context {get;set;}
    //Konstruktor za .NET ovde on ubacuje pristup bazi (Dependency Injection)
    public StudentController(StudentContext context)
    {
        Context=context;
    }
```
- Ubacivanje
```C#
//Upis studenata u bazu (Ona POST metoda)
    [HttpPost("DodajStudenta")]
    public async Task<ActionResult> Dodaj([FromBody] Student student)
    {
        try
        {
            // kazemo bazi dodaj novog studenta u tabelu Studenti
            await Context.Studenti.AddAsync(student);

            //sacuvaj sve promene na disk u SQLite
            await Context.SaveChangesAsync();

            //Vracamo HTTP status 201 (Created) i poruku sa ID-jem koji je baza sama dodelia
            return StatusCode(201, $"Student {student.brojIndeksa} {student.ime} {student.prezime} je dodat sa ID-jem: {student.ID}");
        }catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }
```

- Trazenje nesto iz baze
```C#
   // Preuzimanje svih ona GET metoda
    [HttpGet("PreuzmiStudente")]
    public async Task<ActionResult> Preuzmi()
    {
        try
        {
            var studenti = await Context.Studenti.ToListAsync(); // studenti ovde je tabela 
            return Ok(studenti);
        }catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    //Pretraga po proseku sa GET filterom
    [HttpGet("PretraziPoProseku/{minProsek}")]
    public async Task<ActionResult> PretraziPoProseku(double minProsek)
    {
        try
        {
            //Pravilo .Where() se izvrsava direktno u SQL bazi podataka, ne vucimeo sve u memoriju
            if(minProsek<6.0 || minProsek > 10.0)
            {
                return BadRequest($"Nemoguce unesen prosek {minProsek}");
            }
            var studenti = await Context.Studenti.Where(s => s.prosek >= minProsek).ToListAsync();
            //kao SELECT * FROM Studenti WHERE prosek >= 8.5 npr
            //Ako je lista prazna, vracam poruku da niko nemo toliki prosek
            if (studenti.Count == 0)
            {
                return BadRequest($"Nijedan student nema prosek veci ili jednak{minProsek}");
            }
            else
            {
                return Ok(studenti);
            }
        }catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }


    // primer kako se nesto menja tjst where+izmena sa PUT
    [HttpPut("IzmenaESPB/{IDPredmeta}/{noviESPB}")]
    public async Task<ActionResult> IzmenaESPB(int IDPredmeta, int noviESPB)
    {
        try
        {
            var predmet = await Context.predmet.Where(s => s.ID==IDPredmeta).ExecuteUpdateAsync(s => s.SetProperty(p => p.ESPB, noviESPB));
            return StatusCode(200, "Sve radi kume");
        }catch(Exception ex)
        {
            return StatusCode(500, "Baza adios" + ex.Message);
        }
    }

    // ili moze ovako da se radi isto

    [HttpPut("IzmenaESPB/{IDPredmeta}/{noviESPB}")]
    public async Task<ActionResult> IzmenaESPB(int IDPredmeta, int noviESPB)
    {
        try
        {
            var predmet = await Context.predmet.FindAsync(idPredmeta);
            predmet.ESPB = noviEspb;
            return StatusCode(200, "Sve radi kume");
        }catch(Exception ex)
        {
            return StatusCode(500, "Baza adios" + ex.Message);
        }
    }


    //Dosta vise ugnjezden upit gde se traze svi restorani iz nekog grada
    [HttpGet("PrikazRestoranaZaGrad/{IDGrada}")]
    public async Task<ActionResult> PrikazRestoranaZaGrad(int IDGrada)
    {
        try
        {
            //Provera da li grad uposte postoji
            var grad = await Context.Gradovi.FindAsync(IDGrada);

            //Provera postojanja grada
            if (grad == null)
            {
                return NotFound($"Grad sa ID ({IDGrada}) nije pronadjen.");
            }
            else
            {
                //proveravamo da li sada grad postoji u tabeli Restorani (Malo vise ugnjezden upit)
                var restorani = await Context.Restorani.Where(p => p.grad==grad)
                .Select(r => new
                {
                   r.Naziv,
                   r.BrojOcena,
                   r.ProsecnaOcena,
                   r.TipHrane,
                   r.ZbirOcena 
                }).ToListAsync();

                //Proveravamo da li je promenjiva restorani ima bilo koga u njemu da vidimo da li nesto moze da vrati
                if (restorani.Count() == 0)
                {
                    return NotFound($"Ni jedan restoran se ne nalazi u {grad.Naziv}");
                }
                else
                {
                    return Ok(restorani);
                }

            }
        }catch(Exception ex)
        {
            return StatusCode(500, "Problem sa bazom: "+ ex.Message);
        }
    }


            //Provera da li grad postoji pre nego sto budemo trazili iz njega restorane
            var grad = await Context.Gradovi.FindAsync(idGrada);
            if (grad == null)
            {
                return NotFound($"Grad sa ovim id {idGrada}, nije pronadjen.");
            }
            else
            {
                // za [NotMapped] stvari koje ne cuvamo u bazi, ne mogu direktno da izvacim nesto direktno vec ponovo racunam rucno
                // znaci NE ovako: var restorani = await Context.Restorani.Where(p => p.grad==grad && p.ProsecnaOcena>=minOcena).ToListAsync();
                var restorani = await Context.Restorani.Where(p => p.grad.ID == idGrada && p.BrojOcena > 0 && (p.ZbirOcena / p.BrojOcena) >= minOcena).ToListAsync();

                //provera da li postoji neki restoran u tom gradu da zadovoljava uslov
                if (restorani.Count() == 0)
                {
                    return NotFound("Ne postoji nijedan restoran koji zadovoljava kriterijum!");
                }
                else
                {
                    return Ok(restorani);
                }  
            }
```

8. Testiranje servera, i trazenje/primanje zahteva od klijenta (Pisem Http zahteve, rute i pozivam API )
```Bash
@vezbanje_HostAddress = https://localhost:7000 ### ovo treba generalno da se doda http(s) i 7000

### 1. Dodaj studenta (POST) 
POST {{vezbanje_HostAddress}}/Student/DodajStudenta ### /Student je kontroler jer kod kontroler stavimo gore [Route("Student")] i u StudentController.cs
Content-Type: application/json
### i ovde obavezno razmak
{
  "brojIndeksa": 18520,
  "ime": "Petar",
  "prezime": "Petrovic",
  "prosek": 8.75
}

### dosta bitna stvar, koristimo 3 # kada imamo dosta requestova pa da se oni nebi pomesali napravili gresku razdvajamo ih tako

### 2. Preuzmi sve studente (GET)
GET {{vezbanje_HostAddress}}/Student/PreuzmiStudente

###

### 3. Pretrazi po proseku (GET sa filterom)
GET {{vezbanje_HostAddress}}/Student/PretraziPoProseku/8.5

###

### 4. Test nerealnog proseka (treba da vrati grešku)
GET {{vezbanje_HostAddress}}/Student/PretraziPoProseku/5.0
```

###  *** Objasnjenje za trazenje po tabeli da pogledam kuci ***
DA, apsolutno prolazi i donosi maksimalne poene! 🎯

Evo zašto:

1. Šta donosi 0 poena (šta profesor ZABRANJUJE)?

0 poena se dobija kada neko povuče celu bazu u radnu memoriju (RAM) i onda u C#-u traži:

csharp
// ❌ OVO DONOSI 0 POENA:
var sviPredmeti = await Context.predmet.ToListAsync(); // Povukao milion redova iz baze u RAM!
var predmet = sviPredmeti.FirstOrDefault(p => p.ID == idPredmeta); // I u C#-u traži

Ovo je katastrofalno za performanse jer guši i mrežu i server.

2. Šta radi FindAsync(id)?

Kada napišeš:

csharp
// ✅ OVO JE ISPRAVNO:
var predmet = await Context.predmet.FindAsync(idPredmeta);

Entity Framework u pozadini pošalje bazi direktan SQL upit:

sql
SELECT * FROM Predmet WHERE ID = 5 LIMIT 1;

Baza SQLite pretraži indeks i serveru pošalje samo i isključivo taj jedan jedini red! Ništa drugo se ne povlači.

Dokaz iz asistentovog koda:

Ako pogledaš asistentov kod iz Cas2 (GradController.cs, linije 100 i 125), videćeš da je asistent za izmenu i brisanje napisao tačno to:

csharp
var grad = await Context.Gradovi.FindAsync(idGrada);

Dakle, i FindAsync(id) i .Where(s => s.ID == id).FirstOrDefaultAsync() su 100% dozvoljeni i traženi na ispitu, jer pretragu radi baza, a ne C# memorija!


# Za svesku LINQ komande
U SQL-u pišeš: SELECT 
→
→ FROM 
→
→ WHERE
U LINQ-u pišeš redosledom kako razmišljaš:
👉 KOG TRAŽIM (FROM) 
→
→ KOJI SU USLOVI (WHERE) 
→
→ ŠTA OD NJIH UZIMAM (SELECT)

| SQL | C# (LINQ) | Šta znači? |
|              --- |        --- |                --- |
| `FROM Restorani` | `Context.Restorani` | Iz koje tabele krećem |
| `WHERE ...` | `.Where(r => ...)` | Koji redovi me zanimaju (filter) |
| `SELECT Naziv, Tip` | `.Select(r => new { r.Naziv, r.Tip })` | Koje kolone hoću da vratim |
| `ORDER BY Cena DESC` | `.OrderByDescending(r => r.Cena)` | Sortiranje |
| `LIMIT 5` / `TOP 5` | `.Take(5)` | Uzmi samo prvih 5 |
| `JOIN Gradovi` | Nema JOIN-a! Samo staviš tačku: `r.grad.Naziv` | EF Core sam u pozadini pravi SQL JOIN! |
| (Kraj upita) | `await ... .ToListAsync()` | Pošalji upit bazi i daj mi listu! |

SQL:
sql
SELECT * FROM Restorani 
WHERE TipHrane = 'Italijanska';

LINQ:
csharp
var rezultat = await Context.Restorani
    .Where(r => r.TipHrane == "Italijanska")
    .ToListAsync();