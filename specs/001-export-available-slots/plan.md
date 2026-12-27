# Implementation Plan: CSV izvoz slobodnih termina

**Branch**: `thesis-speckit` | **Date**: 2026-12-26 | **Spec**: [spec.md](./spec.md)

## Summary

Dodaćemo zasebnu GET akciju za izvoz slobodnih termina svih lekara. Akcija
proverava datume, postojeći servis određuje UTC granice, repozitorijum bira
termine u bazi, a postojeći CSV exporter dobija metodu za novi format.

## Technical Context

- Jezik i platforma su C#, ASP.NET Core i .NET 8. Baza je SQL Server, preko postojećeg EF Core 8.0.0.
- Backend je podeljen na Api, Application, Domain i Infrastructure. Koriste se postojeće DI registracije.
- Predložen je jedan zaseban xUnit testni projekat za .NET 8 sa EF Core InMemory 8.0.0. Za verifikaciju HTTP toka i SQL semantike predviđena je kasnija ručna provera na postojećoj bazi `MedicalAppointment_Master_Baseline`, uz već pripremljeni kontrolni skup.
- Specifikacija ne propisuje prag performansi. Filtriranje u bazi i jedan upit su dovoljni za planirani obim. Koristi se postojeći obrazac generisanja CSV bajtova.
- Obim je jedan novi izvoz. Izmene šeme, seedera, postojećih podataka, verzija aplikacionih paketa, UI-ja i autentikacije su van obima.

## Constitution Check

| Princip | Provera pre istraživanja i posle dizajna |
| --- | --- |
| I. Slojevi | Prolaz. Pregledani su postojeći kontroler, servis, repozitorijum i exporter. Nove metode prate postojeće granice slojeva. |
| II. API | Prolaz. Nova ruta je dodatak. Postojeće akcije, njihovi upiti i formati ostaju isti i pokriveni su regresijama. |
| III. Baza i paketi | Prolaz. Čitanje postojećeg modela. Testne zavisnosti pripadaju zasebnom projektu. |
| IV. Obim | Prolaz. Izvoz odgovara odobrenoj specifikaciji. |
| V. Testovi | Prolaz. Izolovani automatizovani testovi koriste InMemory. Kasnija ručna provera koristi pripremljeni skup u `MedicalAppointment_Master_Baseline` bez izmena. |
| VI. Dokazi | Prolaz. Vodič zahteva zasebnu evidenciju builda, testova i neizvršenih provera. |

Prolaz se odnosi na dizajn. Rezultati izvršavanja pripadaju fazi realizacije.

## Project Structure

### Documentation (this feature)

- [Istraživanje](research.md)
- [Model podataka](data-model.md)
- [HTTP ugovor](contracts/available-slots-export.md)
- [Vodič za proveru](quickstart.md)

### Source Code (repository root)

| Sloj i komponenta | Predložena izmena |
| --- | --- |
| `Backend/MedicalAppointment.Api/Controllers/DoctorController.cs` | Dodati akciju za `available-slots/export`. Eksplicitno vezati i proveriti oba query stringa, vratiti 400 pre poziva servisa pri grešci ili `File` sa `text/csv` i nazivom preuzimanja pri uspehu. |
| `Backend/MedicalAppointment.Application/IServices/IDoctorService.cs` i `Services/DoctorService.cs` | Dodati namensku metodu za CSV koja prima proverene `DateOnly` vrednosti. Odrediti UTC granice, pozvati repozitorijum i proslediti postojeći `ReturnAvailabilitySlotDTO` exporteru. |
| `Backend/MedicalAppointment.Domain/IRepositories/IAvailabilitySlotRepository.cs` i `Backend/MedicalAppointment.Infrastructure/Repositories/AvailabilitySlotRepository.cs` | Dodati namenski asinhroni upit nad `AvailabilitySlots`, uz `AsNoTracking`, `!IsBooked` i granice prema `StartTime`. Zadržati postojeće metode za JSON pregled i rezervisanje. |
| `Backend/MedicalAppointment.Application/ExportCSV/ICsvExporter.cs` i `Backend/MedicalAppointment.Infrastructure/ExportCSV/CsvExporter.cs` | Dodati metodu za izvoz slobodnih termina. Ponovo koristiti postojeću klasu, DI i obrazac sastavljanja UTF-8 bajtova. Metoda za zakazane preglede zadržava svoj format. |
| Predloženi `Backend/MedicalAppointment.Tests/` | Zaseban testni projekat sa kontrolisanim podacima, testovima akcija i saradnje postojećih slojeva. |

