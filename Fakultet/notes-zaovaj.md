### Tekst zadatka ###
- AI zadatak fakulteti
*** Fakultet – Evidencija Predmeta ***
Napisati Web API aplikaciju koja omogućava evidenciju i upravljanje predmetima na fakultetu. 
Podatke perzistirati u SQLite bazi podataka.

Model: Predmet

Svaki predmet u sistemu sadrži:

Jedinstveni identifikator predmeta (ID)
Naziv predmeta (obavezno)
Šifru predmeta (obavezno, npr. "CS204")
Broj ESPB bodova
Semestar u kome se predmet sluša (vrednosti od 1 do 8)

**Zahtevi aplikacije (Funkcionalnosti):**

- Dodavanje novog predmeta
  Omogućiti upis novog predmeta u bazu podataka. Korisnik ne šalje ID predmeta, već ga baza sama dodeljuje. Nakon uspešnog upisa vratiti odgovarajući statusni kod i poruku sa dodeljenim ID-jem.

- Prikaz svih predmeta
  Omogućiti preuzimanje liste svih predmeta koji se nalaze u bazi podataka.

- Pretraga predmeta po semestru
  Omogućiti pretragu predmeta za prosleđeni semestar:

Proveriti validnost unetog semestra (mora biti u opsegu od 1 do 8). Ukoliko nije, vratiti grešku.
Pretragu izvršiti direktno u bazi podataka.
Ukoliko u traženom semestru nema evidentiranih predmeta, vratiti odgovarajuću informaciju.

**Izmena ESPB bodova**
Omogućiti izmenu broja ESPB bodova za postojeći predmet:

Prosleđuju se ID predmeta i nova vrednost ESPB bodova.
Proveriti da li je uneta nova vrednost bodova u opsegu od 1 do 30.
Proveriti da li predmet sa zadatim ID-jem postoji u bazi pre izmene.

Brisanje predmeta
Omogućiti brisanje predmeta iz baze podataka na osnovu prosleđenog ID-ja. Ukoliko predmet ne postoji, vratiti odgovarajuću grešku.


### Notes ###
- dotnet new webapi --use-controllers -o Fakultet (ovo pravi novi folder sa webapi)
- code -r Fakultet (-r znaci da reuseuje prozor ovaj samo da se prebaci)

[1]dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.15
[1]dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.15

- Zajebo sam u DbContext nisam dodao DbContextOptions options u onaj konstruktor
- zajebo sam i ovo:
```JSON
"ConnectionStrings": {
    "PredmetCS": "Data Source=Fakultet.db" datasource sam zajebo
  }
```

- Zajebo sam i ovo
```C#
builder.Services.AddDbContext<FakultetContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("PredmetCS"));
});

builder.Services.AddControllers().AddXmlDataContractSerializerFormatters();// ovo sam se kao setio
```

- Zajebo sam vecinu kontrolera

[1] PredmetController.cs 
[1] FakultetContext.cs
[1] Predmet.cs
[1] appsettings.json
[1] lauchSettings.json
[1] Fakultet.http 
[1] Implicit.cs
[1] Program.cs


### sta treba da se zavrsi sutra
Pregledao sam tvoj projekat i uporedio ga direktno sa tekstom zadatka.

Kratak odgovor: Nisi još uvek 100% završio zadatak (urađeno je oko 75–80%).

Pošto si naglasio da ne diram kod i ne dajem hintove, evo samo čistog pregleda po tačkama specifikacije šta je ispunjeno, a gde postoje propusti:

✅ Šta je kompletno i tačno urađeno:
Prikaz svih predmeta:
U potpunosti urađeno po zahtevu.
Pretraga predmeta po semestru:
U potpunosti urađeno po svim zahtevima (provera opsega 1–8, pretraga u bazi, provera ako nema predmeta).
Brisanje predmeta:
U potpunosti urađeno (brisanje po ID-ju uz proveru postojanja).
❌ Šta NIJE završeno ili ima propuste (u odnosu na tekst zadatka):

Kod dodavanja novog predmeta (DodajPredmet):

U tekstu zadatka piše:

"Nakon uspešnog upisa vratiti odgovarajući statusni kod i poruku sa dodeljenim ID-jem."

Propust: Trenutno vraćaš samo prazan odgovor bez informacije o dodeljenom ID-ju.

Kod izmene ESPB bodova (IzmenaESPB):

U tekstu zadatka piše:

"Proveriti da li je uneta nova vrednost bodova u opsegu od 1 do 30."
"Proveriti da li predmet sa zadatim ID-jem postoji u bazi pre izmene."

Propusti:
Nedostaje validacija da li je nova vrednost između 1 i 30.
Nedostaje provera da li predmet sa tim ID-jem uopšte postoji u bazi pre nego što se izvrši izmena.

Baza i model (Infrastruktura):

Dodao si polje semestar u C# klasu Predmet.cs, ali migracija za novu kolonu semestar još uvek nije kreirana niti primenjena na bazu.
Naziv Connection Stringa u appsettings.json i Program.cs se i dalje razlikuje (PredmetCS vs FakultetCS).