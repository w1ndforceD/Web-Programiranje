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

1. „Evidencija Studenata” [AI]

Opis zadatka:

Napraviti Web API koji omogućava pamćenje i pretragu studenata u SQLite bazi podataka.

Svaki student ima sledeće podatke:

- Id (jedinstveni broj studenta u bazi)
- BrojIndeksa (tekst, npr. "18520")
- Ime (tekst)
- Prezime (tekst)
- Prosek (decimalni broj, npr. 8.75)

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