**Structure Decision** — `DoctorService` već ima i repozitorijum termina
i `ICsvExporter`. Postojeće registracije u `Program.cs` pokrivaju proširene
interfejse. Model, JSON DTO i servis za rezervisanje zadržavaju postojeće
ugovore.

### Tok obrade i zaštita podataka

1. Kontroler proverava oba datuma strogim `DateOnly.TryParseExact` sa
   `yyyy-MM-dd`, invariant kulturom i bez tolerisanja razmaka. Krajnji datum
   mora biti jednak početnom ili kasniji. Eksplicitna provera je potrebna
   jer `Program.cs` isključuje automatski odgovor za nevažeći ModelState.
2. Servis pretvara datume u UTC ponoć i računa isključivu gornju granicu.
   Za `9999-12-31` dan posle perioda je izvan opsega tipa, pa se gornji
   predikat izostavlja. Sve postojeće `datetime2` vrednosti su ispod te
   matematičke granice. Nema konverzije iz lokalnog vremena.
3. Repozitorijum filtrira pre učitavanja redova. Upit ne radi spajanje sa
   zakazanim pregledima ili pacijentima. Put izvoza nema poziv za izmene
   entiteta, rezervaciju ili `SaveChangesAsync`.
4. Exporter piše tačno tri ugovorene kolone. Vremena formatira invariant
   kulturom, bez pomeranja sata ili dodatka vremenske zone. Zaglavlje piše
   i kada nema pogodaka. Kontroler koristi isti mehanizam preuzimanja
   datoteke kao postojeće CSV akcije.

### Plan provera

| Pokrivenost | Izolovana automatizovana provera |
| --- | --- |
| FR-001, FR-005 | Direktni pozivi akcije sa nedostajućim, praznim, nepostojećim, pogrešno formatiranim i obrnutim datumima. Proveriti 400 bez datoteke i bez čitanja repozitorijuma. |
| FR-002, FR-003 | Stvarni repozitorijum nad kontrolisanim podacima više lekara. Pokriti zauzetost, prošlost, jedan i više dana, oba ruba, preklapanje i maksimalan datum. Uporediti sadržaj i broj redova bez uslova o redosledu. |
| FR-004, FR-006 | Proveriti rezultat akcije i bajtove datoteke, zaglavlje, UTF-8, invariant format pod drugom kulturom, prazan rezultat i odsustvo podataka pacijenata. Porediti stanje iz svežeg konteksta, uz proveru da izvoz nije pokušao upis. |
| FR-007, FR-008 | JSON pregled sa opcionim lekarom i datumom, uključujući postojeći prikaz zauzetih termina. CSV zakazanih pregleda sa kontrolisanim podacima, postojećim nazivom, zaglavljem, vrednostima, formatom vremena i escapingom. |

Direktni pozivi akcija i EF InMemory potvrđuju logiku i saradnju komponenti.
Stvarni HTTP zahtev potvrđuje rutiranje, vezivanje query parametara,
serijalizaciju, status i zaglavlja preuzimanja. SQL Server potvrđuje prevod
i izvršenje upita, ponašanje `datetime2` na granicama i odsustvo upisa kod
stvarnog providera. [Vodič](quickstart.md) opisuje kasniju ručnu proveru
P1–P12 kroz Kestrel i postojeću bazu `MedicalAppointment_Master_Baseline`,
sa datumima i očekivanjima iz zajedničkog plana CSV-CONTROL-V1. Pre starta
proveriti cilj konekcije i uslove seedera i evidentirati kontrolne termine
i povezano zakazivanje. Ponoviti čitanje posle zahteva. Ako startup zahteva
upis ili se rad bez upisa ne može potvrditi, stati i evidentirati razlog.
Provera koristi postojeću šemu i skup, bez pripreme baze ili novih zapisa.
