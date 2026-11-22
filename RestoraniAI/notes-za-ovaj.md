Ovo je savršen trenutak za **ključnu stvar koja se traži na svakom kolokvijumu: Relacija 1:N (Jedan-prema-više) i povezivanje dve tabele!**

Ovaj zadatak uzima prvu polovinu tvog ispitnog zadatka sa restoranima. Nema recepata i skladišta (to je tek sledeći nivo), ali uvodi **povezivanje restorana sa gradovima**, **ocenjivanje** i **projekcije podataka**.

---

# Web programiranje
## Gradovi i Restorani (Relacije i Agregacija)

Napisati Web API aplikaciju koja omogućava evidenciju gradova i restorana koji posluju u tim gradovima. Podatke čuvati u SQLite bazi.

---

### Modeli:

#### 1. Model: `Grad` [✓]
- `ID` (jedinstveni identifikator, primarni ključ)
- `Naziv` (obavezno, npr. *"Niš"*)
- `BrojStanovnika` (ceo broj)
- `Restorani` (lista restorana koji se nalaze u tom gradu)

#### 2. Model: `Restoran` [✓]
- `ID` (jedinstveni identifikator, primarni ključ)
- `Naziv` (obavezno, npr. *"Stara Srbija"*)
- `TipHrane` (obavezno, npr. *"Nacionalna"*, *"Italijanska"*)
- `ZbirOcena` (decimalni broj / double, zbir svih ocena koje su korisnici dali)
- `BrojOcena` (ceo broj, ukupan broj korisnika koji su ocenili restoran)
- `ProsecnaOcena` (računata vrednost: `ZbirOcena / BrojOcena` – **ne čuva se u bazi**, već se računa u C#-u!)
- `Grad` (referenca na grad kome restoran pripada)

---

### Zahtevi aplikacije (Funkcionalnosti):

#### 1. Dodavanje grada (`POST`)
- Omogućiti upis novog grada u bazu.
- Vratiti status `201 Created` sa dodeljenim ID-jem.

#### 2. Dodavanje restorana u određeni grad (`POST`)
- Prilikom dodavanja novog restorana prosleđuje se i **ID grada** u kome se restoran otvara (npr. kroz rutu `DodajRestoran/{idGrada}`).
- Proveriti da li grad sa tim ID-jem postoji u bazi pre dodavanja. Ako ne postoji, vratiti grešku.
- Povezati restoran sa pronađenim gradom, upisati ga u bazu i postaviti inicijalne vrednosti za ocene na 0.

#### 3. Prikaz restorana za odabrani grad (`GET`)
- Za prosleđeni `idGrada` vratiti listu svih restorana u tom gradu.
- **Važno:** Vratiti samo osnovne podatke za svaki restoran: `ID`, `Naziv`, `TipHrane` i `ProsecnaOcena` (koristiti projekciju `.Select(...)` kako ne bi povlačio nepotrebne podatke i izbegao ciklične reference).

#### 4. Ocenjivanje restorana (`PUT`)
- Korisnik prosleđuje `idRestorana` i ocenu (vrednost od 1 do 5).
- Proveriti validnost unete ocene (mora biti između 1 i 5).
- Proveriti da li restoran postoji u bazi.
- Ažurirati statistiku restorana: uvećati `ZbirOcena` za unetu ocenu, i uvećati `BrojOcena` za 1.
- Snimiti izmene u bazu i vratiti poruku sa novom prosečnom ocenom tog restorana.

#### 5. Pretraga restorana po minimalnoj oceni (`GET`)
- Za prosleđeni `idGrada` i `minOcena`, vratiti sve restorane iz tog grada čija je prosečna ocena veća ili jednaka od tražene vrednosti.
- Pretragu izvršiti na nivou baze podataka.

---

**Ispitne napomene:**
- Pripaziti na **`[JsonIgnore]`** na navigacionom svojstvu kako JSON serijalizacija ne bi upala u beskonačnu petlju (Grad ima Restoran, a Restoran ima Grad).
- Računato svojstvo `ProsecnaOcena` obeležiti tako da ga Entity Framework ne upisuje kao kolonu u tabelu.
- Sve metode moraju biti asinhrone i vraćati odgovarajuće HTTP statusne kodove.




# Notes dok radim zadatak

1) Dodao sam paktete
[✓] dotnet add package Microsoft.EntityFrameworkCore.Design
[✓] dotnet add package Microsoft.EntityFrameworkCore.Sqlite

2) Napravio sam foldere Models i Controllers

3) Napravio *Implicit.cs* i dodao sam sve neophodne globalne

4) Prepravio *lauchSettings.json* oba HTTP/S

5) Prepravio *appsettings.json* sam prepravio (imao sam gresku sa zagradama nisam zapamtio kako treba i treba = "Data Source = XY.db", lepo opominajao kompajler)

6) Napravljeni i popunjeni Grad.cs i Restorani.cs 

7) Napravljen RestoranContext.cs  (DbContext.cs)

8) Napravljen i popunjen delimicno GradController.cs i RestoranController.cs i ukucan komande poput
   - dotnet ef migrations add V1
   - dotnet ef database update

9) Napravio sam HTTP zahteve:
   - [HttpPost] za GradController.cs za dodavanje Grada u Grad tabelu
   - [HttpPost] za RestoranController.cs za dodavanje restorana u odredjeni grad
   - [HttpGet] za RestoranController.cs kada trazim u nekom gradu sve restorane
   - [HttpGet("PretragaRestorana")] za RestoranController.cs, time sam zavrsio ceo deo za kontrolere

10) bitna stvar koju sam zaboravio a poceo da pisem Http zahteve, zaboravio sam da napisem i da prepravim zaglavlje http -> https , 5432 -> 7000

11) napisao sve zahteve u .http fajl