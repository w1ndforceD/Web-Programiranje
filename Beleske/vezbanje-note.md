# vezbanje-note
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
``` C++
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

4. Korak pravimo StudentContext.cs (DbContext.cs) u Models folderu (Povezivanje sa bazom)
- Pravimo samu klasu i da nasa klasa nasledjuje [: DbContext], da bi povuko odatke
- pravimo DbSet, da bi napravili tabelu u bazi ( u bazi napravi tabelu koja se zove studenti, gde je svaki red jedan Student).
     **kolone**
*red* [ ][ ][ ]

```C++
  DbSet<Student> Studenti { get; set; }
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
```C++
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